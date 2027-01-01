using BookingSystem.Application.Exceptions;
using BookingSystem.Application.Features.Apartments.Commands.DeleteApartment;
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using BookingSystem.Domain.Entities;
using Moq;
using Shouldly;

namespace BookingSystem.Tests;

public class ApartmentCrudTests
{
    private readonly Mock<IApartmentRepository> _apartmentRepositoryMock = new();
    private readonly Mock<IBookingRepository> _bookingRepositoryMock = new();
    private readonly Mock<IUserContextService> _userContextServiceMock = new();

    [Fact]
    public async Task DeleteApartment_WhenApartmentBelongsToUser_DeletesApartment()
    {
        var apartmentId = Guid.NewGuid();
        var apartment = new Apartment { Id = apartmentId, HostId = "host1" };
        SetupUser("host1");
        _apartmentRepositoryMock
            .Setup(x => x.GetApartmentByIdAsync(apartmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(apartment);
        _bookingRepositoryMock
            .Setup(x => x.HasActiveBookingsAsync(apartmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var handler = CreateDeleteApartmentHandler();

        await handler.Handle(new DeleteApartmentCommand(apartmentId), CancellationToken.None);

        _apartmentRepositoryMock.Verify(
            x => x.DeleteAsync(apartment, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteApartment_WhenApartmentDoesNotExist_ThrowsNotFoundException()
    {
        var apartmentId = Guid.NewGuid();
        _apartmentRepositoryMock
            .Setup(x => x.GetApartmentByIdAsync(apartmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Apartment?)null);

        var handler = CreateDeleteApartmentHandler();

        await Should.ThrowAsync<NotFoundException>(() =>
            handler.Handle(new DeleteApartmentCommand(apartmentId), CancellationToken.None));
    }

    [Fact]
    public async Task DeleteApartment_WhenUserIsNotOwner_ThrowsUnauthorizedException()
    {
        var apartmentId = Guid.NewGuid();
        SetupUser("host2");
        _apartmentRepositoryMock
            .Setup(x => x.GetApartmentByIdAsync(apartmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Apartment { Id = apartmentId, HostId = "host1" });

        var handler = CreateDeleteApartmentHandler();

        await Should.ThrowAsync<UnauthorizedException>(() =>
            handler.Handle(new DeleteApartmentCommand(apartmentId), CancellationToken.None));
    }

    [Fact]
    public async Task DeleteApartment_WhenActiveBookingsExist_ThrowsConflictException()
    {
        var apartmentId = Guid.NewGuid();
        SetupUser("host1");
        _apartmentRepositoryMock
            .Setup(x => x.GetApartmentByIdAsync(apartmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Apartment { Id = apartmentId, HostId = "host1" });
        _bookingRepositoryMock
            .Setup(x => x.HasActiveBookingsAsync(apartmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = CreateDeleteApartmentHandler();

        await Should.ThrowAsync<ConflictException>(() =>
            handler.Handle(new DeleteApartmentCommand(apartmentId), CancellationToken.None));

        _apartmentRepositoryMock.Verify(
            x => x.DeleteAsync(It.IsAny<Apartment>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private DeleteApartmentCommandHandler CreateDeleteApartmentHandler() =>
        new(
            _apartmentRepositoryMock.Object,
            _bookingRepositoryMock.Object,
            _userContextServiceMock.Object);

    private void SetupUser(string userId)
    {
        _userContextServiceMock
            .Setup(x => x.GetUserContext())
            .Returns(new UserContext { UserId = userId });
    }
}
