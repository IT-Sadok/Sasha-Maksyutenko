using BookingSystem.Application.Features.Apartments.Commands.CreateApartment;
using BookingSystem.Application.Features.Apartments.Queries.GetApartmentById;
using BookingSystem.Application.Features.Apartments.Queries.GetApartments;
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using Moq;
using Shouldly;

namespace BookingSystem.Tests;

    public class ApartmentServiceTests
    {
        private readonly Mock<IApartmentRepository> _apartmentRepositoryMock;
        private readonly Mock<IUserContextService> _userContextServiceMock;
        private readonly GetApartmentByIdQueryHandler _getApartmentByIdHandler;
        private readonly GetApartmentsQueryHandler _getApartmentsHandler;
        private readonly CreateApartmentCommandHandler _createApartmentHandler;

        public ApartmentServiceTests()
        {
            _userContextServiceMock = new Mock<IUserContextService>();
            _apartmentRepositoryMock = new Mock<IApartmentRepository>();
            _getApartmentByIdHandler = new GetApartmentByIdQueryHandler(_apartmentRepositoryMock.Object);
            _getApartmentsHandler = new GetApartmentsQueryHandler(_apartmentRepositoryMock.Object);
            _createApartmentHandler = new CreateApartmentCommandHandler(_apartmentRepositoryMock.Object, _userContextServiceMock.Object);
        }

        [Fact]
        public async Task GetApartmentByIdAsync_WhenApartmentExists_ReturnsApartmentModel()
        {
            //Arrange
            var apartmentId = Guid.NewGuid();
            var aparment = new Apartment
            {
                Id = apartmentId,
                Name = "Test Apartment",
                HostId = "host1",
                Status = ApartmentStatus.Available,
                Price = 100,
                NumberOfRooms = 2
            };
            _userContextServiceMock.Setup(x => x.GetUserContext()).Returns(new UserContext { UserId = "host1" });
            _apartmentRepositoryMock.Setup(x=>x.GetApartmentByIdAsync(apartmentId)).ReturnsAsync(aparment);
            //Act
            var result=await _getApartmentByIdHandler.Handle(new GetApartmentByIdQuery(apartmentId), CancellationToken.None);
            //Assert
            result.ShouldNotBeNull();
            result.Name.ShouldBe("Test Apartment");
        }

        [Fact]
        public async Task GetApartmentByIdAsync_WhenApartmentNotFound_ReturnsResult()
        {
            //Arrange
            var apartmentId=Guid.NewGuid();
            _apartmentRepositoryMock.Setup(x => x.GetApartmentByIdAsync(apartmentId))!.ReturnsAsync((Apartment?)null);
            _userContextServiceMock.Setup(x => x.GetUserContext()).Returns(new UserContext { UserId = "host1" });
            
            //Act
            var result=await _getApartmentByIdHandler.Handle(new GetApartmentByIdQuery(apartmentId), CancellationToken.None);
            
            //Assert
            result.ShouldBeNull();
        }

        [Fact]
        public async Task ListApartmentsAsync_ReturnsAllApartments()
        {
            //Arrange
            var apartments = new List<Apartment>
            {
                new Apartment { Id = Guid.NewGuid(), Name = "Apartment 1", HostId = "host1", Status = ApartmentStatus.Available, Price = 100, NumberOfRooms = 2 },
                new Apartment { Id = Guid.NewGuid(), Name = "Apartment 2", HostId = "host2", Status = ApartmentStatus.Unavailable, Price = 150, NumberOfRooms = 3 }
            };
            _userContextServiceMock.Setup(x => x.GetUserContext()).Returns(new UserContext { UserId = "host1" });
            _apartmentRepositoryMock
                .Setup(x => x.GetAllAsync(null, null, 1, 10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PagedResult<Apartment>(apartments, apartments.Count, 1, 10));
            
            //Act
            var result = await _getApartmentsHandler.Handle(new GetApartmentsQuery(), CancellationToken.None);
            
            //Assert
            result.ShouldNotBeNull();
            result.Items.Count().ShouldBe(2);
        }

        [Fact]
        public async Task CreateApartmentAsync_ReturnsApartmentModelWithCorrectHostId()
        {
            // Arrange
            var hostId = "host1";
            var createCommand = new CreateApartmentCommand("New Apartment", 200, 3, ApartmentStatus.Available);
            _userContextServiceMock.Setup(x => x.GetUserContext()).Returns(new UserContext { UserId = "host1" });
            _apartmentRepositoryMock
                .Setup(x => x.AddApartmentAsync(It.IsAny<Apartment>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Apartment apartment, CancellationToken _) => { apartment.Id = Guid.NewGuid(); return apartment; });
           
            // Act
            var result = await _createApartmentHandler.Handle(createCommand, CancellationToken.None);
            
            // Assert
            result.ShouldNotBeNull();
            result.HostId.ShouldBe(hostId);
            result.Name.ShouldBe("New Apartment");
        }
    }
