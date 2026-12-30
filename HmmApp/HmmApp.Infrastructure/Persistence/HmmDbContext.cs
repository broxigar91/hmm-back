using HmmApp.Application.Common.Interfaces;
using HmmApp.Domain.Entities;
using HmmApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace HmmApp.Domain.Data;

public partial class HmmDbContext : DbContext, IHmmDbContext
{
    public HmmDbContext(DbContextOptions<HmmDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<EconomicEntry> EconomicEntries { get; set; }

    public virtual DbSet<Economy> Economies { get; set; }

    public virtual DbSet<EconomyEntryNature> EconomyEntryNatures { get; set; }

    public virtual DbSet<Home> Homes { get; set; }

    public virtual DbSet<HomeTask> HomeTasks { get; set; }

    public virtual DbSet<HomeUser> HomeUsers { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<PushSubscription> PushSubscriptions { get; set; }

    public virtual DbSet<Recipe> Recipes { get; set; }

    public virtual DbSet<RecipeIngredient> RecipeIngredients { get; set; }

    public virtual DbSet<ShopList> ShopLists { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum("auth", "aal_level", new[] { "aal1", "aal2", "aal3" })
            .HasPostgresEnum("auth", "code_challenge_method", new[] { "s256", "plain" })
            .HasPostgresEnum("auth", "factor_status", new[] { "unverified", "verified" })
            .HasPostgresEnum("auth", "factor_type", new[] { "totp", "webauthn", "phone", "recovery_code" })
            .HasPostgresEnum("auth", "oauth_authorization_status", new[] { "pending", "approved", "denied", "expired" })
            .HasPostgresEnum("auth", "oauth_client_type", new[] { "public", "confidential" })
            .HasPostgresEnum("auth", "oauth_registration_type", new[] { "dynamic", "manual" })
            .HasPostgresEnum("auth", "oauth_response_type", new[] { "code" })
            .HasPostgresEnum("auth", "one_time_token_type", new[] { "confirmation_token", "reauthentication_token", "recovery_token", "email_change_token_new", "email_change_token_current", "phone_change_token" })
            //.HasPostgresEnum<EconomicEntryType>(
            //        schema: "public",
            //        name: "economic_entry_type")
            //.HasPostgresEnum<PriorityLevel>(
            //        schema: "public",
            //        name: "priority_level")
            //.HasPostgresEnum<ProductType>(
            //        schema: "public",
            //        name: "product_type")
            //.HasPostgresEnum<TaskType>(
            //        schema: "public",
            //        name: "task_type")
            .HasPostgresEnum("realtime", "action", new[] { "INSERT", "UPDATE", "DELETE", "TRUNCATE", "ERROR" })
            .HasPostgresEnum("realtime", "equality_op", new[] { "eq", "neq", "lt", "lte", "gt", "gte", "in", "like", "ilike", "is", "match", "imatch", "isdistinct" })
            .HasPostgresEnum("storage", "buckettype", new[] { "STANDARD", "ANALYTICS", "VECTOR" })
            .HasPostgresExtension("extensions", "pg_stat_statements")
            .HasPostgresExtension("extensions", "pgcrypto")
            .HasPostgresExtension("extensions", "uuid-ossp")
            .HasPostgresExtension("vault", "supabase_vault");

        modelBuilder.Entity<EconomicEntry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("economic_entries_pkey");

            entity.ToTable("economic_entries", table =>
                table.HasCheckConstraint("chk_economic_entries_value_positive", "value > 0"));

            entity.HasIndex(e => new { e.EconomyId, e.Date }, "idx_economic_entries_economy_date");
            entity.HasIndex(e => e.EEType).HasDatabaseName("ix_economic_entries_type");

            entity.Property(e => e.Id)
                .UseIdentityByDefaultColumn()
                .HasColumnName("id");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Description)
                .HasMaxLength(300)
                .HasColumnName("description");
            entity.Property(e => e.EconomyId).HasColumnName("economy_id");
            entity.Property(e => e.Value)
                .HasPrecision(12, 2)
                .HasColumnName("value");

            entity.Property(e => e.EEType)
                .HasColumnType("public.economic_entry_type")
                .HasColumnName("type");

            entity.HasOne(d => d.Economy).WithMany(p => p.EconomicEntries)
                .HasForeignKey(d => d.EconomyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("economic_entries_economy_id_fkey");

            entity.HasOne(e => e.EconomyEntryNature)
                .WithMany(n => n.EconomicEntries)
                .HasForeignKey(e => e.EEType)
                .HasPrincipalKey(n => n.EEType)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("economic_entries_type_fkey");
        });

        modelBuilder.Entity<Economy>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("economy_pkey");

            entity.ToTable("economy", table =>
                table.HasCheckConstraint(
                    "chk_economy_owner",
                    """
                    ("user_id" IS NOT NULL AND "home_id" IS NULL)
                    OR
                    ("user_id" IS NULL AND "home_id" IS NOT NULL)
                    """));

            entity.HasIndex(e => e.HomeId, "uq_economy_home").IsUnique();

            entity.HasIndex(e => e.UserId, "uq_economy_user").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityByDefaultColumn()
                .HasColumnName("id");
            entity.Property(e => e.HomeId).HasColumnName("home_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Home).WithOne(p => p.Economy)
                .HasForeignKey<Economy>(d => d.HomeId)
                .HasConstraintName("economy_home_id_fkey");

            entity.HasOne(d => d.User).WithOne(p => p.Economy)
                .HasForeignKey<Economy>(d => d.UserId)
                .HasConstraintName("economy_user_id_fkey");
        });

