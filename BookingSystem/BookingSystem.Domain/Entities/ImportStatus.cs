namespace BookingSystem.Domain.Entities;

public class ImportStatus
{
    public int Id { get; set; }
    public bool IsImporting { get; set; }
    public DateTime LastUpdated { get; set; }
}
