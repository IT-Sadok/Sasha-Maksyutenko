namespace BookingSystem.API.Services;

public sealed class ImportStatusService
{
    private volatile bool _isImporting;

    public bool IsImporting
    {
        get => _isImporting;
        set => _isImporting = value;
    }
}
