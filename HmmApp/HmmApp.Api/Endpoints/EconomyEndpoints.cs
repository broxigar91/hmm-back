using HmmApp.Api.Auth;
using HmmApp.Application.DTOs.Dashboard;
using HmmApp.Application.DTOs.Economy;
using HmmApp.Application.Services.Interfaces;
using HmmApp.Domain.Enums;

namespace HmmApp.Api.Endpoints;

public static class EconomyEndpoints
{
    public static RouteGroupBuilder MapEconomyEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/economies")
            .WithTags("Economies")
            .RequireAuthorization();

        group.MapGet("/", async (
            HttpContext httpContext,
            IEconomyService economyService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var economies = await economyService.GetEconomiesAsync(userId, cancellationToken);
            return Results.Ok(economies);
        })
        .Produces<IReadOnlyList<EconomySummaryDto>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapPost("/", async (
            CreateEconomyRequest request,
            HttpContext httpContext,
            IEconomyService economyService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var economy = await economyService.CreateEconomyAsync(userId, request, cancellationToken);
            return Results.Created($"/api/economies/{economy.EconomyId}", economy);
        })
        .Produces<EconomySummaryDto>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapGet("/{economyId:long}", async (
            long economyId,
            HttpContext httpContext,
            IEconomyService economyService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var economy = await economyService.GetEconomyByIdAsync(userId, economyId, cancellationToken);
            return Results.Ok(economy);
        })
        .Produces<EconomySummaryDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapGet("/{economyId:long}/entries", async (
            long economyId,
            DateOnly? from,
            DateOnly? to,
            EconomicEntryType? eeType,
            HttpContext httpContext,
            IEconomyService economyService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var entries = await economyService.GetEntriesAsync(userId, economyId, from, to, eeType, cancellationToken);
            return Results.Ok(entries);
        })
        .Produces<IReadOnlyList<EconomicEntryDto>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{economyId:long}/entries", async (
            long economyId,
            CreateEconomicEntryRequest request,
            HttpContext httpContext,
            IEconomyService economyService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var entry = await economyService.CreateEntryAsync(userId, economyId, request, cancellationToken);
            return Results.Created($"/api/economies/{economyId}/entries/{entry.Id}", entry);
        })
        .Produces<EconomicEntryDto>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPut("/{economyId:long}/entries/{entryId:long}", async (
            long economyId,
            long entryId,
            UpdateEconomicEntryRequest request,
            HttpContext httpContext,
            IEconomyService economyService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var entry = await economyService.UpdateEntryAsync(userId, economyId, entryId, request, cancellationToken);
            return Results.Ok(entry);
        })
        .Produces<EconomicEntryDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapDelete("/{economyId:long}/entries/{entryId:long}", async (
            long economyId,
            long entryId,
            HttpContext httpContext,
            IEconomyService economyService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            await economyService.DeleteEntryAsync(userId, economyId, entryId, cancellationToken);
            return Results.NoContent();
        })
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        return api;
    }
}
