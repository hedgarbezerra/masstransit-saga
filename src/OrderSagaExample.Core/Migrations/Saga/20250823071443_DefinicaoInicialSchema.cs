#nullable disable

using Microsoft.EntityFrameworkCore.Migrations;

namespace OrderSagaExample.Core.Migrations.Saga;

/// <inheritdoc />
public partial class DefinicaoInicialSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            "saga");

        migrationBuilder.CreateTable(
            "OfferStates",
            schema: "saga",
            columns: table => new
            {
                CorrelationId = table.Column<Guid>("uniqueidentifier", nullable: false),
                CurrentState = table.Column<string>("nvarchar(max)", nullable: false),
                OfferId = table.Column<string>("nvarchar(max)", nullable: false),
                DiscountPercentage = table.Column<decimal>("decimal(18,2)", nullable: false),
                ValidUntil = table.Column<DateTime>("datetime2", nullable: false),
                ApplicableProductIds = table.Column<string>("nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>("bit", nullable: false),
                CreatedAt = table.Column<DateTime>("datetime2", nullable: true),
                UpdatedAt = table.Column<DateTime>("datetime2", nullable: true)
            },
            constraints: table => { table.PrimaryKey("PK_OfferStates", x => x.CorrelationId); });

        migrationBuilder.CreateTable(
            "OrderStates",
            schema: "saga",
            columns: table => new
            {
                CorrelationId = table.Column<Guid>("uniqueidentifier", nullable: false),
                CurrentState = table.Column<string>("nvarchar(max)", nullable: false),
                OrderId = table.Column<int>("int", nullable: false),
                CustomerId = table.Column<int>("int", nullable: false),
                Amount = table.Column<decimal>("decimal(18,2)", nullable: false),
                ProductIds = table.Column<string>("nvarchar(max)", nullable: false),
                PaymentTransactionId = table.Column<string>("nvarchar(max)", nullable: true),
                CreatedAt = table.Column<DateTime>("datetime2", nullable: false),
                CompletedAt = table.Column<DateTime>("datetime2", nullable: true),
                FailureReason = table.Column<string>("nvarchar(max)", nullable: true)
            },
            constraints: table => { table.PrimaryKey("PK_OrderStates", x => x.CorrelationId); });

        migrationBuilder.CreateTable(
            "UserRegistrationStates",
            schema: "saga",
            columns: table => new
            {
                CorrelationId = table.Column<Guid>("uniqueidentifier", nullable: false),
                CurrentState = table.Column<string>("nvarchar(max)", nullable: false),
                Email = table.Column<string>("nvarchar(max)", nullable: false),
                UserName = table.Column<string>("nvarchar(max)", nullable: false),
                UserId = table.Column<string>("nvarchar(max)", nullable: false),
                WelcomeOfferId = table.Column<Guid>("uniqueidentifier", nullable: true),
                CreatedAt = table.Column<DateTime>("datetime2", nullable: false),
                CompletedAt = table.Column<DateTime>("datetime2", nullable: true),
                FailureReason = table.Column<string>("nvarchar(max)", nullable: true)
            },
            constraints: table => { table.PrimaryKey("PK_UserRegistrationStates", x => x.CorrelationId); });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            "OfferStates",
            "saga");

        migrationBuilder.DropTable(
            "OrderStates",
            "saga");

        migrationBuilder.DropTable(
            "UserRegistrationStates",
            "saga");
    }
}