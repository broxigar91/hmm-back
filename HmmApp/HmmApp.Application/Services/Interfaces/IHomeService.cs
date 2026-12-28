using HmmApp.Application.DTOs.Homes;
using HmmApp.Domain.Enums;

namespace HmmApp.Application.Services.Interfaces;

public interface IHomeService
{
    Task<IReadOnlyList<HomeDto>> GetHomesAsync(long userId, CancellationToken cancellationToken);

    Task<HomeDto> GetHomeByIdAsync(long userId, long homeId, CancellationToken cancellationToken);

    Task<HomeDto> CreateHomeAsync(long userId, CreateHomeRequest request, CancellationToken cancellationToken);

    Task<HomeDto> UpdateHomeAsync(long userId, long homeId, UpdateHomeRequest request, CancellationToken cancellationToken);

    Task DeleteHomeAsync(long userId, long homeId, CancellationToken cancellationToken);

    Task<IReadOnlyList<HomeMemberDto>> GetMembersAsync(long userId, long homeId, CancellationToken cancellationToken);

    Task<HomeMemberDto> AddMemberAsync(long userId, long homeId, AddHomeMemberRequest request, CancellationToken cancellationToken);

    Task RemoveMemberAsync(long userId, long homeId, long targetUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<HomeTaskDto>> GetTasksAsync(
        long userId,
        long homeId,
        bool? isCompleted,
        long? assignedUserId,
        TaskType? type,
        PriorityLevel? priorityLevel,
        CancellationToken cancellationToken);

    Task<HomeTaskDto> CreateTaskAsync(long userId, long homeId, CreateHomeTaskRequest request, CancellationToken cancellationToken);

    Task<HomeTaskDto> UpdateTaskAsync(long userId, long homeId, long taskId, UpdateHomeTaskRequest request, CancellationToken cancellationToken);

    Task<HomeTaskDto> SetTaskCompletionAsync(long userId, long homeId, long taskId, UpdateTaskCompletionRequest request, CancellationToken cancellationToken);

    Task DeleteTaskAsync(long userId, long homeId, long taskId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShopListItemDto>> GetShopListAsync(long userId, long homeId, bool? isPurchased, CancellationToken cancellationToken);

    Task<ShopListItemDto> AddShopListItemAsync(long userId, long homeId, CreateShopListItemRequest request, CancellationToken cancellationToken);

    Task<ShopListItemDto> UpdateShopListItemAsync(long userId, long homeId, long itemId, UpdateShopListItemRequest request, CancellationToken cancellationToken);

    Task<ShopListItemDto> SetShopListPurchaseAsync(long userId, long homeId, long itemId, UpdateShopListPurchaseRequest request, CancellationToken cancellationToken);

    Task DeleteShopListItemAsync(long userId, long homeId, long itemId, CancellationToken cancellationToken);
}
