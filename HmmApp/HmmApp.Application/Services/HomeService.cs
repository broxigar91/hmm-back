using HmmApp.Application.Common;
using HmmApp.Application.Common.Interfaces;
using HmmApp.Application.Common.Models;
using HmmApp.Application.DTOs.Homes;
using HmmApp.Application.Services.Interfaces;
using HmmApp.Domain.Entities;
using HmmApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HmmApp.Application.Services;

public sealed class HomeService : IHomeService
{
    private const int MaxNotificationBodyLength = 120;

    private readonly IHmmDbContext _dbContext;
    private readonly IRealtimeNotificationService _notificationService;

    public HomeService(
        IHmmDbContext dbContext,
        IRealtimeNotificationService notificationService)
    {
        _dbContext = dbContext;
        _notificationService = notificationService;
    }

    public async Task<IReadOnlyList<HomeDto>> GetHomesAsync(long userId, CancellationToken cancellationToken)
    {
        return await _dbContext.HomeUsers
            .AsNoTracking()
            .Where(hu => hu.UserId == userId)
            .OrderBy(hu => hu.Home.Name)
            .Select(hu => new HomeDto(
                hu.Home.Id,
                hu.Home.Name,
                hu.Home.HomeUsers.Count,
                hu.Home.Economy != null ? hu.Home.Economy.Id : null))
            .ToListAsync(cancellationToken);
    }

    public async Task<HomeDto> GetHomeByIdAsync(long userId, long homeId, CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        return await _dbContext.Homes
            .AsNoTracking()
            .Where(h => h.Id == homeId)
            .Select(h => new HomeDto(
                h.Id,
                h.Name,
                h.HomeUsers.Count,
                h.Economy != null ? h.Economy.Id : null))
            .FirstAsync(cancellationToken);
    }

    public async Task<HomeDto> CreateHomeAsync(long userId, CreateHomeRequest request, CancellationToken cancellationToken)
    {
        var name = ValidateHomeName(request.Name);

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var home = new Home { Name = name };
        _dbContext.Homes.Add(home);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var member = new HomeUser
        {
            HomeId = home.Id,
            UserId = userId
        };
        _dbContext.HomeUsers.Add(member);

        var economy = new Economy
        {
            HomeId = home.Id,
            UserId = null
        };
        _dbContext.Economies.Add(economy);

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new HomeDto(home.Id, home.Name, 1, economy.Id);
    }

    public async Task<HomeDto> UpdateHomeAsync(long userId, long homeId, UpdateHomeRequest request, CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);
        var name = ValidateHomeName(request.Name);

        var home = await _dbContext.Homes
            .Include(h => h.HomeUsers)
            .Include(h => h.Economy)
            .FirstAsync(h => h.Id == homeId, cancellationToken);

