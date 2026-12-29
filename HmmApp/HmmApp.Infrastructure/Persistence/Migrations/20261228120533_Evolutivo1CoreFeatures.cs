using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace HmmApp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Evolutivo1CoreFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "users",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<string>(
                name: "avatar_url",
                table: "users",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "password_hash",
                table: "users",
                type: "character varying(512)",
                maxLength: 512,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "shop_list",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at",
                table: "shop_list",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<bool>(
                name: "is_purchased",
                table: "shop_list",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "quantity",
                table: "shop_list",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "recipes",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "products",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "homes",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "homes",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "Mi hogar");

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "home_tasks",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "completed_at",
                table: "home_tasks",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "created_by_user_id",
                table: "home_tasks",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_completed",
                table: "home_tasks",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "economy",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "economic_entries",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "economic_entries",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "uq_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_shop_list_home_purchased",
                table: "shop_list",
                columns: new[] { "home_id", "is_purchased" });

            migrationBuilder.AddCheckConstraint(
                name: "chk_shop_list_quantity_positive",
                table: "shop_list",
                sql: "quantity > 0");

            migrationBuilder.CreateIndex(
                name: "IX_home_tasks_created_by_user_id",
                table: "home_tasks",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_home_tasks_user_completed",
                table: "home_tasks",
                columns: new[] { "user_id", "is_completed" });

            migrationBuilder.AddCheckConstraint(
                name: "chk_economic_entries_value_positive",
                table: "economic_entries",
                sql: "value > 0");

            migrationBuilder.AddForeignKey(
                name: "home_tasks_created_by_user_id_fkey",
                table: "home_tasks",
                column: "created_by_user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            string[] identityTables =
            [
                "users",
                "homes",
                "home_tasks",
                "economy",
                "economic_entries",
                "products",
                "recipes",
                "shop_list"
            ];

            foreach (var table in identityTables)
            {
                migrationBuilder.Sql($"""
                    SELECT setval(
                        pg_get_serial_sequence('public.{table}', 'id'),
                        COALESCE((SELECT MAX(id) FROM public.{table}), 0) + 1,
                        false
                    );
                    """);
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "home_tasks_created_by_user_id_fkey",
                table: "home_tasks");

            migrationBuilder.DropIndex(
                name: "uq_users_email",
                table: "users");

            migrationBuilder.DropIndex(
                name: "ix_shop_list_home_purchased",
                table: "shop_list");

            migrationBuilder.DropCheckConstraint(
                name: "chk_shop_list_quantity_positive",
                table: "shop_list");

            migrationBuilder.DropIndex(
                name: "IX_home_tasks_created_by_user_id",
                table: "home_tasks");

            migrationBuilder.DropIndex(
                name: "ix_home_tasks_user_completed",
                table: "home_tasks");

            migrationBuilder.DropCheckConstraint(
                name: "chk_economic_entries_value_positive",
                table: "economic_entries");

            migrationBuilder.DropColumn(
                name: "avatar_url",
                table: "users");

            migrationBuilder.DropColumn(
                name: "password_hash",
                table: "users");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "shop_list");

            migrationBuilder.DropColumn(
                name: "is_purchased",
                table: "shop_list");

            migrationBuilder.DropColumn(
                name: "quantity",
                table: "shop_list");

            migrationBuilder.DropColumn(
                name: "name",
                table: "homes");

            migrationBuilder.DropColumn(
                name: "completed_at",
                table: "home_tasks");

            migrationBuilder.DropColumn(
                name: "created_by_user_id",
                table: "home_tasks");

            migrationBuilder.DropColumn(
                name: "is_completed",
                table: "home_tasks");

            migrationBuilder.DropColumn(
                name: "description",
                table: "economic_entries");

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "users",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "shop_list",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "recipes",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "products",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "homes",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "home_tasks",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "economy",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<long>(
                name: "id",
                table: "economic_entries",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
        }
    }
}
