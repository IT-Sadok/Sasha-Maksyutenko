using BookingSystem.Application.Exceptions;
using BookingSystem.Application.Features.Bookings.Commands.DeleteBooking;
using BookingSystem.Application.Features.Bookings.Commands.UpdateBooking;
using BookingSystem.Application.Features.Bookings.Queries.GetBookingById;
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using BookingSystem.Domain.Entities;
using Moq;
using Shouldly;

namespace BookingSystem.Tests;

public class BookingCrudTests
{
    private readonly Mock<IBookingRepository> _bookingRepositoryMock = new();
    private readonly Mock<IUserContextService> _userContextServiceMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

    [Fact]
    public async Task DeleteBooking_WhenBookingBelongsToUser_DeletesBooking()
    {
        var booking = CreateBooking(userId: "user1");
        SetupUser("user1");
        _bookingRepositoryMock
            .Setup(x => x.GetBookingByIdAsync(booking.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(booking);

        var handler = CreateDeleteBookingHandler();

        await handler.Handle(new DeleteBookingCommand(booking.Id), CancellationToken.None);

        _bookingRepositoryMock.Verify(
            x => x.DeleteBookingAsync(booking, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteBooking_WhenBookingDoesNotExist_ThrowsNotFoundException()
    {
        var bookingId = Guid.NewGuid();
        _bookingRepositoryMock
            .Setup(x => x.GetBookingByIdAsync(bookingId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Booking?)null);

        var handler = CreateDeleteBookingHandler();

        await Should.ThrowAsync<NotFoundException>(() =>
            handler.Handle(new DeleteBookingCommand(bookingId), CancellationToken.None));
    }

    [Fact]
    public async Task DeleteBooking_WhenUserIsNotOwner_ThrowsUnauthorizedException()
    {
        var booking = CreateBooking(userId: "user1");
        SetupUser("user2");
        _bookingRepositoryMock
            .Setup(x => x.GetBookingByIdAsync(booking.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(booking);

        var handler = CreateDeleteBookingHandler();

        await Should.ThrowAsync<UnauthorizedException>(() =>
            handler.Handle(new DeleteBookingCommand(booking.Id), CancellationToken.None));
    }

    [Fact]
    public async Task UpdateBooking_WhenDatesAreAvailable_UpdatesDatesAndTotalPrice()
    {
        var booking = CreateBooking(userId: "user1", price: 100);
        var command = new UpdateBookingCommand(
            booking.Id,
            new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 4, 0, 0, 0, DateTimeKind.Utc));
        SetupUser("user1");
        _bookingRepositoryMock
            .Setup(x => x.GetBookingByIdAsync(booking.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(booking);
        _bookingRepositoryMock
            .Setup(x => x.IsBookingAvailableAsync(
                booking.ApartmentId,
                command.StartDate,
                command.EndDate,
                It.IsAny<CancellationToken>(),
                booking.Id))
            .ReturnsAsync(true);
        _bookingRepositoryMock
            .Setup(x => x.UpdateBookingAsync(booking, It.IsAny<CancellationToken>()))
            .ReturnsAsync(booking);

        var handler = CreateUpdateBookingHandler();

        var result = await handler.Handle(command, CancellationToken.None);

        result.StartDate.ShouldBe(command.StartDate);
        result.EndDate.ShouldBe(command.EndDate);
        result.TotalPrice.ShouldBe(300);
        _unitOfWorkMock.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateBooking_WhenStartDateIsNotEarlierThanEndDate_ThrowsArgumentException()
    {
        var handler = CreateUpdateBookingHandler();
        var command = new UpdateBookingCommand(
            Guid.NewGuid(),
            new DateTime(2026, 12, 5),
            new DateTime(2026, 12, 5));

        await Should.ThrowAsync<ArgumentException>(() =>
            handler.Handle(command, CancellationToken.None));

        _unitOfWorkMock.Verify(
            x => x.BeginTransactionAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateBooking_WhenBookingDoesNotExist_ThrowsNotFoundException()
    {
        var bookingId = Guid.NewGuid();
        _bookingRepositoryMock
            .Setup(x => x.GetBookingByIdAsync(bookingId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Booking?)null);

        var handler = CreateUpdateBookingHandler();
        var command = new UpdateBookingCommand(bookingId, DateTime.UtcNow, DateTime.UtcNow.AddDays(1));

        await Should.ThrowAsync<NotFoundException>(() =>
            handler.Handle(command, CancellationToken.None));

        _unitOfWorkMock.Verify(x => x.RollbackAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateBooking_WhenUserIsNotOwner_ThrowsUnauthorizedException()
    {
        var booking = CreateBooking(userId: "user1");
        SetupUser("user2");
        _bookingRepositoryMock
            .Setup(x => x.GetBookingByIdAsync(booking.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(booking);

        var handler = CreateUpdateBookingHandler();
        var command = new UpdateBookingCommand(booking.Id, DateTime.UtcNow, DateTime.UtcNow.AddDays(1));

        await Should.ThrowAsync<UnauthorizedException>(() =>
            handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateBooking_WhenDatesAreOccupied_ThrowsConflictException()
    {
        var booking = CreateBooking(userId: "user1");
        SetupUser("user1");
        _bookingRepositoryMock
            .Setup(x => x.GetBookingByIdAsync(booking.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(booking);
        _bookingRepositoryMock
            .Setup(x => x.IsBookingAvailableAsync(
                booking.ApartmentId,
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>(),
                booking.Id))
            .ReturnsAsync(false);

        var handler = CreateUpdateBookingHandler();
        var command = new UpdateBookingCommand(booking.Id, DateTime.UtcNow, DateTime.UtcNow.AddDays(1));

        await Should.ThrowAsync<ConflictException>(() =>
            handler.Handle(command, CancellationToken.None));

        _bookingRepositoryMock.Verify(
            x => x.UpdateBookingAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetBookingById_WhenBookingBelongsToUser_ReturnsBookingModel()
    {
        var booking = CreateBooking(userId: "user1");
        SetupUser("user1");
        _bookingRepositoryMock
            .Setup(x => x.GetBookingByIdAsync(booking.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(booking);

        var handler = new GetBookingByIdQueryHandler(
            _bookingRepositoryMock.Object,
            _userContextServiceMock.Object);

        var result = await handler.Handle(
            new GetBookingByIdQuery(booking.Id),
            CancellationToken.None);

        result.ShouldNotBeNull();
        result.Id.ShouldBe(booking.Id);
        result.ApartmentName.ShouldBe("Test Apartment");
    }

    [Fact]
    public async Task GetBookingById_WhenBookingDoesNotExist_ThrowsNotFoundException()
    {
        var bookingId = Guid.NewGuid();
        _bookingRepositoryMock
            .Setup(x => x.GetBookingByIdAsync(bookingId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Booking?)null);

        var handler = new GetBookingByIdQueryHandler(
            _bookingRepositoryMock.Object,
            _userContextServiceMock.Object);

        await Should.ThrowAsync<NotFoundException>(() =>
            handler.Handle(new GetBookingByIdQuery(bookingId), CancellationToken.None));
    }

    [Fact]
    public async Task GetBookingById_WhenUserIsNotOwner_ThrowsUnauthorizedException()
    {
        var booking = CreateBooking(userId: "user1");
        SetupUser("user2");
        _bookingRepositoryMock
            .Setup(x => x.GetBookingByIdAsync(booking.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(booking);

        var handler = new GetBookingByIdQueryHandler(
            _bookingRepositoryMock.Object,
            _userContextServiceMock.Object);

        await Should.ThrowAsync<UnauthorizedException>(() =>
            handler.Handle(new GetBookingByIdQuery(booking.Id), CancellationToken.None));
    }

    private DeleteBookingCommandHandler CreateDeleteBookingHandler() =>
        new(
            _bookingRepositoryMock.Object,
            _userContextServiceMock.Object);

    private UpdateBookingCommandHandler CreateUpdateBookingHandler() =>
        new(
            _bookingRepositoryMock.Object,
            _userContextServiceMock.Object,
            _unitOfWorkMock.Object);

    private void SetupUser(string userId)
    {
        _userContextServiceMock
            .Setup(x => x.GetUserContext())
            .Returns(new UserContext { UserId = userId });
    }

    private static Booking CreateBooking(string userId, decimal price = 100)
    {
        return new Booking
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ApartmentId = Guid.NewGuid(),
            StartDate = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2026, 11, 3, 0, 0, 0, DateTimeKind.Utc),
            TotalPrice = 200,
            Apartment = new Apartment
            {
                Id = Guid.NewGuid(),
                Name = "Test Apartment",
                Price = price
            }
        };
    }
}
