using Demo.Models;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo.Migrations
{
    /// <inheritdoc />
    public partial class Migration3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<AccountDiscriminator>(
                name: "Discriminator",
                table: "accounts",
                type: "account_discriminator",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Discriminator",
                table: "accounts",
                type: "text",
                nullable: false,
                oldClrType: typeof(AccountDiscriminator),
                oldType: "account_discriminator");
        }
    }
}
