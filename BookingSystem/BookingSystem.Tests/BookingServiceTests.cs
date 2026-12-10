
using BookingSystem.Application.DTOs;
using BookingSystem.Application.Features.Bookings.Commands.CreateBooking;
using BookingSystem.Application.Features.Bookings.Queries.GetMyBookings;
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using Moq;
using Shouldly;

namespace BookingSystem.Tests;

    public class BookingServiceTests
    {
        private readonly Mock<IBookingRepository> _bookingRepositoryMock;
        private readonly Mock<IApartmentRepository> _apartmentRepositoryMock;
        private readonly CreateBookingCommandHandler _createBookingHandler;
        private readonly GetMyBookingsQueryHandler _getMyBookingsHandler;

        public BookingServiceTests()
        {
            _bookingRepositoryMock = new Mock<IBookingRepository>();
            _apartmentRepositoryMock = new Mock<IApartmentRepository>();
            _createBookingHandler = new CreateBookingCommandHandler(_bookingRepositoryMock.Object, _apartmentRepositoryMock.Object);
            _getMyBookingsHandler = new GetMyBookingsQueryHandler(_bookingRepositoryMock.Object);
        }

        [Fact]
        public async Task CreateBookingAsync_WhenApartmentIsAvailable_ReturnsBookingDto()
        {
            //Arrange
            var userId= "user1";
            var apartmentId=Guid.NewGuid();
            var apartment = new Apartment
            {
                Id = apartmentId,
                Name = "Test Apartment",
                Price = 100,
                HostId = "host1"
            };
            var dto=new CreateBookingCommand(apartmentId,
                new DateTime(2026,12,1,0,0,0,DateTimeKind.Utc),
                new DateTime(2026,12,5,0,0,0,DateTimeKind.Utc), userId);
            _bookingRepositoryMock.Setup(x=>x.IsBookingAvailableAsync(apartmentId,dto.StartDate, dto.EndDate)).ReturnsAsync(true);
            _apartmentRepositoryMock.Setup(x=>x.GetApartmentByIdAsync(apartmentId)).ReturnsAsync(apartment);
            _bookingRepositoryMock.Setup(x => x.CreateBookingAsync(It.IsAny<Booking>())).ReturnsAsync((Booking booking) => { booking.Id=Guid.NewGuid(); return booking; });
            //Act
            var result = await _createBookingHandler.Handle(dto, CancellationToken.None);
            //Assert
            result.ShouldNotBeNull();
            result.TotalPrice.ShouldBe(400);
            result.ApartmentName.ShouldBe("Test Apartment");
        }

        [Fact]
        public async Task GetBookingsByuserIdAsync_ReturnsUserBookings()
        {
            //Arrange
            var userId = "user1";
            var apartmentId = Guid.NewGuid();
            var bookings = new List<Booking>
            {
                new Booking
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    ApartmentId = apartmentId,
                    StartDate = new DateTime(2026, 12, 1,0,0,0,DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 12, 5,0,0,0,DateTimeKind.Utc),
                    TotalPrice = 400,
                    Apartment=new Apartment{Name="Test Apartment"}
                },
            };
            _bookingRepositoryMock.Setup(x => x.GetBookingsByUserIdAsync(userId)).ReturnsAsync(bookings);
            //Act
            var result = await _getMyBookingsHandler.Handle(new GetMyBookingsQuery(userId), CancellationToken.None);
            //Assert
            result.ShouldNotBeNull();
            result.Count().ShouldBe(1);
            result.First().ApartmentName.ShouldBe("Test Apartment");
        }
    }
