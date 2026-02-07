using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TopOptions.Data.Migrations
{
    public partial class IncreaseSingleRecommendationDecimalPrecision : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "PurcherPrice",
                table: "SingleRecommendation",
                type: "decimal(28,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ProfitRatio",
                table: "SingleRecommendation",
                type: "decimal(28,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "SingleRecommendation",
                type: "decimal(28,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "PurcherPrice",
                table: "SingleRecommendation",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(28,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ProfitRatio",
                table: "SingleRecommendation",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(28,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "SingleRecommendation",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(28,2)");
        }
    }
}
