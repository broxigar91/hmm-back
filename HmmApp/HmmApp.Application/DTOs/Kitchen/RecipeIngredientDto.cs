namespace HmmApp.Application.DTOs.Kitchen;

public sealed record RecipeIngredientDto(
    long IngredientId,
    string ProductName,
    int? Grams,
    int? Units);
