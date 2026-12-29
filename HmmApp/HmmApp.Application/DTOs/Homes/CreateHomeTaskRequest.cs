using HmmApp.Domain.Enums;

namespace HmmApp.Application.DTOs.Homes;

public sealed record CreateHomeTaskRequest(
    long AssignedUserId,
    string? Description,
    TaskType? Type,
    PriorityLevel? PriorityLevel);
