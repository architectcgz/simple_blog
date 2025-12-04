using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class ChangeArticleViewToCompositeKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "pk_article_views",
                table: "article_views");

            migrationBuilder.DropIndex(
                name: "ix_article_views_article_uuid_ip_address_viewed_at",
                table: "article_views");

            migrationBuilder.DropColumn(
                name: "id",
                table: "article_views");

            migrationBuilder.AlterColumn<string>(
                name: "user_uuid",
                table: "article_views",
                type: "character varying(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                comment: "用户UUID（已登录用户）",
                oldClrType: typeof(string),
                oldType: "character varying(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldComment: "用户UUID（已登录用户）");

            migrationBuilder.AddPrimaryKey(
                name: "pk_article_views",
                table: "article_views",
                columns: new[] { "article_uuid", "ip_address", "user_uuid" });

            migrationBuilder.CreateIndex(
                name: "ix_article_views_viewed_at",
                table: "article_views",
                column: "viewed_at");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "pk_article_views",
                table: "article_views");

            migrationBuilder.DropIndex(
                name: "ix_article_views_viewed_at",
                table: "article_views");

            migrationBuilder.AlterColumn<string>(
                name: "user_uuid",
                table: "article_views",
                type: "character varying(36)",
                maxLength: 36,
                nullable: true,
                comment: "用户UUID（已登录用户）",
                oldClrType: typeof(string),
                oldType: "character varying(36)",
                oldMaxLength: 36,
                oldDefaultValue: "",
                oldComment: "用户UUID（已登录用户）");

            migrationBuilder.AddColumn<int>(
                name: "id",
                table: "article_views",
                type: "integer",
                nullable: false,
                defaultValue: 0)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddPrimaryKey(
                name: "pk_article_views",
                table: "article_views",
                column: "id");

            migrationBuilder.CreateIndex(
                name: "ix_article_views_article_uuid_ip_address_viewed_at",
                table: "article_views",
                columns: new[] { "article_uuid", "ip_address", "viewed_at" });
        }
    }
}
