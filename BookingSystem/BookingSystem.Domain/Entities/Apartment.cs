using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Entities;

public class Apartment
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string HostId { get; set; }
    public ApartmentStatus Status { get; set; }
    public decimal Price { get; set; }
    public int NumberOfRooms { get; set; }
    public string? ExternalId { get; set; }
    public string? Metadata { get; set; }
}
