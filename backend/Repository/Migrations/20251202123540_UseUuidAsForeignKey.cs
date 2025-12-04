using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class UseUuidAsForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_articles_users_user_id",
                table: "articles");

            migrationBuilder.DropIndex(
                name: "ix_articles_user_id",
                table: "articles");

            migrationBuilder.DropColumn(
                name: "author_email",
                table: "articles");

            migrationBuilder.DropColumn(
                name: "author_name",
                table: "articles");

            migrationBuilder.DropColumn(
                name: "notification_email",
                table: "articles");

            migrationBuilder.DropColumn(
                name: "user_id",
                table: "articles");

            migrationBuilder.AddColumn<string>(
                name: "user_uuid",
                table: "articles",
                type: "character varying(36)",
                maxLength: 36,
                nullable: true,
                comment: "作者用户UUID");

            migrationBuilder.AddUniqueConstraint(
                name: "ak_users_uuid",
                table: "users",
                column: "uuid");

            migrationBuilder.CreateIndex(
                name: "ix_articles_user_uuid",
                table: "articles",
                column: "user_uuid");

            migrationBuilder.AddForeignKey(
                name: "fk_articles_users_user_uuid",
                table: "articles",
                column: "user_uuid",
                principalTable: "users",
                principalColumn: "uuid",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_articles_users_user_uuid",
                table: "articles");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_users_uuid",
                table: "users");

            migrationBuilder.DropIndex(
                name: "ix_articles_user_uuid",
                table: "articles");

            migrationBuilder.DropColumn(
                name: "user_uuid",
                table: "articles");

            migrationBuilder.AddColumn<string>(
                name: "author_email",
                table: "articles",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "作者邮箱（兼容旧数据）");

            migrationBuilder.AddColumn<string>(
                name: "author_name",
                table: "articles",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "作者姓名（兼容旧数据）");

            migrationBuilder.AddColumn<string>(
                name: "notification_email",
                table: "articles",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "通知邮箱");

            migrationBuilder.AddColumn<int>(
                name: "user_id",
                table: "articles",
                type: "integer",
                nullable: true,
                comment: "作者用户ID");

            migrationBuilder.CreateIndex(
                name: "ix_articles_user_id",
                table: "articles",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "fk_articles_users_user_id",
                table: "articles",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
