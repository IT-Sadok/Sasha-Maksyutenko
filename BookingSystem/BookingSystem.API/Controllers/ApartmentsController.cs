using BookingSystem.Application.DTOs;
using BookingSystem.Application.Features.Apartments.Commands.CreateApartment;
using BookingSystem.Application.Features.Apartments.Queries.GetApartmentById;
using BookingSystem.Application.Features.Apartments.Queries.GetApartments;
using BookingSystem.Application.Features.Apartments.Queries.GetAvailableApartments;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApartmentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ApartmentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateApartment([FromBody] ApartmentDto apartmentDto, CancellationToken cancellationToken)
        {
            var hostId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _mediator.Send(
                new CreateApartmentCommand(apartmentDto.Name, apartmentDto.Price, apartmentDto.NumberOfRooms, apartmentDto.IsAvailable, hostId!),
                cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetApartments(CancellationToken cancellationToken)
        {
            var apartments = await _mediator.Send(new GetApartmentsQuery(), cancellationToken);
            return Ok(apartments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetApartment(Guid id, CancellationToken cancellationToken)
        {
            var apartment = await _mediator.Send(new GetApartmentByIdQuery(id), cancellationToken);
            if (apartment == null)
            {
                return NotFound();
            }
            return Ok(apartment);
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableApartments([FromQuery] DateTime start, [FromQuery] DateTime end, CancellationToken cancellationToken)
        {
            var apartments = await _mediator.Send(new GetAvailableApartmentsQuery(start, end), cancellationToken);
            return Ok(apartments);
        }
    }
}
