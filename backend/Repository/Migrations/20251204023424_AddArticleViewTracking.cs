using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddArticleViewTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "article_views",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    article_uuid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false, comment: "文章UUID"),
                    user_uuid = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true, comment: "用户UUID（已登录用户）"),
                    ip_address = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false, comment: "访问者IP地址"),
                    viewed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "访问时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_article_views", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_article_views_article_uuid_ip_address_viewed_at",
                table: "article_views",
                columns: new[] { "article_uuid", "ip_address", "viewed_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "article_views");
        }
    }
}
