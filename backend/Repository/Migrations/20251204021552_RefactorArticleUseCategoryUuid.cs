using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class RefactorArticleUseCategoryUuid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_articles_categories_category_id",
                table: "articles");

            migrationBuilder.DropIndex(
                name: "ix_articles_category_id",
                table: "articles");

            migrationBuilder.DropColumn(
                name: "category_id",
                table: "articles");

            migrationBuilder.DropColumn(
                name: "proposed_category_name",
                table: "articles");

            migrationBuilder.AddColumn<string>(
                name: "category_uuid",
                table: "articles",
                type: "character varying(36)",
                maxLength: 36,
                nullable: true,
                comment: "分类UUID");

            migrationBuilder.AddUniqueConstraint(
                name: "ak_categories_uuid",
                table: "categorys",
                column: "uuid");

            migrationBuilder.CreateIndex(
                name: "ix_articles_category_uuid",
                table: "articles",
                column: "category_uuid");

            migrationBuilder.AddForeignKey(
                name: "fk_articles_categories_category_uuid",
                table: "articles",
                column: "category_uuid",
                principalTable: "categorys",
                principalColumn: "uuid",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_articles_categories_category_uuid",
                table: "articles");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_categories_uuid",
                table: "categorys");

            migrationBuilder.DropIndex(
                name: "ix_articles_category_uuid",
                table: "articles");

            migrationBuilder.DropColumn(
                name: "category_uuid",
                table: "articles");

            migrationBuilder.AddColumn<int>(
                name: "category_id",
                table: "articles",
                type: "integer",
                nullable: true,
                comment: "分类ID");

            migrationBuilder.AddColumn<string>(
                name: "proposed_category_name",
                table: "articles",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "建议的分类名称");

            migrationBuilder.CreateIndex(
                name: "ix_articles_category_id",
                table: "articles",
                column: "category_id");

            migrationBuilder.AddForeignKey(
                name: "fk_articles_categories_category_id",
                table: "articles",
                column: "category_id",
                principalTable: "categorys",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
