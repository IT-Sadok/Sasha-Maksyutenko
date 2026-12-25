using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Models;
using Dapper;
using BookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public class StatisticsRepository(AppDbContext context) : IStatisticsRepository
{
    private const string RevenueByHostSql = """
        SELECT "Apartments"."HostId",
               SUM("Bookings"."TotalPrice") AS "TotalRevenue"
        FROM "Bookings"
        JOIN "Apartments" ON "Apartments"."Id" = "Bookings"."ApartmentId"
        GROUP BY "Apartments"."HostId";
        """;

    private const string BookingCountByHostSql = """
        SELECT "Apartments"."HostId",
               COUNT(*) AS "BookingCount"
        FROM "Bookings"
        JOIN "Apartments" ON "Apartments"."Id" = "Bookings"."ApartmentId"
        GROUP BY "Apartments"."HostId";
        """;

    private const string PriceQuantilesSql = """
        SELECT
            PERCENTILE_CONT(0.25) WITHIN GROUP (ORDER BY "Price") AS "Q1",
            PERCENTILE_CONT(0.50) WITHIN GROUP (ORDER BY "Price") AS "Median",
            PERCENTILE_CONT(0.75) WITHIN GROUP (ORDER BY "Price") AS "Q3"
        FROM "Apartments";
        """;

    private const string TopHostsByRevenueSql = """
        SELECT "Apartments"."HostId",
               SUM("Bookings"."TotalPrice") AS "TotalRevenue"
        FROM "Bookings"
        JOIN "Apartments" ON "Apartments"."Id" = "Bookings"."ApartmentId"
        GROUP BY "Apartments"."HostId"
        HAVING SUM("Bookings"."TotalPrice") > @Threshold;
        """;

    private const string AvgBookingDurationByHostSql = """
        SELECT "Apartments"."HostId",
               AVG(EXTRACT(EPOCH FROM ("Bookings"."EndDate" - "Bookings"."StartDate")) / 86400) AS "AvgDurationDays"
        FROM "Bookings"
        JOIN "Apartments" ON "Apartments"."Id" = "Bookings"."ApartmentId"
        GROUP BY "Apartments"."HostId";
        """;

    private System.Data.Common.DbConnection Connection => context.Database.GetDbConnection();

    public async Task<IReadOnlyCollection<HostAvgDurationModel>> GetAvgBookingDurationByHostAsync(CancellationToken cancellationToken)
    {
        var command = new CommandDefinition(AvgBookingDurationByHostSql, cancellationToken: cancellationToken);
        return (await Connection.QueryAsync<HostAvgDurationModel>(command)).ToList();
    }

    public async Task<IReadOnlyCollection<HostBookingCountModel>> GetBookingCountByHostAsync(CancellationToken cancellationToken)
    {
        var command = new CommandDefinition(BookingCountByHostSql, cancellationToken: cancellationToken);
        return (await Connection.QueryAsync<HostBookingCountModel>(command)).ToList();
    }

    public async Task<PriceQuantilesModel> GetPriceQuantilesAsync(CancellationToken cancellationToken)
    {
        var command = new CommandDefinition(PriceQuantilesSql, cancellationToken: cancellationToken);
        return await Connection.QuerySingleAsync<PriceQuantilesModel>(command);
    }

    public async Task<IReadOnlyCollection<HostRevenueModel>> GetRevenueByHostAsync(CancellationToken cancellationToken)
    {
        var command = new CommandDefinition(RevenueByHostSql, cancellationToken: cancellationToken);
        return (await Connection.QueryAsync<HostRevenueModel>(command)).ToList();
    }

    public async Task<IReadOnlyCollection<HostRevenueModel>> GetTopHostsByRevenueAsync(decimal threshold, CancellationToken cancellationToken)
    {
        var command = new CommandDefinition(
            TopHostsByRevenueSql,
            new { Threshold = threshold },
            cancellationToken: cancellationToken);
        return (await Connection.QueryAsync<HostRevenueModel>(command)).ToList();
    }
}
