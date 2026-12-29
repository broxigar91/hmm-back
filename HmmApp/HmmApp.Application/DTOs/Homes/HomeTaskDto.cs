using HmmApp.Domain.Enums;

namespace HmmApp.Application.DTOs.Homes;

public sealed record HomeTaskDto(
    long Id,
    long HomeId,
    string HomeName,
    long AssignedUserId,
    string AssignedUserName,
    long? CreatedByUserId,
    string? Description,
    TaskType? Type,
    PriorityLevel? PriorityLevel,
    bool IsCompleted,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt);
