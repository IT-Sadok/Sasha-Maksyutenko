using BookingSystem.Domain.Enums;

namespace BookingSystem.Application.Models;

public class ApartmentModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string HostId { get; set; }
    public ApartmentStatus Status { get; set; }
    public decimal Price { get; set; }
    public int NumberOfRooms { get; set; }
}
