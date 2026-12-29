using HmmApp.Application.DTOs.Homes;

namespace HmmApp.Application.DTOs.Dashboard;

public sealed record DashboardResponse(
    IReadOnlyList<HomeTaskDto> PendingTasks,
    IReadOnlyList<EconomySummaryDto> EconomySummaries,
    IReadOnlyList<ShopListItemDto> PendingShopList);
