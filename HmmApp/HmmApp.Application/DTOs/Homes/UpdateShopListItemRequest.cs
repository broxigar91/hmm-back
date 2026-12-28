namespace HmmApp.Application.DTOs.Homes;

public sealed record UpdateShopListItemRequest(
    int Quantity,
    bool IsPurchased);
