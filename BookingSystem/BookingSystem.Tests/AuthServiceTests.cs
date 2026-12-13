
using BookingSystem.Application.Models;
using BookingSystem.Application.Features.Auth.Commands.Login;
using BookingSystem.Application.Features.Auth.Commands.Register;
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Constants;
using BookingSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Moq;
using Shouldly;

namespace BookingSystem.Tests;

    public class AuthServiceTests
    {
        private readonly Mock<IUserService> _userManagerMock;
        private readonly Mock<IJwtTokenGenerator> _tokenGeneratorMock;
        private readonly RegisterCommandHandler _registerHandler;
        private readonly LoginCommandHandler _loginHandler;
        public AuthServiceTests()
        {
            _userManagerMock = new Mock<IUserService>();
            _tokenGeneratorMock = new Mock<IJwtTokenGenerator>();
            _tokenGeneratorMock
                .Setup(x => x.GenerateToken(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .Returns("test-token");
            _registerHandler = new RegisterCommandHandler(_tokenGeneratorMock.Object, _userManagerMock.Object);
            _loginHandler = new LoginCommandHandler(_userManagerMock.Object, _tokenGeneratorMock.Object);
        }

        [Fact]
        public async Task RegisterAsync_Should_ReturnAuthResponse_When_UserCreatedSuccessfully()
        {
            // Arrange
            _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>(),It.IsAny<CancellationToken>()))
     .Callback<ApplicationUser, string, CancellationToken>((user, _, _) => user.Id = Guid.NewGuid().ToString())
     .ReturnsAsync(IdentityResult.Success);
            var dto = new RegisterCommand("Test", "test@example.com", "Password123!", Roles.Client);
            // Act
            var result = await _registerHandler.Handle(dto, CancellationToken.None);
            // Assert
            result.IsSuccess.ShouldBeTrue();
            result.Value.ShouldNotBeNull();
            result.Value.JwtToken.ShouldNotBeEmpty();
        }

        [Fact]
        public async Task RegisterAsync_Should_ReturnFailure_When_UserCreationFails()
        {
            // Arrange
            _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>(),It.IsAny<CancellationToken>()))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Email already exists" }));
            var dto = new RegisterCommand("Test", "test@example.com", "Password123!", Roles.Client);
            // Act & Assert
            var result = await _registerHandler.Handle(dto, CancellationToken.None);
            result.IsSuccess.ShouldBeFalse();
            result.Error.ShouldNotBeNullOrEmpty();
        }

        [Fact]
        public async Task LoginAsync_Should_ReturnAuthResponse_When_CredentialsAreValid()
        {
            // Arrange
            var user = new LoginCommand("test@example.com", "Password123!");
            var appUser = new ApplicationUser { Id = Guid.NewGuid().ToString(), Email = "test@example.com"};
            _userManagerMock.Setup(x => x.FindByEmailAsync(user.Email,CancellationToken.None)).ReturnsAsync(appUser);
            _ = _userManagerMock.Setup(x => x.IsPasswordValidAsync(null, user.Password,CancellationToken.None)).ReturnsAsync(false);
            _userManagerMock.Setup(x => x.IsPasswordValidAsync(appUser, user.Password, CancellationToken.None)).ReturnsAsync(true);
            _userManagerMock.Setup(x => x.GetRolesAsync(appUser, CancellationToken.None)).ReturnsAsync(new List<string> { Roles.Client });
            // Act
            var result = await _loginHandler.Handle(user,CancellationToken.None);
            // Assert
            result.IsSuccess.ShouldBeTrue();
            result.Value.ShouldNotBeNull();
            result.Value.JwtToken.ShouldNotBeEmpty();
        }

        [Fact]
        public async Task LoginAsync_Should_ReturnFailure_When_UserNotFound()
        {
            // Arrange
            var user = new LoginCommand("nonexistent@example.com", "Password123!");
            _userManagerMock.Setup(x => x.FindByEmailAsync(user.Email, CancellationToken.None)).ReturnsAsync(null as ApplicationUser);

            // Act & Assert
            var result = await _loginHandler.Handle(user, CancellationToken.None);
            result.IsSuccess.ShouldBeFalse();
            result.Error.ShouldNotBeNullOrEmpty();

        }

        [Fact]
        public async Task LoginAsync_Should_ReturnFailure_When_PasswordIsInvalid()
        {
            // Arrange
            var user = new LoginCommand("test@example.com", "WrongPassword123!");
            var appUser = new ApplicationUser { Id = Guid.NewGuid().ToString(), Email = "test@example.com"};
            _userManagerMock.Setup(x => x.FindByEmailAsync(user.Email, CancellationToken.None)).ReturnsAsync(appUser);
            _userManagerMock.Setup(x => x.IsPasswordValidAsync(appUser, user.Password, CancellationToken.None)).ReturnsAsync(false);

            // Act & Assert
            var result = await _loginHandler.Handle(user, CancellationToken.None);
            result.IsSuccess.ShouldBeFalse();
            result.Error.ShouldNotBeNullOrEmpty();

        }
    }
