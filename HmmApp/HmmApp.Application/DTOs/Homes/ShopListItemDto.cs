using HmmApp.Domain.Enums;

namespace HmmApp.Application.DTOs.Homes;

public sealed record ShopListItemDto(
    long Id,
    long HomeId,
    string HomeName,
    long ProductId,
    string ProductName,
    ProductType ProductType,
    int Quantity,
    bool IsPurchased,
    DateTimeOffset CreatedAt);