        modelBuilder.Entity<EconomyEntryNature>(entity =>
        {
            entity.ToTable("economy_entry_natures", "public");

            entity.HasKey(e => e.EEType);

            entity.Property(e => e.EEType)
                .HasColumnName("economyc_entry_type")
                .HasColumnType("public.economic_entry_type");

            entity.Property(e => e.IsEssential)
                .HasDefaultValue(true)
                .HasColumnName("is_essential");

            entity.HasData(
                new EconomyEntryNature { EEType = EconomicEntryType.Income, IsEssential = true },
                new EconomyEntryNature { EEType = EconomicEntryType.Food, IsEssential = true },
                new EconomyEntryNature { EEType = EconomicEntryType.Technology, IsEssential = false },
                new EconomyEntryNature { EEType = EconomicEntryType.Medical, IsEssential = true },
                new EconomyEntryNature { EEType = EconomicEntryType.Tax, IsEssential = true },
                new EconomyEntryNature { EEType = EconomicEntryType.Subscription, IsEssential = false },
                new EconomyEntryNature { EEType = EconomicEntryType.GoingOut, IsEssential = false },
                new EconomyEntryNature { EEType = EconomicEntryType.Fuel, IsEssential = true },
                new EconomyEntryNature { EEType = EconomicEntryType.Mortage, IsEssential = true },
                new EconomyEntryNature { EEType = EconomicEntryType.Insurance, IsEssential = true },
                new EconomyEntryNature { EEType = EconomicEntryType.LightBill, IsEssential = true },
                new EconomyEntryNature { EEType = EconomicEntryType.WaterBill, IsEssential = true },
                new EconomyEntryNature { EEType = EconomicEntryType.InternetBill, IsEssential = true });
        });

        modelBuilder.Entity<Home>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("homes_pkey");

            entity.ToTable("homes");

