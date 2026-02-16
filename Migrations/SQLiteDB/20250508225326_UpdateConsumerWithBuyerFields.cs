using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASPNETCore_DB.Migrations.SQLiteDB
{
    /// <inheritdoc />
    public partial class UpdateConsumerWithBuyerFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PreferredPaymentMethod",
                table: "Consumer",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShippingAddress",
                table: "Consumer",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PreferredPaymentMethod",
                table: "Consumer");

            migrationBuilder.DropColumn(
                name: "ShippingAddress",
                table: "Consumer");
        }
    }
}
