using HmmApp.Domain.Enums;

namespace HmmApp.Application.DTOs.Kitchen;

public sealed record ProductDto(
    long Id,
    string? Name,
    string? Description,
    ProductType Type);
