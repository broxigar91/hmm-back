namespace HmmApp.Application.DTOs.Kitchen;

public sealed record RecipeIngredientRequest(
    long IngredientId,
    int? Grams,
    int? Units);
