using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Gostify.Infrastructure.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "validation_rules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    GostType = table.Column<string>(type: "text", nullable: false),
                    RulePattern = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ErrorMessage = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_validation_rules", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "validation_rules",
                columns: new[] { "Id", "ErrorMessage", "GostType", "RulePattern", "Type" },
                values: new object[,]
                {
                    { 1, "Статья должна быть оформлена: Фамилия И., Название статьи. Журнал, Год, Том: Страницы.", "ГОСТ Р 7.0.5-2008", "^\\s*([А-ЯЁ][а-яё]+\\s+[А-ЯЁ]\\.[А-ЯЁ]\\.)\\s+([^/]+)\\s*//\\s*([^.—]+(?:\\.[^.—]+)*)\\.\\s*—\\s*(\\d{4})\\.\\s*—\\s*Т\\.\\s*(\\d+),\\s*№\\s*(\\d+)\\.\\s*—\\s*С\\.\\s*(\\d+)[—–](\\d+)\\.\\s*$", 1 },
                    { 2, "Книга должна быть оформлена: Фамилия И., Название. Город: Издательство, Год.", "ГОСТ Р 7.0.5-2008", "^[А-ЯЁA-Z][а-яёa-z]+\\s([А-ЯЁA-Z]\\.){1,2}\\s.+?\\.\\s—\\s.+?:\\s.+?,\\s\\d{4}\\.\\s—\\s\\d+\\sс\\.$", 3 },
                    { 3, "Интернет-ресурс должен быть оформлен: Автор. Название. Режим доступа: URL, дата обращения.", "ГОСТ Р 7.0.5-2008", "^\\s*([^.]*)\\.\\s*URL:\\s*(https?://[^\\s\\)]+)\\s*\\(дата обращения:\\s*(\\d{2}\\.\\d{2}\\.\\d{4})\\)\\.\\s*$", 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ValidationRuleEntitys_Type",
                table: "validation_rules",
                column: "Type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "validation_rules");
        }
    }
}
