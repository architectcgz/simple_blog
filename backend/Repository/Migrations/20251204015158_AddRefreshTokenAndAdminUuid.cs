using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddRefreshTokenAndAdminUuid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "uuid",
                table: "admins",
                type: "character varying(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddUniqueConstraint(
                name: "ak_admins_uuid",
                table: "admins",
                column: "uuid");

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                columns: table => new
                {
                    token = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    user_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    admin_uuid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    user_uuid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    is_revoked = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refresh_tokens", x => x.token);
                    table.ForeignKey(
                        name: "fk_refresh_tokens_admins_admin_uuid",
                        column: x => x.admin_uuid,
                        principalTable: "admins",
                        principalColumn: "uuid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_refresh_tokens_users_user_uuid",
                        column: x => x.user_uuid,
                        principalTable: "users",
                        principalColumn: "uuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_admins_uuid",
                table: "admins",
                column: "uuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_admin_uuid",
                table: "refresh_tokens",
                column: "admin_uuid");

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_expires_at",
                table: "refresh_tokens",
                column: "expires_at");

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_user_type",
                table: "refresh_tokens",
                column: "user_type");

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_user_uuid",
                table: "refresh_tokens",
                column: "user_uuid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "refresh_tokens");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_admins_uuid",
                table: "admins");

            migrationBuilder.DropIndex(
                name: "ix_admins_uuid",
                table: "admins");

            migrationBuilder.DropColumn(
                name: "uuid",
                table: "admins");
        }
    }
}
