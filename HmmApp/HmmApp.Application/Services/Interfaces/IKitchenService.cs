using HmmApp.Application.DTOs.Kitchen;
using HmmApp.Domain.Enums;

namespace HmmApp.Application.Services.Interfaces;

public interface IKitchenService
{
    Task<IReadOnlyList<ProductDto>> GetProductsAsync(string? search, ProductType? type, CancellationToken cancellationToken);

    Task<ProductDto> GetProductByIdAsync(long productId, CancellationToken cancellationToken);

    Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken);

    Task<ProductDto> UpdateProductAsync(long productId, UpdateProductRequest request, CancellationToken cancellationToken);

    Task DeleteProductAsync(long productId, CancellationToken cancellationToken);

    Task<IReadOnlyList<RecipeDto>> GetRecipesAsync(string? search, CancellationToken cancellationToken);

    Task<RecipeDto> GetRecipeByIdAsync(long recipeId, CancellationToken cancellationToken);

    Task<RecipeDto> CreateRecipeAsync(CreateRecipeRequest request, CancellationToken cancellationToken);

    Task<RecipeDto> UpdateRecipeAsync(long recipeId, UpdateRecipeRequest request, CancellationToken cancellationToken);

    Task DeleteRecipeAsync(long recipeId, CancellationToken cancellationToken);
}
