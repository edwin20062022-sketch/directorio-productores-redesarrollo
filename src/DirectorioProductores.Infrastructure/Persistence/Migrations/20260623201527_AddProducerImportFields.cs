using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DirectorioProductores.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProducerImportFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Brand",
                table: "Producers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "Producers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "EmailPublic",
                table: "Producers",
                type: "nvarchar(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LongDescription",
                table: "Producers",
                type: "nvarchar(max)",
                maxLength: 8000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Municipality",
                table: "Producers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhonePublic",
                table: "Producers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Products",
                table: "Producers",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShortDescription",
                table: "Producers",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WebsiteUrl",
                table: "Producers",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Whatsapp",
                table: "Producers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Producers_CategoryId_DisplayOrder",
                table: "Producers",
                columns: new[] { "CategoryId", "DisplayOrder" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Producers_CategoryId_DisplayOrder",
                table: "Producers");

            migrationBuilder.DropColumn(
                name: "Brand",
                table: "Producers");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "Producers");

            migrationBuilder.DropColumn(
                name: "EmailPublic",
                table: "Producers");

            migrationBuilder.DropColumn(
                name: "LongDescription",
                table: "Producers");

            migrationBuilder.DropColumn(
                name: "Municipality",
                table: "Producers");

            migrationBuilder.DropColumn(
                name: "PhonePublic",
                table: "Producers");

            migrationBuilder.DropColumn(
                name: "Products",
                table: "Producers");

            migrationBuilder.DropColumn(
                name: "ShortDescription",
                table: "Producers");

            migrationBuilder.DropColumn(
                name: "WebsiteUrl",
                table: "Producers");

            migrationBuilder.DropColumn(
                name: "Whatsapp",
                table: "Producers");
        }
    }
}
