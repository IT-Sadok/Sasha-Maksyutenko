using BookingSystem.Application.DTOs;
using BookingSystem.Application.Features.Bookings.Commands.CreateBooking;
using BookingSystem.Application.Features.Bookings.Queries.GetMyBookings;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BookingsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDTO bookingDTO, CancellationToken cancellationToken)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }

                var result = await _mediator.Send(
                    new CreateBookingCommand(bookingDTO.ApartmentId, bookingDTO.StartDate, bookingDTO.EndDate, userId),
                    cancellationToken);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}, Booking creation failed");
            }
        }
        [HttpGet("my")]
        [Authorize]
        public async Task<IActionResult> GetMyBookings(CancellationToken cancellationToken)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }

                var result = await _mediator.Send(new GetMyBookingsQuery(userId), cancellationToken);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}, Failed to retrieve bookings");
            }
        }
    }
}
