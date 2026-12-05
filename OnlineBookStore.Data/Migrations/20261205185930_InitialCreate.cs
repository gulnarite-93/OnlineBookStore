using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineBookStore.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Biography = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Isbn = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    PublishedYear = table.Column<int>(type: "int", nullable: false),
                    CoverImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AuthorId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Books_Authors_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Books_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "Biography", "FullName" },
                values: new object[,]
                {
                    { 1, "XII əsr Azərbaycan ədəbiyyatının görkəmli şairi və mütəfəkkiri, 'Xəmsə' müəllifi.", "Nizami Gəncəvi" },
                    { 2, "Dünya ədəbiyyatının böyük psixoloji roman ustası.", "Fyodor Dostoyevski" },
                    { 3, "Siyasi satira və distopik əsərləri ilə tanınan ingilis yazıçısı.", "Corc Oruell" },
                    { 4, "Proqram mühəndisliyi və təmiz kod prinsipləri üzrə tanınmış müəllif.", "Robert C. Martin" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Klassik Ədəbiyyat" },
                    { 2, "Roman" },
                    { 3, "Distopiya" },
                    { 4, "Proqramlaşdırma" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "CategoryId", "CoverImageUrl", "CreatedAt", "Description", "Isbn", "Price", "PublishedYear", "StockQuantity", "Title" },
                values: new object[,]
                {
                    { 1, 1, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nizami Gəncəvinin məşhur məhəbbət poeması.", "9789952360011", 14.50m, 1188, 25, "Leyli və Məcnun" },
                    { 2, 1, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Şərq ədəbiyyatının şah əsərlərindən biri olan mənzum poema.", "9789952360028", 16.00m, 1197, 18, "Yeddi Gözəl" },
                    { 3, 2, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Raskolnikovun daxili sarsıntıları və vicdan mübarizəsindən bəhs edən roman.", "9789952360035", 18.90m, 1866, 30, "Cinayət və Cəza" },
                    { 4, 2, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "İnam, əxlaq və insan təbiəti haqqında fəlsəfi roman.", "9789952360042", 22.50m, 1880, 15, "Karamazov Qardaşları" },
                    { 5, 3, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Totalitar rejim və düşüncə azadlığı haqqında klassik distopiya.", "9789952360059", 15.00m, 1949, 40, "1984" },
                    { 6, 3, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hakimiyyət və cəmiyyət münasibətlərini əks etdirən alleqorik povest.", "9789952360066", 11.50m, 1945, 35, "Heyvanıstan" },
                    { 7, 4, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Oxunaqlı və dayanıqlı proqram kodu yazmaq üçün prinsiplər və təcrübələr.", "9780132350884", 54.00m, 2008, 12, "Clean Code" },
                    { 8, 4, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Proqram sistemlərinin strukturu və arxitektura prinsipləri haqqında bələdçi.", "9780134494166", 58.00m, 2017, 10, "Clean Architecture" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Books_AuthorId",
                table: "Books",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_CategoryId",
                table: "Books",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_Isbn",
                table: "Books",
                column: "Isbn",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
