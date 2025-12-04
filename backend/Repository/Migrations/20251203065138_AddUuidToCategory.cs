using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddUuidToCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_categorys_categorys_parent_id",
                table: "categorys");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "categorys",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "categorys",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "uuid",
                table: "categorys",
                type: "character varying(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                comment: "分类UUID（对外暴露）");

            // 为现有分类生成 UUID
            migrationBuilder.Sql(@"
                UPDATE categorys 
                SET uuid = gen_random_uuid()::text 
                WHERE uuid = '';
            ");

            migrationBuilder.CreateIndex(
                name: "ix_categorys_uuid",
                table: "categorys",
                column: "uuid",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_categorys_categorys_parent_id",
                table: "categorys",
                column: "parent_id",
                principalTable: "categorys",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_categorys_categorys_parent_id",
                table: "categorys");

            migrationBuilder.DropIndex(
                name: "ix_categorys_uuid",
                table: "categorys");

            migrationBuilder.DropColumn(
                name: "uuid",
                table: "categorys");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "categorys",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "categorys",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "fk_categorys_categorys_parent_id",
                table: "categorys",
                column: "parent_id",
                principalTable: "categorys",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
