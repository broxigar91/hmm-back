namespace HmmApp.Application.DTOs.Kitchen;

public sealed record CreateRecipeRequest(
    string? Name,
    string? Elaboration,
    IReadOnlyList<RecipeIngredientRequest>? Ingredients);
