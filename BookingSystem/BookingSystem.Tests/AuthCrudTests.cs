using BookingSystem.Application.Exceptions;
using BookingSystem.Application.Features.Auth.Commands.DeleteAccount;
using BookingSystem.Application.Features.Auth.Commands.Logout;
using BookingSystem.Application.Features.Auth.Commands.UpdateAccount;
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using BookingSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Moq;
using Shouldly;

namespace BookingSystem.Tests;

public class AuthCrudTests
{
    private readonly Mock<IUserService> _userServiceMock = new();
    private readonly Mock<IUserContextService> _userContextServiceMock = new();
    private readonly Mock<IBookingRepository> _bookingRepositoryMock = new();
    private readonly Mock<IApartmentRepository> _apartmentRepositoryMock = new();

    [Fact]
    public async Task DeleteAccount_WhenAllChecksPass_DeletesAccount()
    {
        var user = CreateUser();
        SetupUserContext(user.Id);
        SetupUserFound(user);
        SetupNoActiveBookings();
        SetupNoApartmentsWithActiveBookings();
        _userServiceMock
            .Setup(x => x.DeleteAsync(user, It.IsAny<CancellationToken>()))
            .ReturnsAsync(IdentityResult.Success);

        var handler = CreateDeleteAccountHandler();

        await handler.Handle(new DeleteAccountCommand(), CancellationToken.None);

        _userServiceMock.Verify(
            x => x.DeleteAsync(user, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAccount_WhenUserDoesNotExist_ThrowsNotFoundException()
    {
        const string userId = "missing-user";
        SetupUserContext(userId);
        _userServiceMock
            .Setup(x => x.FindByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ApplicationUser?)null);

        var handler = CreateDeleteAccountHandler();

        await Should.ThrowAsync<NotFoundException>(() =>
            handler.Handle(new DeleteAccountCommand(), CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAccount_WhenUserHasActiveBookings_ThrowsConflictException()
    {
        var user = CreateUser();
        SetupUserContext(user.Id);
        SetupUserFound(user);
        _bookingRepositoryMock
            .Setup(x => x.HasActiveBookingsByUserAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = CreateDeleteAccountHandler();

        await Should.ThrowAsync<ConflictException>(() =>
            handler.Handle(new DeleteAccountCommand(), CancellationToken.None));

        _userServiceMock.Verify(
            x => x.DeleteAsync(It.IsAny<ApplicationUser>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAccount_WhenUserHasApartmentsWithActiveBookings_ThrowsConflictException()
    {
        var user = CreateUser();
        SetupUserContext(user.Id);
        SetupUserFound(user);
        SetupNoActiveBookings();
        _apartmentRepositoryMock
            .Setup(x => x.HasApartmentsWithActiveBookingsAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = CreateDeleteAccountHandler();

        await Should.ThrowAsync<ConflictException>(() =>
            handler.Handle(new DeleteAccountCommand(), CancellationToken.None));

        _userServiceMock.Verify(
            x => x.DeleteAsync(It.IsAny<ApplicationUser>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAccount_WhenIdentityDeleteFails_ThrowsInvalidOperationException()
    {
        var user = CreateUser();
        SetupUserContext(user.Id);
        SetupUserFound(user);
        SetupNoActiveBookings();
        SetupNoApartmentsWithActiveBookings();
        _userServiceMock
            .Setup(x => x.DeleteAsync(user, It.IsAny<CancellationToken>()))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Delete failed" }));

        var handler = CreateDeleteAccountHandler();

        await Should.ThrowAsync<InvalidOperationException>(() =>
            handler.Handle(new DeleteAccountCommand(), CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAccount_WhenOnlyNameIsProvided_UpdatesNameOnly()
    {
        var user = CreateUser();
        SetupUserContext(user.Id);
        SetupUserFound(user);
        SetupSuccessfulUpdate();
        var command = new UpdateAccountCommand("Updated Name", null);

        var handler = CreateUpdateAccountHandler();

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _userServiceMock.Verify(x => x.UpdateAsync(
            It.Is<ApplicationUser>(updated =>
                updated.Name == "Updated Name" &&
                updated.Email == user.Email &&
                updated.UserName == user.UserName),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAccount_WhenOnlyEmailIsProvided_UpdatesEmailAndUserName()
    {
        var user = CreateUser();
        SetupUserContext(user.Id);
        SetupUserFound(user);
        SetupSuccessfulUpdate();
        var command = new UpdateAccountCommand(null, "new@example.com");

        var handler = CreateUpdateAccountHandler();

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _userServiceMock.Verify(x => x.UpdateAsync(
            It.Is<ApplicationUser>(updated =>
                updated.Email == "new@example.com" &&
                updated.UserName == "new@example.com" &&
                updated.Name == user.Name),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAccount_WhenNameAndEmailAreProvided_UpdatesBothFields()
    {
        var user = CreateUser();
        SetupUserContext(user.Id);
        SetupUserFound(user);
        SetupSuccessfulUpdate();
        var command = new UpdateAccountCommand("Updated Name", "new@example.com");

        var handler = CreateUpdateAccountHandler();

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _userServiceMock.Verify(x => x.UpdateAsync(
            It.Is<ApplicationUser>(updated =>
                updated.Name == "Updated Name" &&
                updated.Email == "new@example.com" &&
                updated.UserName == "new@example.com"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAccount_WhenBothFieldsAreNull_ThrowsArgumentException()
    {
        var handler = CreateUpdateAccountHandler();

        await Should.ThrowAsync<ArgumentException>(() =>
            handler.Handle(new UpdateAccountCommand(null, null), CancellationToken.None));

        _userServiceMock.Verify(
            x => x.FindByIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAccount_WhenUserDoesNotExist_ThrowsNotFoundException()
    {
        const string userId = "missing-user";
        SetupUserContext(userId);
        _userServiceMock
            .Setup(x => x.FindByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ApplicationUser?)null);

        var handler = CreateUpdateAccountHandler();

        await Should.ThrowAsync<NotFoundException>(() =>
            handler.Handle(new UpdateAccountCommand("Name", null), CancellationToken.None));
    }

    [Fact]
    public async Task Logout_WhenCommandIsHandled_CompletesSuccessfully()
    {
        var handler = new LogoutCommandHandler();

        await Should.NotThrowAsync(() =>
            handler.Handle(new LogoutCommand(), CancellationToken.None));
    }

    private DeleteAccountCommandHandler CreateDeleteAccountHandler() =>
        new(
            _userServiceMock.Object,
            _userContextServiceMock.Object,
            _bookingRepositoryMock.Object,
            _apartmentRepositoryMock.Object);

    private UpdateAccountCommandHandler CreateUpdateAccountHandler() =>
        new(_userServiceMock.Object, _userContextServiceMock.Object);

    private void SetupUserContext(string userId)
    {
        _userContextServiceMock
            .Setup(x => x.GetUserContext())
            .Returns(new UserContext { UserId = userId });
    }

    private void SetupUserFound(ApplicationUser user)
    {
        _userServiceMock
            .Setup(x => x.FindByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
    }

    private void SetupNoActiveBookings()
    {
        _bookingRepositoryMock
            .Setup(x => x.HasActiveBookingsByUserAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
    }

    private void SetupNoApartmentsWithActiveBookings()
    {
        _apartmentRepositoryMock
            .Setup(x => x.HasApartmentsWithActiveBookingsAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
    }

    private void SetupSuccessfulUpdate()
    {
        _userServiceMock
            .Setup(x => x.UpdateAsync(It.IsAny<ApplicationUser>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(IdentityResult.Success);
    }

    private static ApplicationUser CreateUser()
    {
        return new ApplicationUser
        {
            Id = "user-1",
            Name = "Original Name",
            Email = "original@example.com",
            UserName = "original@example.com"
        };
    }
}