        home.Name = name;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new HomeDto(home.Id, home.Name, home.HomeUsers.Count, home.Economy?.Id);
    }

    public async Task DeleteHomeAsync(long userId, long homeId, CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var tasks = await _dbContext.HomeTasks
            .Where(t => t.HomeId == homeId)
            .ToListAsync(cancellationToken);
        if (tasks.Count > 0)
        {
            _dbContext.HomeTasks.RemoveRange(tasks);
        }

        var shopItems = await _dbContext.ShopLists
            .Where(sl => sl.HomeId == homeId)
            .ToListAsync(cancellationToken);
        if (shopItems.Count > 0)
        {
            _dbContext.ShopLists.RemoveRange(shopItems);
        }

        var economy = await _dbContext.Economies
            .FirstOrDefaultAsync(e => e.HomeId == homeId, cancellationToken);
        if (economy is not null)
        {
            var entries = await _dbContext.EconomicEntries
                .Where(en => en.EconomyId == economy.Id)
                .ToListAsync(cancellationToken);
            if (entries.Count > 0)
            {
                _dbContext.EconomicEntries.RemoveRange(entries);
            }

            _dbContext.Economies.Remove(economy);
        }

        var members = await _dbContext.HomeUsers
            .Where(hu => hu.HomeId == homeId)
            .ToListAsync(cancellationToken);
        if (members.Count > 0)
        {
            _dbContext.HomeUsers.RemoveRange(members);
        }

        var home = await _dbContext.Homes
            .FirstAsync(h => h.Id == homeId, cancellationToken);
        _dbContext.Homes.Remove(home);

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<HomeMemberDto>> GetMembersAsync(long userId, long homeId, CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        return await _dbContext.HomeUsers
            .AsNoTracking()
            .Where(hu => hu.HomeId == homeId)
            .OrderBy(hu => hu.User.FirstName)
            .ThenBy(hu => hu.User.LastName)
            .Select(hu => new HomeMemberDto(
                hu.User.Id,
                hu.User.FirstName,
                hu.User.LastName,
                hu.User.Email,
                hu.User.AvatarUrl))
            .ToListAsync(cancellationToken);
    }

    public async Task<HomeMemberDto> AddMemberAsync(long userId, long homeId, AddHomeMemberRequest request, CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        var email = ValidationHelper.NormalizeEmail(request.Email);
        if (!ValidationHelper.IsValidEmail(email))
        {
            var errors = new Dictionary<string, List<string>>();
            ValidationHelper.AddError(errors, "email", "El formato del email no es válido.");
            ValidationHelper.ThrowIfAny(errors);
        }

        var targetUser = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.UserNotFound, "No se encontró ningún usuario con ese email.");

        var alreadyMember = await _dbContext.HomeUsers
            .AnyAsync(hu => hu.HomeId == homeId && hu.UserId == targetUser.Id, cancellationToken);

        if (alreadyMember)
        {
            throw AppException.Conflict(ErrorCodes.UserAlreadyMember, "El usuario ya pertenece a este hogar.");
        }

        _dbContext.HomeUsers.Add(new HomeUser
        {
            HomeId = homeId,
            UserId = targetUser.Id
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new HomeMemberDto(
            targetUser.Id,
            targetUser.FirstName,
            targetUser.LastName,
            targetUser.Email,
            targetUser.AvatarUrl);
    }

    public async Task RemoveMemberAsync(long userId, long homeId, long targetUserId, CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        var membership = await _dbContext.HomeUsers
            .FirstOrDefaultAsync(hu => hu.HomeId == homeId && hu.UserId == targetUserId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "El miembro especificado no pertenece a este hogar.");

        var memberCount = await _dbContext.HomeUsers
            .CountAsync(hu => hu.HomeId == homeId, cancellationToken);
        if (memberCount <= 1)
        {
            throw AppException.Conflict(ErrorCodes.CannotRemoveLastMember, "No se puede quitar al último miembro del hogar.");
        }

        var hasAssignedTasks = await _dbContext.HomeTasks
            .AnyAsync(t => t.HomeId == homeId && t.UserId == targetUserId, cancellationToken);
        if (hasAssignedTasks)
        {
            throw AppException.Conflict(
                ErrorCodes.MemberHasAssignedTasks,
                "No se puede quitar al miembro porque tiene tareas asignadas en este hogar.");
        }

        _dbContext.HomeUsers.Remove(membership);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<HomeTaskDto>> GetTasksAsync(
        long userId,
        long homeId,
        bool? isCompleted,
        long? assignedUserId,
        TaskType? type,
        PriorityLevel? priorityLevel,
        CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        var query = _dbContext.HomeTasks
            .AsNoTracking()
            .Where(t => t.HomeId == homeId);

        if (isCompleted.HasValue)
        {
            query = query.Where(t => t.IsCompleted == isCompleted.Value);
        }

        if (assignedUserId.HasValue)
        {
            query = query.Where(t => t.UserId == assignedUserId.Value);
        }

        if (type.HasValue)
        {
            query = query.Where(t => t.Type == type.Value);
        }

        if (priorityLevel.HasValue)
        {
            query = query.Where(t => t.PriorityLevel == priorityLevel.Value);
        }

        var tasks = await query
            .Include(t => t.Home)
            .Include(t => t.User)
            .ToListAsync(cancellationToken);

        return tasks
            .OrderBy(t => t.IsCompleted)
            .ThenByDescending(t => GetPriorityRank(t.PriorityLevel))
            .ThenBy(t => t.CreatedAt)
            .Select(MapTask)
            .ToList();
    }

    public async Task<HomeTaskDto> CreateTaskAsync(
        long userId,
        long homeId,
        CreateHomeTaskRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        var description = ValidateTaskFields(request.Description, request.Type, request.PriorityLevel);
        await EnsureAssigneeIsMemberAsync(homeId, request.AssignedUserId, cancellationToken);

        var task = new HomeTask
        {
            HomeId = homeId,
            UserId = request.AssignedUserId,
            CreatedByUserId = userId,
            Description = description,
            Type = request.Type,
            PriorityLevel = request.PriorityLevel,
            IsCompleted = false,
            CompletedAt = null,
            CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified)
        };

        _dbContext.HomeTasks.Add(task);
        await _dbContext.SaveChangesAsync(cancellationToken);

        if (request.AssignedUserId != userId)
        {
            await _notificationService.NotifyUserAsync(
                request.AssignedUserId,
                new NotificationPayload(
                    Title: "Nueva tarea asignada",
                    Body: TruncateNotificationBody(description),
                    Route: "/home",
                    Type: "task_assigned",
                    CreatedAt: DateTimeOffset.UtcNow),
                forcePush: false,
                ct: cancellationToken);
        }

        await _notificationService.NotifyHomeChangedAsync(homeId, "tasks", excludeUserId: userId, ct: cancellationToken);

        return await LoadTaskDtoAsync(task.Id, cancellationToken);
    }

    public async Task<HomeTaskDto> UpdateTaskAsync(
        long userId,
        long homeId,
        long taskId,
        UpdateHomeTaskRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        var task = await _dbContext.HomeTasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.HomeId == homeId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Tarea no encontrada.");

        var description = ValidateTaskFields(request.Description, request.Type, request.PriorityLevel);
        await EnsureAssigneeIsMemberAsync(homeId, request.AssignedUserId, cancellationToken);

        task.UserId = request.AssignedUserId;
        task.Description = description;
        task.Type = request.Type;
        task.PriorityLevel = request.PriorityLevel;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return await LoadTaskDtoAsync(task.Id, cancellationToken);
    }

    public async Task<HomeTaskDto> SetTaskCompletionAsync(
        long userId,
        long homeId,
        long taskId,
        UpdateTaskCompletionRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        var task = await _dbContext.HomeTasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.HomeId == homeId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Tarea no encontrada.");

        var becameCompleted = false;
        var changed = false;

        if (request.IsCompleted && !task.IsCompleted)
        {
            task.IsCompleted = true;
            task.CompletedAt = DateTimeOffset.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
            becameCompleted = true;
            changed = true;
        }
        else if (!request.IsCompleted && task.IsCompleted)
        {
            task.IsCompleted = false;
            task.CompletedAt = null;
            await _dbContext.SaveChangesAsync(cancellationToken);
            changed = true;
        }

        if (becameCompleted && task.CreatedByUserId.HasValue && task.CreatedByUserId.Value != userId)
        {
            await _notificationService.NotifyUserAsync(
                task.CreatedByUserId.Value,
                new NotificationPayload(
                    Title: "Tarea completada",
                    Body: TruncateNotificationBody(task.Description),
                    Route: "/home",
                    Type: "task_completed",
                    CreatedAt: DateTimeOffset.UtcNow),
                forcePush: false,
                ct: cancellationToken);
        }

        if (changed)
        {
            await _notificationService.NotifyHomeChangedAsync(homeId, "tasks", excludeUserId: userId, ct: cancellationToken);
        }

        return await LoadTaskDtoAsync(task.Id, cancellationToken);
    }

    public async Task DeleteTaskAsync(long userId, long homeId, long taskId, CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        var task = await _dbContext.HomeTasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.HomeId == homeId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Tarea no encontrada.");

        _dbContext.HomeTasks.Remove(task);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ShopListItemDto>> GetShopListAsync(
        long userId,
        long homeId,
        bool? isPurchased,
        CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        var query = _dbContext.ShopLists
            .AsNoTracking()
            .Where(sl => sl.HomeId == homeId);

        if (isPurchased.HasValue)
        {
            query = query.Where(sl => sl.IsPurchased == isPurchased.Value);
        }

        return await query
            .Include(sl => sl.Home)
            .Include(sl => sl.Product)
            .OrderBy(sl => sl.IsPurchased)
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
    }

    public async Task<ShopListItemDto> AddShopListItemAsync(
        long userId,
        long homeId,
        CreateShopListItemRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        var quantity = request.Quantity ?? 1;
        if (quantity < 1 || quantity > 999)
        {
            var errors = new Dictionary<string, List<string>>();
            ValidationHelper.AddError(errors, "quantity", "La cantidad debe estar entre 1 y 999.");
            ValidationHelper.ThrowIfAny(errors);
        }

        var productExists = await _dbContext.Products
            .AnyAsync(p => p.Id == request.ProductId, cancellationToken);
        if (!productExists)
        {
            throw AppException.NotFound(ErrorCodes.ProductNotFound, "Producto no encontrado.");
        }

        var item = new ShopList
        {
            HomeId = homeId,
            ProductId = request.ProductId,
            Quantity = quantity,
            IsPurchased = false,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _dbContext.ShopLists.Add(item);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _notificationService.NotifyHomeChangedAsync(homeId, "shop-list", excludeUserId: userId, ct: cancellationToken);

        return await LoadShopListItemDtoAsync(item.Id, cancellationToken);
    }

    public async Task<ShopListItemDto> UpdateShopListItemAsync(
        long userId,
        long homeId,
        long itemId,
        UpdateShopListItemRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        if (request.Quantity < 1 || request.Quantity > 999)
        {
            var errors = new Dictionary<string, List<string>>();
            ValidationHelper.AddError(errors, "quantity", "La cantidad debe estar entre 1 y 999.");
            ValidationHelper.ThrowIfAny(errors);
        }

        var item = await _dbContext.ShopLists
            .FirstOrDefaultAsync(sl => sl.Id == itemId && sl.HomeId == homeId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Ítem de la lista de la compra no encontrado.");

        item.Quantity = request.Quantity;
        item.IsPurchased = request.IsPurchased;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await LoadShopListItemDtoAsync(item.Id, cancellationToken);
    }

    public async Task<ShopListItemDto> SetShopListPurchaseAsync(
        long userId,
        long homeId,
        long itemId,
        UpdateShopListPurchaseRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        var item = await _dbContext.ShopLists
            .FirstOrDefaultAsync(sl => sl.Id == itemId && sl.HomeId == homeId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Ítem de la lista de la compra no encontrado.");

        if (item.IsPurchased != request.IsPurchased)
        {
            item.IsPurchased = request.IsPurchased;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return await LoadShopListItemDtoAsync(item.Id, cancellationToken);
    }

    public async Task DeleteShopListItemAsync(long userId, long homeId, long itemId, CancellationToken cancellationToken)
    {
        await EnsureHomeMemberAsync(userId, homeId, cancellationToken);

        var item = await _dbContext.ShopLists
            .FirstOrDefaultAsync(sl => sl.Id == itemId && sl.HomeId == homeId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Ítem de la lista de la compra no encontrado.");

        _dbContext.ShopLists.Remove(item);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureHomeMemberAsync(long userId, long homeId, CancellationToken cancellationToken)
    {
        var homeExists = await _dbContext.Homes
            .AnyAsync(h => h.Id == homeId, cancellationToken);
        if (!homeExists)
        {
            throw AppException.NotFound(ErrorCodes.NotFound, "Hogar no encontrado.");
        }

        var isMember = await _dbContext.HomeUsers
            .AnyAsync(hu => hu.HomeId == homeId && hu.UserId == userId, cancellationToken);
        if (!isMember)
        {
            throw AppException.Forbidden(ErrorCodes.NotHomeMember, "No perteneces a este hogar.");
        }
    }

    private async Task EnsureAssigneeIsMemberAsync(long homeId, long assignedUserId, CancellationToken cancellationToken)
    {
        var isMember = await _dbContext.HomeUsers
            .AnyAsync(hu => hu.HomeId == homeId && hu.UserId == assignedUserId, cancellationToken);
        if (!isMember)
        {
            throw AppException.BadRequest(
                ErrorCodes.AssigneeNotHomeMember,
                "Assignee Not Home Member",
                "El usuario asignado no pertenece a este hogar.");
        }
    }

    private async Task<HomeTaskDto> LoadTaskDtoAsync(long taskId, CancellationToken cancellationToken)
    {
        var task = await _dbContext.HomeTasks
            .AsNoTracking()
            .Include(t => t.Home)
            .Include(t => t.User)
            .FirstAsync(t => t.Id == taskId, cancellationToken);

        return MapTask(task);
    }

    private async Task<ShopListItemDto> LoadShopListItemDtoAsync(long itemId, CancellationToken cancellationToken)
    {
        return await _dbContext.ShopLists
            .AsNoTracking()
            .Where(sl => sl.Id == itemId)
            .Include(sl => sl.Home)
            .Include(sl => sl.Product)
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
            .FirstAsync(cancellationToken);
    }

    private static string ValidateHomeName(string? rawName)
    {
        var name = (rawName ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(name) || name.Length > 100)
        {
            var errors = new Dictionary<string, List<string>>();
            ValidationHelper.AddError(errors, "name", "El nombre del hogar debe tener entre 1 y 100 caracteres.");
            ValidationHelper.ThrowIfAny(errors);
        }

        return name;
    }

    private static string ValidateTaskFields(string? rawDescription, TaskType? type, PriorityLevel? priorityLevel)
    {
        var errors = new Dictionary<string, List<string>>();
        var description = (rawDescription ?? string.Empty).Trim();

        if (string.IsNullOrEmpty(description) || description.Length > 500)
        {
            ValidationHelper.AddError(errors, "description", "La descripción debe tener entre 1 y 500 caracteres.");
        }

        if (!type.HasValue || !Enum.IsDefined(type.Value))
        {
            ValidationHelper.AddError(errors, "type", "El tipo de tarea no es válido.");
        }

        if (!priorityLevel.HasValue || !Enum.IsDefined(priorityLevel.Value))
        {
            ValidationHelper.AddError(errors, "priorityLevel", "El nivel de prioridad no es válido.");
        }

        ValidationHelper.ThrowIfAny(errors);
        return description;
    }

    private static HomeTaskDto MapTask(HomeTask t) =>
        new(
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
            t.CompletedAt);

    private static string TruncateNotificationBody(string? rawText)
    {
        var text = (rawText ?? string.Empty).Trim();
        if (text.Length <= MaxNotificationBodyLength)
        {
            return text;
        }

        return string.Concat(text.AsSpan(0, MaxNotificationBodyLength - 3), "...");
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
