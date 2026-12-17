

namespace BookingSystem.DataMigration.Interfaces;

public interface IDataImportService
{
    Task ImportAsync(string filePath);
}
