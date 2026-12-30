using HmmApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace HmmApp.Application.Common.Interfaces;

public interface IHmmDbContext
{
    DbSet<EconomicEntry> EconomicEntries { get; }
    DbSet<Economy> Economies { get; }
    DbSet<EconomyEntryNature> EconomyEntryNatures { get; }
    DbSet<Home> Homes { get; }
    DbSet<HomeTask> HomeTasks { get; }
    DbSet<HomeUser> HomeUsers { get; }
    DbSet<Product> Products { get; }
    DbSet<PushSubscription> PushSubscriptions { get; }
    DbSet<Recipe> Recipes { get; }
    DbSet<RecipeIngredient> RecipeIngredients { get; }
    DbSet<ShopList> ShopLists { get; }
    DbSet<User> Users { get; }

    DatabaseFacade Database { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
