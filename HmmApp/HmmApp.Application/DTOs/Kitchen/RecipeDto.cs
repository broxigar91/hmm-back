namespace HmmApp.Application.DTOs.Kitchen;

public sealed record RecipeDto(
    long Id,
    string? Name,
    string? Elaboration,
    IReadOnlyList<RecipeIngredientDto> Ingredients);
