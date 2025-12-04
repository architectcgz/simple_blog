using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyRefreshTokenForUsersOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_refresh_tokens_admins_admin_uuid",
                table: "refresh_tokens");

            migrationBuilder.DropIndex(
                name: "ix_refresh_tokens_admin_uuid",
                table: "refresh_tokens");

            migrationBuilder.DropIndex(
                name: "ix_refresh_tokens_user_type",
                table: "refresh_tokens");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_admins_uuid",
                table: "admins");

            migrationBuilder.DropColumn(
                name: "admin_uuid",
                table: "refresh_tokens");

            migrationBuilder.DropColumn(
                name: "user_type",
                table: "refresh_tokens");

            migrationBuilder.AlterColumn<string>(
                name: "user_uuid",
                table: "refresh_tokens",
                type: "character varying(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(36)",
                oldMaxLength: 36,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "user_uuid",
                table: "refresh_tokens",
                type: "character varying(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<string>(
                name: "admin_uuid",
                table: "refresh_tokens",
                type: "character varying(36)",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "user_type",
                table: "refresh_tokens",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddUniqueConstraint(
                name: "ak_admins_uuid",
                table: "admins",
                column: "uuid");

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_admin_uuid",
                table: "refresh_tokens",
                column: "admin_uuid");

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_user_type",
                table: "refresh_tokens",
                column: "user_type");

            migrationBuilder.AddForeignKey(
                name: "fk_refresh_tokens_admins_admin_uuid",
                table: "refresh_tokens",
                column: "admin_uuid",
                principalTable: "admins",
                principalColumn: "uuid",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
