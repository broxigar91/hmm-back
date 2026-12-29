using HmmApp.Application.DTOs.Dashboard;

namespace HmmApp.Application.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardResponse> GetDashboardAsync(long userId, CancellationToken cancellationToken);
}
