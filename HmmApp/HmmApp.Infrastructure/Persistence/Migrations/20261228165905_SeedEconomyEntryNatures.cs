using HmmApp.Domain.Enums;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HmmApp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedEconomyEntryNatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                INSERT INTO public.economy_entry_natures (economyc_entry_type, is_essential)
                SELECT val,
                       CASE
                           WHEN lower(replace(replace(val::text, '_', ''), ' ', '')) IN ('technology', 'subscription', 'goingout') THEN false
                           ELSE true
                       END
                FROM unnest(enum_range(NULL::public.economic_entry_type)) AS val
                ON CONFLICT (economyc_entry_type) DO NOTHING;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "public",
                table: "economy_entry_natures",
                keyColumn: "economyc_entry_type",
                keyValue: EconomicEntryType.Income);

            migrationBuilder.DeleteData(
                schema: "public",
                table: "economy_entry_natures",
                keyColumn: "economyc_entry_type",
                keyValue: EconomicEntryType.Food);

            migrationBuilder.DeleteData(
                schema: "public",
                table: "economy_entry_natures",
                keyColumn: "economyc_entry_type",
                keyValue: EconomicEntryType.Technology);

            migrationBuilder.DeleteData(
                schema: "public",
                table: "economy_entry_natures",
                keyColumn: "economyc_entry_type",
                keyValue: EconomicEntryType.Medical);

            migrationBuilder.DeleteData(
                schema: "public",
                table: "economy_entry_natures",
                keyColumn: "economyc_entry_type",
                keyValue: EconomicEntryType.Tax);

            migrationBuilder.DeleteData(
                schema: "public",
                table: "economy_entry_natures",
                keyColumn: "economyc_entry_type",
                keyValue: EconomicEntryType.Subscription);

            migrationBuilder.DeleteData(
                schema: "public",
                table: "economy_entry_natures",
                keyColumn: "economyc_entry_type",
                keyValue: EconomicEntryType.GoingOut);

            migrationBuilder.DeleteData(
                schema: "public",
                table: "economy_entry_natures",
                keyColumn: "economyc_entry_type",
                keyValue: EconomicEntryType.Fuel);

            migrationBuilder.DeleteData(
                schema: "public",
                table: "economy_entry_natures",
                keyColumn: "economyc_entry_type",
                keyValue: EconomicEntryType.Mortage);

            migrationBuilder.DeleteData(
                schema: "public",
                table: "economy_entry_natures",
                keyColumn: "economyc_entry_type",
                keyValue: EconomicEntryType.Insurance);

            migrationBuilder.DeleteData(
                schema: "public",
                table: "economy_entry_natures",
                keyColumn: "economyc_entry_type",
                keyValue: EconomicEntryType.LightBill);

            migrationBuilder.DeleteData(
                schema: "public",
                table: "economy_entry_natures",
                keyColumn: "economyc_entry_type",
                keyValue: EconomicEntryType.WaterBill);

            migrationBuilder.DeleteData(
                schema: "public",
                table: "economy_entry_natures",
                keyColumn: "economyc_entry_type",
                keyValue: EconomicEntryType.InternetBill);
        }
    }
}
