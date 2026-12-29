namespace HmmApp.Application.DTOs.Homes;

public sealed record CreateShopListItemRequest(
    long ProductId,
    int? Quantity);
