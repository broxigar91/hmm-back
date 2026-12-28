using HmmApp.Application.Common;
using HmmApp.Application.DTOs.Kitchen;
using HmmApp.Application.Services.Interfaces;
using HmmApp.Application.Common.Interfaces;
using HmmApp.Domain.Entities;
using HmmApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HmmApp.Application.Services;

public sealed class KitchenService : IKitchenService
{
    private readonly IHmmDbContext _dbContext;

    public KitchenService(IHmmDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<ProductDto>> GetProductsAsync(
        string? search,
        ProductType? type,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(p => p.Name != null && p.Name.ToLower().Contains(term));
        }

        if (type.HasValue)
        {
            query = query.Where(p => p.Type == type.Value);
        }

        return await query
            .OrderBy(p => p.Name)
            .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Type))
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductDto> GetProductByIdAsync(long productId, CancellationToken cancellationToken)
    {
        var product = await _dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Producto no encontrado.");

        return new ProductDto(product.Id, product.Name, product.Description, product.Type);
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var (name, description, type) = ValidateProductFields(request.Name, request.Description, request.Type);

        var product = new Product
        {
            Name = name,
            Description = description,
            Type = type
        };

        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ProductDto(product.Id, product.Name, product.Description, product.Type);
    }

    public async Task<ProductDto> UpdateProductAsync(
        long productId,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Producto no encontrado.");

        var (name, description, type) = ValidateProductFields(request.Name, request.Description, request.Type);

        product.Name = name;
        product.Description = description;
        product.Type = type;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ProductDto(product.Id, product.Name, product.Description, product.Type);
    }

    public async Task DeleteProductAsync(long productId, CancellationToken cancellationToken)
    {
        var product = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Producto no encontrado.");

        var inRecipes = await _dbContext.RecipeIngredients
            .AnyAsync(ri => ri.IngredientId == productId, cancellationToken);
        var inShopList = await _dbContext.ShopLists
            .AnyAsync(sl => sl.ProductId == productId, cancellationToken);

        if (inRecipes || inShopList)
        {
            throw AppException.Conflict(
                ErrorCodes.ProductInUse,
                "No se puede eliminar el producto porque está referenciado en recetas o listas de la compra.");
        }

        _dbContext.Products.Remove(product);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RecipeDto>> GetRecipesAsync(string? search, CancellationToken cancellationToken)
    {
        var query = _dbContext.Recipes
            .AsNoTracking()
            .Include(r => r.RecipeIngredients)
            .ThenInclude(ri => ri.Ingredient)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(r => r.Name != null && r.Name.ToLower().Contains(term));
        }

        var recipes = await query
            .OrderBy(r => r.Name)
            .ToListAsync(cancellationToken);

        return recipes.Select(MapRecipe).ToList();
    }

    public async Task<RecipeDto> GetRecipeByIdAsync(long recipeId, CancellationToken cancellationToken)
    {
        var recipe = await _dbContext.Recipes
            .AsNoTracking()
            .Include(r => r.RecipeIngredients)
            .ThenInclude(ri => ri.Ingredient)
            .FirstOrDefaultAsync(r => r.Id == recipeId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Receta no encontrada.");

        return MapRecipe(recipe);
    }

    public async Task<RecipeDto> CreateRecipeAsync(CreateRecipeRequest request, CancellationToken cancellationToken)
    {
        var (name, elaboration, ingredients) = await ValidateRecipeAsync(
            request.Name,
            request.Elaboration,
            request.Ingredients,
            cancellationToken);

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var recipe = new Recipe
        {
            Name = name,
            Elaoration = elaboration
        };

        _dbContext.Recipes.Add(recipe);
        await _dbContext.SaveChangesAsync(cancellationToken);

        foreach (var ing in ingredients)
        {
            _dbContext.RecipeIngredients.Add(new RecipeIngredient
            {
                RecipeId = recipe.Id,
                IngredientId = ing.IngredientId,
                Grams = ing.Grams,
                Units = ing.Units
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return await GetRecipeByIdAsync(recipe.Id, cancellationToken);
    }

    public async Task<RecipeDto> UpdateRecipeAsync(
        long recipeId,
        UpdateRecipeRequest request,
        CancellationToken cancellationToken)
    {
        var recipe = await _dbContext.Recipes
            .Include(r => r.RecipeIngredients)
            .FirstOrDefaultAsync(r => r.Id == recipeId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Receta no encontrada.");

        var (name, elaboration, ingredients) = await ValidateRecipeAsync(
            request.Name,
            request.Elaboration,
            request.Ingredients,
            cancellationToken);

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        recipe.Name = name;
        recipe.Elaoration = elaboration;

        if (recipe.RecipeIngredients.Count > 0)
        {
            _dbContext.RecipeIngredients.RemoveRange(recipe.RecipeIngredients);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        foreach (var ing in ingredients)
        {
            _dbContext.RecipeIngredients.Add(new RecipeIngredient
            {
                RecipeId = recipe.Id,
                IngredientId = ing.IngredientId,
                Grams = ing.Grams,
                Units = ing.Units
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return await GetRecipeByIdAsync(recipe.Id, cancellationToken);
    }

    public async Task DeleteRecipeAsync(long recipeId, CancellationToken cancellationToken)
    {
        var recipe = await _dbContext.Recipes
            .Include(r => r.RecipeIngredients)
            .FirstOrDefaultAsync(r => r.Id == recipeId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Receta no encontrada.");

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        if (recipe.RecipeIngredients.Count > 0)
        {
            _dbContext.RecipeIngredients.RemoveRange(recipe.RecipeIngredients);
        }

        _dbContext.Recipes.Remove(recipe);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private async Task<(string Name, string? Elaboration, IReadOnlyList<RecipeIngredientRequest> Ingredients)> ValidateRecipeAsync(
        string? rawName,
        string? rawElaboration,
        IReadOnlyList<RecipeIngredientRequest>? rawIngredients,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, List<string>>();
        var name = (rawName ?? string.Empty).Trim();
        var elaboration = string.IsNullOrWhiteSpace(rawElaboration) ? null : rawElaboration.Trim();

        if (string.IsNullOrEmpty(name) || name.Length > 150)
        {
            ValidationHelper.AddError(errors, "name", "El nombre de la receta debe tener entre 1 y 150 caracteres.");
        }

        if (elaboration is not null && elaboration.Length > 5000)
        {
            ValidationHelper.AddError(errors, "elaboration", "La elaboración no puede superar los 5000 caracteres.");
        }

        ValidationHelper.ThrowIfAny(errors);

        var ingredients = rawIngredients ?? Array.Empty<RecipeIngredientRequest>();
        var seenIds = new HashSet<long>();

        foreach (var ing in ingredients)
        {
            if (!seenIds.Add(ing.IngredientId))
            {
                throw AppException.BadRequest(
                    ErrorCodes.DuplicateIngredient,
                    "Duplicate Ingredient",
                    $"El ingrediente con id {ing.IngredientId} está repetido en la receta.");
            }

            var hasValidGrams = ing.Grams.HasValue && ing.Grams.Value > 0;
            var hasValidUnits = ing.Units.HasValue && ing.Units.Value > 0;
            var hasInvalidGrams = ing.Grams.HasValue && ing.Grams.Value <= 0;
            var hasInvalidUnits = ing.Units.HasValue && ing.Units.Value <= 0;

            if ((!hasValidGrams && !hasValidUnits) || hasInvalidGrams || hasInvalidUnits)
            {
                throw AppException.BadRequest(
                    ErrorCodes.InvalidIngredientAmount,
                    "Invalid Ingredient Amount",
                    "Cada ingrediente debe indicar gramos o unidades estrictamente mayores que 0.");
            }
        }

        if (seenIds.Count > 0)
        {
            var existingCount = await _dbContext.Products
                .CountAsync(p => seenIds.Contains(p.Id), cancellationToken);
            if (existingCount != seenIds.Count)
            {
                throw AppException.NotFound(
                    ErrorCodes.ProductNotFound,
                    "Uno o más ingredientes no existen en el catálogo de productos.");
            }
        }

        return (name, elaboration, ingredients);
    }

    private static (string Name, string? Description, ProductType Type) ValidateProductFields(
        string? rawName,
        string? rawDescription,
        ProductType? type)
    {
        var errors = new Dictionary<string, List<string>>();
        var name = (rawName ?? string.Empty).Trim();
        var description = string.IsNullOrWhiteSpace(rawDescription) ? null : rawDescription.Trim();

        if (string.IsNullOrEmpty(name) || name.Length > 150)
        {
            ValidationHelper.AddError(errors, "name", "El nombre del producto debe tener entre 1 y 150 caracteres.");
        }

        if (description is not null && description.Length > 500)
        {
            ValidationHelper.AddError(errors, "description", "La descripción no puede superar los 500 caracteres.");
        }

        if (!type.HasValue || !Enum.IsDefined(type.Value))
        {
            ValidationHelper.AddError(errors, "type", "El tipo de producto no es válido.");
        }

        ValidationHelper.ThrowIfAny(errors);
        return (name, description, type!.Value);
    }

    private static RecipeDto MapRecipe(Recipe recipe) =>
        new(
            recipe.Id,
            recipe.Name,
            recipe.Elaoration,
            recipe.RecipeIngredients
                .OrderBy(ri => ri.Ingredient.Name)
                .Select(ri => new RecipeIngredientDto(
                    ri.IngredientId,
                    ri.Ingredient.Name ?? string.Empty,
                    ri.Grams,
                    ri.Units))
                .ToList());
}
