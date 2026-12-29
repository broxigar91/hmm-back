using HmmApp.Domain.Enums;

namespace HmmApp.Application.DTOs.Kitchen;

public sealed record CreateProductRequest(
    string? Name,
    string? Description,
    ProductType? Type);
