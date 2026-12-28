using HmmApp.Api.Auth;
using HmmApp.Application.DTOs.Homes;
using HmmApp.Application.Services.Interfaces;
using HmmApp.Domain.Enums;

namespace HmmApp.Api.Endpoints;

public static class HomeEndpoints
{
    public static RouteGroupBuilder MapHomeEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/homes")
            .WithTags("Homes")
            .RequireAuthorization();

        group.MapGet("/", async (
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var homes = await homeService.GetHomesAsync(userId, cancellationToken);
            return Results.Ok(homes);
        })
        .Produces<IReadOnlyList<HomeDto>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapGet("/{homeId:long}", async (
            long homeId,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var home = await homeService.GetHomeByIdAsync(userId, homeId, cancellationToken);
            return Results.Ok(home);
        })
        .Produces<HomeDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", async (
            CreateHomeRequest request,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var home = await homeService.CreateHomeAsync(userId, request, cancellationToken);
            return Results.Created($"/api/homes/{home.Id}", home);
        })
        .Produces<HomeDto>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapPut("/{homeId:long}", async (
            long homeId,
            UpdateHomeRequest request,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var home = await homeService.UpdateHomeAsync(userId, homeId, request, cancellationToken);
            return Results.Ok(home);
        })
        .Produces<HomeDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapDelete("/{homeId:long}", async (
            long homeId,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            await homeService.DeleteHomeAsync(userId, homeId, cancellationToken);
            return Results.NoContent();
        })
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapGet("/{homeId:long}/members", async (
            long homeId,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var members = await homeService.GetMembersAsync(userId, homeId, cancellationToken);
            return Results.Ok(members);
        })
        .Produces<IReadOnlyList<HomeMemberDto>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{homeId:long}/members", async (
            long homeId,
            AddHomeMemberRequest request,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var member = await homeService.AddMemberAsync(userId, homeId, request, cancellationToken);
            return Results.Created($"/api/homes/{homeId}/members/{member.UserId}", member);
        })
        .Produces<HomeMemberDto>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{homeId:long}/members/{userId:long}", async (
            long homeId,
            long userId,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var currentUserId = httpContext.User.GetUserId();
            await homeService.RemoveMemberAsync(currentUserId, homeId, userId, cancellationToken);
            return Results.NoContent();
        })
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapGet("/{homeId:long}/tasks", async (
            long homeId,
            bool? isCompleted,
            long? assignedUserId,
            TaskType? type,
            PriorityLevel? priorityLevel,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var tasks = await homeService.GetTasksAsync(
                userId,
                homeId,
                isCompleted,
                assignedUserId,
                type,
                priorityLevel,
                cancellationToken);

            return Results.Ok(tasks);
        })
        .Produces<IReadOnlyList<HomeTaskDto>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{homeId:long}/tasks", async (
            long homeId,
            CreateHomeTaskRequest request,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var task = await homeService.CreateTaskAsync(userId, homeId, request, cancellationToken);
            return Results.Created($"/api/homes/{homeId}/tasks/{task.Id}", task);
        })
        .Produces<HomeTaskDto>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPut("/{homeId:long}/tasks/{taskId:long}", async (
            long homeId,
            long taskId,
            UpdateHomeTaskRequest request,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var task = await homeService.UpdateTaskAsync(userId, homeId, taskId, request, cancellationToken);
            return Results.Ok(task);
        })
        .Produces<HomeTaskDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPatch("/{homeId:long}/tasks/{taskId:long}/completion", async (
            long homeId,
            long taskId,
            UpdateTaskCompletionRequest request,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var task = await homeService.SetTaskCompletionAsync(userId, homeId, taskId, request, cancellationToken);
            return Results.Ok(task);
        })
        .Produces<HomeTaskDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapDelete("/{homeId:long}/tasks/{taskId:long}", async (
            long homeId,
            long taskId,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            await homeService.DeleteTaskAsync(userId, homeId, taskId, cancellationToken);
            return Results.NoContent();
        })
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapGet("/{homeId:long}/shop-list", async (
            long homeId,
            bool? isPurchased,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var items = await homeService.GetShopListAsync(userId, homeId, isPurchased, cancellationToken);
            return Results.Ok(items);
        })
        .Produces<IReadOnlyList<ShopListItemDto>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{homeId:long}/shop-list", async (
            long homeId,
            CreateShopListItemRequest request,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var item = await homeService.AddShopListItemAsync(userId, homeId, request, cancellationToken);
            return Results.Created($"/api/homes/{homeId}/shop-list/{item.Id}", item);
        })
        .Produces<ShopListItemDto>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPut("/{homeId:long}/shop-list/{itemId:long}", async (
            long homeId,
            long itemId,
            UpdateShopListItemRequest request,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var item = await homeService.UpdateShopListItemAsync(userId, homeId, itemId, request, cancellationToken);
            return Results.Ok(item);
        })
        .Produces<ShopListItemDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPatch("/{homeId:long}/shop-list/{itemId:long}/purchase", async (
            long homeId,
            long itemId,
            UpdateShopListPurchaseRequest request,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            var item = await homeService.SetShopListPurchaseAsync(userId, homeId, itemId, request, cancellationToken);
            return Results.Ok(item);
        })
        .Produces<ShopListItemDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapDelete("/{homeId:long}/shop-list/{itemId:long}", async (
            long homeId,
            long itemId,
            HttpContext httpContext,
            IHomeService homeService,
            CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.GetUserId();
            await homeService.DeleteShopListItemAsync(userId, homeId, itemId, cancellationToken);
            return Results.NoContent();
        })
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);

        return api;
    }
}
