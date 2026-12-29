using HmmApp.Domain.Enums;

namespace HmmApp.Application.DTOs.Kitchen;

public sealed record UpdateProductRequest(
    string? Name,
    string? Description,
    ProductType? Type);
