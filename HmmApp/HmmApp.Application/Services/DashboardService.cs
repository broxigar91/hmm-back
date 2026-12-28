using HmmApp.Application.Common;
using HmmApp.Application.DTOs.Dashboard;
using HmmApp.Application.DTOs.Homes;
using HmmApp.Application.Services.Interfaces;
using HmmApp.Application.Common.Interfaces;
using HmmApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HmmApp.Application.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly IHmmDbContext _dbContext;

    public DashboardService(IHmmDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DashboardResponse> GetDashboardAsync(long userId, CancellationToken cancellationToken)
    {
        var homeIds = await _dbContext.HomeUsers
            .AsNoTracking()
            .Where(hu => hu.UserId == userId)
            .Select(hu => hu.HomeId)
            .ToListAsync(cancellationToken);

        var rawTasks = await _dbContext.HomeTasks
            .AsNoTracking()
            .Where(t => t.UserId == userId && !t.IsCompleted)
            .Include(t => t.Home)
            .Include(t => t.User)
            .ToListAsync(cancellationToken);

        var pendingTasks = rawTasks
            .OrderByDescending(t => GetPriorityRank(t.PriorityLevel))
            .ThenBy(t => t.CreatedAt)
            .Select(t => new HomeTaskDto(
                t.Id,
                t.HomeId,
                t.Home.Name,
                t.UserId,
                $"{t.User.FirstName} {t.User.LastName}".Trim(),
                t.CreatedByUserId,
                t.Description,
                t.Type,
                t.PriorityLevel,
                t.IsCompleted,
                new DateTimeOffset(DateTime.SpecifyKind(t.CreatedAt, DateTimeKind.Utc)),
                t.CompletedAt))
            .ToList();

        var economies = await _dbContext.Economies
            .AsNoTracking()
            .Where(e => e.UserId == userId || (e.HomeId != null && homeIds.Contains(e.HomeId.Value)))
            .Include(e => e.Home)
            .Include(e => e.EconomicEntries)
            .ToListAsync(cancellationToken);

        var economySummaries = economies
            .OrderBy(e => e.UserId != null ? 0 : 1)
            .ThenBy(e => e.Home != null ? e.Home.Name : string.Empty)
            .Select(e =>
            {
                var totalIncome = e.EconomicEntries
                    .Where(en => en.EEType == EconomicEntryType.Income)
                    .Sum(en => en.Value);
                var totalExpenses = e.EconomicEntries
                    .Where(en => en.EEType != EconomicEntryType.Income)
                    .Sum(en => en.Value);
                var scope = e.UserId != null ? EconomyScope.Personal : EconomyScope.Home;
                var label = e.UserId != null ? "Economía personal" : (e.Home?.Name ?? "Hogar");
                return new EconomySummaryDto(
                    e.Id,
                    scope,
                    e.HomeId,
                    label,
                    totalIncome,
                    totalExpenses,
                    totalIncome - totalExpenses);
            })
            .ToList();

        var pendingShopList = await _dbContext.ShopLists
            .AsNoTracking()
            .Where(sl => homeIds.Contains(sl.HomeId) && !sl.IsPurchased)
            .Include(sl => sl.Home)
            .Include(sl => sl.Product)
            .OrderBy(sl => sl.HomeId)
            .ThenByDescending(sl => sl.CreatedAt)
            .Select(sl => new ShopListItemDto(
                sl.Id,
                sl.HomeId,
                sl.Home.Name,
                sl.ProductId,
                sl.Product.Name ?? string.Empty,
                sl.Product.Type,
                sl.Quantity,
                sl.IsPurchased,
                sl.CreatedAt))
            .ToListAsync(cancellationToken);

        return new DashboardResponse(pendingTasks, economySummaries, pendingShopList);
    }

    private static int GetPriorityRank(PriorityLevel? priorityLevel) => priorityLevel switch
    {
        PriorityLevel.VeryHigh => 5,
        PriorityLevel.High => 4,
        PriorityLevel.Medium => 3,
        PriorityLevel.Low => 2,
        PriorityLevel.VeryLow => 1,
        _ => 0
    };
}
