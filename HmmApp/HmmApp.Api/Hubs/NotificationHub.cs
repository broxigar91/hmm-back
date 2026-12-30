using HmmApp.Api.Auth;
using HmmApp.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace HmmApp.Api.Hubs;

[Authorize]
public sealed class NotificationHub : Hub
{
    private readonly INotificationPresenceTracker _presenceTracker;
    private readonly IHmmDbContext _dbContext;

    public NotificationHub(
        INotificationPresenceTracker presenceTracker,
        IHmmDbContext dbContext)
    {
        _presenceTracker = presenceTracker;
        _dbContext = dbContext;
    }

    public static string UserGroup(long userId) => $"user:{userId}";

    public static string HomeGroup(long homeId) => $"home:{homeId}";

    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.GetUserId();
        if (userId is null)
        {
            Context.Abort();
            return;
        }

        _presenceTracker.AddConnection(userId.Value, Context.ConnectionId, isVisible: true);
        await Groups.AddToGroupAsync(Context.ConnectionId, UserGroup(userId.Value), Context.ConnectionAborted);

        var homeIds = await _dbContext.HomeUsers
            .AsNoTracking()
            .Where(hu => hu.UserId == userId.Value)
            .Select(hu => hu.HomeId)
            .ToListAsync(Context.ConnectionAborted);

        foreach (var homeId in homeIds)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, HomeGroup(homeId), Context.ConnectionAborted);
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.GetUserId();
        if (userId is not null)
        {
            _presenceTracker.RemoveConnection(userId.Value, Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public void SetVisibility(bool isVisible)
    {
        var userId = Context.User?.GetUserId();
        if (userId is null)
        {
            return;
        }

        _presenceTracker.SetVisibility(userId.Value, Context.ConnectionId, isVisible);
    }
}
