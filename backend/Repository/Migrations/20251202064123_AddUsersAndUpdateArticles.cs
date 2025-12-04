using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddUsersAndUpdateArticles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "articles",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                comment: "更新时间",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AlterColumn<string>(
                name: "title",
                table: "articles",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                comment: "文章标题",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "articles",
                type: "text",
                nullable: false,
                comment: "文章状态",
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<DateTime>(
                name: "published_at",
                table: "articles",
                type: "timestamp with time zone",
                nullable: true,
                comment: "发布时间",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "proposed_category_name",
                table: "articles",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "建议的分类名称",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "notification_email",
                table: "articles",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "通知邮箱",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "articles",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                comment: "创建时间",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AlterColumn<string>(
                name: "content_type",
                table: "articles",
                type: "text",
                nullable: false,
                comment: "内容类型",
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "content",
                table: "articles",
                type: "text",
                nullable: false,
                comment: "文章内容",
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<int>(
                name: "category_id",
                table: "articles",
                type: "integer",
                nullable: true,
                comment: "分类ID",
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "author_name",
                table: "articles",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "作者姓名（兼容旧数据）",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "author_email",
                table: "articles",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "作者邮箱（兼容旧数据）",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "articles",
                type: "integer",
                nullable: false,
                comment: "文章ID",
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<string>(
                name: "summary",
                table: "articles",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "文章摘要");

            migrationBuilder.AddColumn<int>(
                name: "user_id",
                table: "articles",
                type: "integer",
                nullable: true,
                comment: "作者用户ID");

            migrationBuilder.AddColumn<int>(
                name: "view_count",
                table: "articles",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "浏览次数");

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false, comment: "用户ID")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    username = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false, comment: "用户名"),
                    email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "邮箱"),
                    password_hash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, comment: "密码哈希"),
                    nick_name = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true, comment: "昵称"),
                    bio = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "个人简介"),
                    avatar_url = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true, comment: "头像URL"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "创建时间"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "更新时间"),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true, comment: "是否激活"),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false, comment: "是否删除")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_articles_user_id",
                table: "articles",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_users_is_deleted",
                table: "users",
                column: "is_deleted");

            migrationBuilder.CreateIndex(
                name: "ix_users_username",
                table: "users",
                column: "username",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_articles_users_user_id",
                table: "articles",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_articles_users_user_id",
                table: "articles");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropIndex(
                name: "ix_articles_user_id",
                table: "articles");

            migrationBuilder.DropColumn(
                name: "summary",
                table: "articles");

            migrationBuilder.DropColumn(
                name: "user_id",
                table: "articles");

            migrationBuilder.DropColumn(
                name: "view_count",
                table: "articles");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                table: "articles",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "CURRENT_TIMESTAMP",
                oldComment: "更新时间");

            migrationBuilder.AlterColumn<string>(
                name: "title",
                table: "articles",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldComment: "文章标题");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "articles",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldComment: "文章状态");

            migrationBuilder.AlterColumn<DateTime>(
                name: "published_at",
                table: "articles",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true,
                oldComment: "发布时间");

            migrationBuilder.AlterColumn<string>(
                name: "proposed_category_name",
                table: "articles",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "建议的分类名称");

            migrationBuilder.AlterColumn<string>(
                name: "notification_email",
                table: "articles",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "通知邮箱");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "articles",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "CURRENT_TIMESTAMP",
                oldComment: "创建时间");

            migrationBuilder.AlterColumn<string>(
                name: "content_type",
                table: "articles",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldComment: "内容类型");

            migrationBuilder.AlterColumn<string>(
                name: "content",
                table: "articles",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldComment: "文章内容");

            migrationBuilder.AlterColumn<int>(
                name: "category_id",
                table: "articles",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true,
                oldComment: "分类ID");

            migrationBuilder.AlterColumn<string>(
                name: "author_name",
                table: "articles",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "作者姓名（兼容旧数据）");

            migrationBuilder.AlterColumn<string>(
                name: "author_email",
                table: "articles",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "作者邮箱（兼容旧数据）");

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "articles",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "文章ID")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
        }
    }
}
