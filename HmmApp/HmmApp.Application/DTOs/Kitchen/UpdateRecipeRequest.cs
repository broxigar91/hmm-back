namespace HmmApp.Application.DTOs.Kitchen;

public sealed record UpdateRecipeRequest(
    string? Name,
    string? Elaboration,
    IReadOnlyList<RecipeIngredientRequest>? Ingredients);
