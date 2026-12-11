
namespace BookingSystem.Application.Models;

    public class CreateBookingRequest
    {
        public Guid ApartmentId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
