using HmmApp.Domain.Enums;

namespace HmmApp.Application.DTOs.Homes;

public sealed record UpdateHomeTaskRequest(
    long AssignedUserId,
    string? Description,
    TaskType? Type,
    PriorityLevel? PriorityLevel);
