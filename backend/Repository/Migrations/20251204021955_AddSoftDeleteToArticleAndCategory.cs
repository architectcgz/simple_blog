using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddSoftDeleteToArticleAndCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_deleted",
                table: "categorys",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否已删除（软删除）");

            migrationBuilder.AddColumn<bool>(
                name: "is_deleted",
                table: "articles",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否已删除（软删除）");

            migrationBuilder.CreateIndex(
                name: "ix_categorys_is_deleted",
                table: "categorys",
                column: "is_deleted");

            migrationBuilder.CreateIndex(
                name: "ix_articles_is_deleted",
                table: "articles",
                column: "is_deleted");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_categorys_is_deleted",
                table: "categorys");

            migrationBuilder.DropIndex(
                name: "ix_articles_is_deleted",
                table: "articles");

            migrationBuilder.DropColumn(
                name: "is_deleted",
                table: "categorys");

            migrationBuilder.DropColumn(
                name: "is_deleted",
                table: "articles");
        }
    }
}
