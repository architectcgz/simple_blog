using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddUuidToUserAndArticle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "uuid",
                table: "users",
                type: "character varying(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                comment: "用户UUID（对外暴露）");

            migrationBuilder.AddColumn<string>(
                name: "uuid",
                table: "articles",
                type: "character varying(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                comment: "文章UUID（对外暴露）");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "uuid",
                table: "users");

            migrationBuilder.DropColumn(
                name: "uuid",
                table: "articles");
        }
    }
}
