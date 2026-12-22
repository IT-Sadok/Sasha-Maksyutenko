
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using BookingSystem.Infrastructure.Options;
using Dapper;
using Microsoft.Extensions.Options;
using Npgsql;
using System.Reflection;

namespace BookingSystem.Infrastructure.Repositories;

public class StatisticsRepository(IOptions<DatabaseOptions> options) : IStatisticsRepository
{
    private readonly string connectionString = options.Value.ConnectionString;
    private static string ReadSql(string fileName)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = $"BookingSystem.Infrastructure.SqlScripts.{fileName}";
        using var stream = assembly.GetManifestResourceStream(resourceName)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    public async Task<IReadOnlyCollection<HostAvgDurationModel>> GetAvgBookingDurationByHostAsync(CancellationToken cancellationToken)
    {
        var sql = ReadSql("AvgBookingDurationByHost.sql");
        using var connection = new NpgsqlConnection(connectionString);
        return (await connection.QueryAsync<HostAvgDurationModel>(sql)).ToList();
    }

    public async Task<IReadOnlyCollection<HostBookingCountModel>> GetBookingCountByHostAsync(CancellationToken cancellationToken)
    {
        var sql = ReadSql("BookingCountByHost.sql");
        using var connection = new NpgsqlConnection(connectionString);
        return (await connection.QueryAsync<HostBookingCountModel>(sql)).ToList();
    }

    public async Task<PriceQuantilesModel> GetPriceQuantilesAsync(CancellationToken cancellationToken)
    {
        var sql = ReadSql("PriceQuantiles.sql");
        using var connection = new NpgsqlConnection(connectionString);
        return await connection.QuerySingleAsync<PriceQuantilesModel>(sql);
    }

    public async Task<IReadOnlyCollection<HostRevenueModel>> GetRevenueByHostAsync(CancellationToken cancellationToken)
    {
        var sql = ReadSql("RevenueByHost.sql");
        using var connection = new NpgsqlConnection(connectionString);
        return (await connection.QueryAsync<HostRevenueModel>(sql)).ToList();
    }

    public async Task<IReadOnlyCollection<HostRevenueModel>> GetTopHostsByRevenueAsync(decimal threshold, CancellationToken cancellationToken)
    {
        var sql = ReadSql("TopHostsByRevenue.sql");
        using var connection = new NpgsqlConnection(connectionString);
        return (await connection.QueryAsync<HostRevenueModel>(sql, new { Threshold = threshold })).ToList();
    }
}
