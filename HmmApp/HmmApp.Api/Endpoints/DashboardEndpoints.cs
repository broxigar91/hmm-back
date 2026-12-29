using HmmApp.Api.Auth;
using HmmApp.Application.DTOs.Dashboard;
using HmmApp.Application.Services.Interfaces;

namespace HmmApp.Api.Endpoints;

public static class DashboardEndpoints
{
    public static RouteGroupBuilder MapDashboardEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/dashboard")
            .WithTags("Dashboard")
            .RequireAuthorization();

        group.MapGet("/", async (
            HttpContext httpContext,
            IDashboardService dashboardService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var response = await dashboardService.GetDashboardAsync(userId, cancellationToken);
            return Results.Ok(response);
        })
        .Produces<DashboardResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        return api;
    }
}
