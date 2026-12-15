using BookingSystem.Application.Models;
using BookingSystem.Application.Features.Bookings.Commands.CreateBooking;
using BookingSystem.Application.Features.Bookings.Queries.GetMyBookings;
using BookingSystem.Application.Interfaces;
using BookingSystem.Domain.Entities;
using Moq;
using Shouldly;

namespace BookingSystem.Tests;

    public class BookingServiceTests
    {
        private readonly Mock<IUserContextService> _userContextServiceMock;
        private readonly Mock<IBookingRepository> _bookingRepositoryMock;
        private readonly Mock<IApartmentRepository> _apartmentRepositoryMock;
        private readonly CreateBookingCommandHandler _createBookingHandler;
        private readonly GetMyBookingsQueryHandler _getMyBookingsHandler;

        public BookingServiceTests()
        {
            _bookingRepositoryMock = new Mock<IBookingRepository>();
            _apartmentRepositoryMock = new Mock<IApartmentRepository>();
            _userContextServiceMock = new Mock<IUserContextService>();
            _createBookingHandler = new CreateBookingCommandHandler(
                _bookingRepositoryMock.Object,
                _apartmentRepositoryMock.Object,
                _userContextServiceMock.Object,
                new Mock<IUnitOfWork>().Object);
            _getMyBookingsHandler = new GetMyBookingsQueryHandler(_bookingRepositoryMock.Object, _userContextServiceMock.Object);
        }

        [Fact]
        public async Task CreateBookingAsync_WhenApartmentIsAvailable_ReturnsBookingModel()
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
            var request = new CreateBookingCommand(apartmentId,
                new DateTime(2026,12,1,0,0,0,DateTimeKind.Utc),
                new DateTime(2026,12,5,0,0,0,DateTimeKind.Utc));
            _userContextServiceMock.Setup(x => x.GetUserContext()).Returns(new UserContext { UserId = "user1" });
            _bookingRepositoryMock.Setup(x=>x.IsBookingAvailableAsync(apartmentId, request.StartDate, request.EndDate)).ReturnsAsync(true);
            _apartmentRepositoryMock.Setup(x=>x.GetApartmentByIdAsync(apartmentId)).ReturnsAsync(apartment);
            _bookingRepositoryMock
                .Setup(x => x.CreateBookingAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking booking, CancellationToken _) => { booking.Id = Guid.NewGuid(); return booking; });
            //Act
            var result = await _createBookingHandler.Handle(request, CancellationToken.None);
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
            _userContextServiceMock.Setup(x => x.GetUserContext()).Returns(new UserContext { UserId = "user1" });
            _bookingRepositoryMock
                .Setup(x => x.GetBookingsByUserIdAsync(userId, 1, 10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Booking>(bookings, bookings.Count, 1, 10));
            //Act
            var result = await _getMyBookingsHandler.Handle(new GetMyBookingsQuery(), CancellationToken.None);
            //Assert
            result.ShouldNotBeNull();
            result.Items.Count().ShouldBe(1);
            result.Items.First().ApartmentName.ShouldBe("Test Apartment");
        }
    }
