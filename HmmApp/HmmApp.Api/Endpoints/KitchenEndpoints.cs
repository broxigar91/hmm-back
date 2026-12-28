using HmmApp.Application.DTOs.Kitchen;
using HmmApp.Application.Services.Interfaces;
using HmmApp.Domain.Enums;

namespace HmmApp.Api.Endpoints;

public static class KitchenEndpoints
{
    public static RouteGroupBuilder MapKitchenEndpoints(this RouteGroupBuilder api)
    {
        var products = api.MapGroup("/products")
            .WithTags("Products")
            .RequireAuthorization();

        products.MapGet("/", async (
            string? search,
            ProductType? type,
            IKitchenService kitchenService,
            CancellationToken cancellationToken) =>
        {
            var items = await kitchenService.GetProductsAsync(search, type, cancellationToken);
            return Results.Ok(items);
        })
        .Produces<IReadOnlyList<ProductDto>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        products.MapGet("/{productId:long}", async (
            long productId,
            IKitchenService kitchenService,
            CancellationToken cancellationToken) =>
        {
            var product = await kitchenService.GetProductByIdAsync(productId, cancellationToken);
            return Results.Ok(product);
        })
        .Produces<ProductDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status404NotFound);

        products.MapPost("/", async (
            CreateProductRequest request,
            IKitchenService kitchenService,
            CancellationToken cancellationToken) =>
        {
            var product = await kitchenService.CreateProductAsync(request, cancellationToken);
            return Results.Created($"/api/products/{product.Id}", product);
        })
        .Produces<ProductDto>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        products.MapPut("/{productId:long}", async (
            long productId,
            UpdateProductRequest request,
            IKitchenService kitchenService,
            CancellationToken cancellationToken) =>
        {
            var product = await kitchenService.UpdateProductAsync(productId, request, cancellationToken);
            return Results.Ok(product);
        })
        .Produces<ProductDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status404NotFound);

        products.MapDelete("/{productId:long}", async (
            long productId,
            IKitchenService kitchenService,
            CancellationToken cancellationToken) =>
        {
            await kitchenService.DeleteProductAsync(productId, cancellationToken);
            return Results.NoContent();
        })
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

        var recipes = api.MapGroup("/recipes")
            .WithTags("Recipes")
            .RequireAuthorization();

        recipes.MapGet("/", async (
            string? search,
            IKitchenService kitchenService,
            CancellationToken cancellationToken) =>
        {
            var items = await kitchenService.GetRecipesAsync(search, cancellationToken);
            return Results.Ok(items);
        })
        .Produces<IReadOnlyList<RecipeDto>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        recipes.MapGet("/{recipeId:long}", async (
            long recipeId,
            IKitchenService kitchenService,
            CancellationToken cancellationToken) =>
        {
            var recipe = await kitchenService.GetRecipeByIdAsync(recipeId, cancellationToken);
            return Results.Ok(recipe);
        })
        .Produces<RecipeDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status404NotFound);

        recipes.MapPost("/", async (
            CreateRecipeRequest request,
            IKitchenService kitchenService,
            CancellationToken cancellationToken) =>
        {
            var recipe = await kitchenService.CreateRecipeAsync(request, cancellationToken);
            return Results.Created($"/api/recipes/{recipe.Id}", recipe);
        })
        .Produces<RecipeDto>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status404NotFound);

        recipes.MapPut("/{recipeId:long}", async (
            long recipeId,
            UpdateRecipeRequest request,
            IKitchenService kitchenService,
            CancellationToken cancellationToken) =>
        {
            var recipe = await kitchenService.UpdateRecipeAsync(recipeId, request, cancellationToken);
            return Results.Ok(recipe);
        })
        .Produces<RecipeDto>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status404NotFound);

        recipes.MapDelete("/{recipeId:long}", async (
            long recipeId,
            IKitchenService kitchenService,
            CancellationToken cancellationToken) =>
        {
            await kitchenService.DeleteRecipeAsync(recipeId, cancellationToken);
            return Results.NoContent();
        })
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status404NotFound);

        return api;
    }
}