            entity.Property(e => e.Id)
                .UseIdentityByDefaultColumn()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasDefaultValue("Mi hogar")
                .HasColumnName("name");
        });

        modelBuilder.Entity<HomeTask>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tasks_pkey");

            entity.ToTable("home_tasks");
            entity.HasIndex(e => new { e.HomeId, e.UserId })
                .HasDatabaseName("ix_home_tasks_home_id_user_id");

            entity.HasIndex(e => e.UserId)
                .HasDatabaseName("ix_home_tasks_user_id");

            entity.HasIndex(e => new { e.UserId, e.IsCompleted })
                .HasDatabaseName("ix_home_tasks_user_completed");

            entity.Property(e => e.Id)
                .UseIdentityByDefaultColumn()
                .HasColumnName("id");
            entity.Property(e => e.CompletedAt)
                .HasColumnType("timestamp with time zone")
                .HasColumnName("completed_at");
            entity.Property(e => e.CreatedByUserId)
                .HasColumnName("created_by_user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("character varying")
                .HasColumnName("description");
            entity.Property(e => e.IsCompleted)
                .HasDefaultValue(false)
                .HasColumnName("is_completed");
            entity.Property(e => e.Type)
                .HasColumnName("type")
                .HasColumnType("public.task_type");
            entity.Property(e => e.PriorityLevel)
                .HasColumnName("priority_level")
                .HasColumnType("public.priority_level");
            entity.Property(e => e.HomeId).HasColumnName("home_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.CreatedTasks)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("home_tasks_created_by_user_id_fkey");

            entity.HasOne(d => d.Home).WithMany(p => p.HomeTasks)
                .HasForeignKey(d => d.HomeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tasks_home_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.HomeTasks)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tasks_user_id_fkey");

            entity.HasOne(d => d.HomeUser).WithMany(p => p.HomeTasks)
                .HasForeignKey(d => new { d.HomeId, d.UserId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tasks_home_id_user_id_fkey");
        });

        modelBuilder.Entity<HomeUser>(entity =>
        {
            entity.HasKey(e => new { e.HomeId, e.UserId }).HasName("home_users_pkey");

            entity.ToTable("home_users");
            entity.HasIndex(e => e.UserId)
                .HasDatabaseName("ix_home_users_user_id");

            entity.Property(e => e.HomeId).HasColumnName("home_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Home).WithMany(p => p.HomeUsers)
                .HasForeignKey(d => d.HomeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("home_users_home_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.HomeUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("home_users_user_id_fkey");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("products_pkey");

            entity.ToTable("products");

            entity.Property(e => e.Id)
                .UseIdentityByDefaultColumn()
                .HasColumnName("id");
            entity.Property(e => e.Description)
                .HasColumnType("character varying")
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasColumnType("character varying")
                .HasColumnName("name");
            entity.Property(e => e.Type)
                .HasColumnName("type")
                .HasColumnType("public.product_type");
        });

        modelBuilder.Entity<PushSubscription>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("push_subscriptions_pkey");

            entity.ToTable("push_subscriptions");

            entity.HasIndex(e => e.Endpoint, "uq_push_subscriptions_endpoint").IsUnique();

            entity.HasIndex(e => e.UserId)
                .HasDatabaseName("ix_push_subscriptions_user_id");

            entity.Property(e => e.Id)
                .UseIdentityByDefaultColumn()
                .HasColumnName("id");
            entity.Property(e => e.UserId)
                .HasColumnName("user_id");
            entity.Property(e => e.Endpoint)
                .IsRequired()
                .HasColumnType("text")
                .HasColumnName("endpoint");
            entity.Property(e => e.P256dh)
                .IsRequired()
                .HasColumnType("text")
                .HasColumnName("p256dh");
            entity.Property(e => e.Auth)
                .IsRequired()
                .HasColumnType("text")
                .HasColumnName("auth");
            entity.Property(e => e.DeviceLabel)
                .HasMaxLength(120)
                .HasColumnName("device_label");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.LastUsedAt)
                .HasColumnType("timestamp with time zone")
                .HasColumnName("last_used_at");

            entity.HasOne(d => d.User).WithMany(p => p.PushSubscriptions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("push_subscriptions_user_id_fkey");
        });

        modelBuilder.Entity<Recipe>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("recipes_pkey");

            entity.ToTable("recipes");

            entity.Property(e => e.Id)
                .UseIdentityByDefaultColumn()
                .HasColumnName("id");
            entity.Property(e => e.Elaoration)
                .HasColumnType("character varying")
                .HasColumnName("elaoration");
            entity.Property(e => e.Name)
                .HasColumnType("character varying")
                .HasColumnName("name");
        });

        modelBuilder.Entity<RecipeIngredient>(entity =>
        {
            entity.HasKey(e => new { e.RecipeId, e.IngredientId }).HasName("recipe_ingredients_pkey");

            entity.ToTable("recipe_ingredients");
            entity.HasIndex(e => e.IngredientId)
                .HasDatabaseName("ix_recipe_ingredients_ingredient_id");

            entity.Property(e => e.RecipeId).HasColumnName("recipe_id");
            entity.Property(e => e.IngredientId).HasColumnName("ingredient_id");
            entity.Property(e => e.Grams).HasColumnName("grams");
            entity.Property(e => e.Units).HasColumnName("units");

            entity.HasOne(d => d.Ingredient).WithMany(p => p.RecipeIngredients)
                .HasForeignKey(d => d.IngredientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("recipe_ingredients_ingredient_id_fkey");

            entity.HasOne(d => d.Recipe).WithMany(p => p.RecipeIngredients)
                .HasForeignKey(d => d.RecipeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("recipe_ingredients_recipe_id_fkey");
        });

        modelBuilder.Entity<ShopList>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("shop_list_pkey");

            entity.ToTable("shop_list", table =>
                table.HasCheckConstraint("chk_shop_list_quantity_positive", "quantity > 0"));
            entity.HasIndex(e => e.HomeId)
                .HasDatabaseName("ix_shop_list_home_id");

            entity.HasIndex(e => new { e.HomeId, e.IsPurchased })
                .HasDatabaseName("ix_shop_list_home_purchased");

            entity.HasIndex(e => e.ProductId)
                .HasDatabaseName("ix_shop_list_product_id");

            entity.Property(e => e.Id)
                .UseIdentityByDefaultColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp with time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.HomeId).HasColumnName("home_id");
            entity.Property(e => e.IsPurchased)
                .HasDefaultValue(false)
                .HasColumnName("is_purchased");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Quantity)
                .HasDefaultValue(1)
                .HasColumnName("quantity");

            entity.HasOne(d => d.Home).WithMany(p => p.ShopLists)
                .HasForeignKey(d => d.HomeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("shop_list_home_id_fkey");

            entity.HasOne(d => d.Product).WithMany(p => p.ShopLists)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("shop_list_product_id_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "uq_users_email").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityByDefaultColumn()
                .HasColumnName("id");
            entity.Property(e => e.AvatarUrl)
                .HasMaxLength(500)
                .HasColumnName("avatar_url");
            entity.Property(e => e.Email)
                .HasColumnType("character varying")
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasColumnType("character varying")
                .HasColumnName("first_name");
            entity.Property(e => e.LastName)
                .HasColumnType("character varying")
                .HasColumnName("last_name");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(512)
                .HasDefaultValue("")
                .HasColumnName("password_hash");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
