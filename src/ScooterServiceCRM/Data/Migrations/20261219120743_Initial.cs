using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ScooterServiceCRM.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Scooters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Serial = table.Column<string>(type: "nvarchar(48)", maxLength: 48, nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Scooters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Scooters_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServiceRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScooterId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(240)", maxLength: 240, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceRequests", x => x.Id);
                    table.CheckConstraint("CK_ServiceRequests_Price", "[Price] >= 0 AND [Price] <= 9999999.99");
                    table.ForeignKey(
                        name: "FK_ServiceRequests_Scooters_ScooterId",
                        column: x => x.ScooterId,
                        principalTable: "Scooters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "Id", "Email", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, "olena@example.test", "Олена Бондар", null },
                    { 2, "andrii@example.test", "Андрій Коваль", null },
                    { 3, "mariia@example.test", "Марія Ткачук", null }
                });

            migrationBuilder.InsertData(
                table: "Scooters",
                columns: new[] { "Id", "ClientId", "Model", "Serial", "Status" },
                values: new object[,]
                {
                    { 1, 1, "Segway Ninebot Max G30", "SC-1048", 1 },
                    { 2, 2, "Xiaomi Mi Scooter 4", "SC-2051", 0 },
                    { 3, 3, "Kugoo Kirin G2 Pro", "SC-3062", 1 },
                    { 4, 1, "NIU KQi3 Sport", "SC-4084", 2 }
                });

            migrationBuilder.InsertData(
                table: "ServiceRequests",
                columns: new[] { "Id", "Description", "Price", "ScooterId", "Status" },
                values: new object[,]
                {
                    { 1, "Заміна гальмівних колодок", 2450m, 1, 1 },
                    { 2, "Діагностика акумулятора", 1250m, 2, 0 },
                    { 3, "Заміна покришки", 4950m, 4, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Scooters_ClientId",
                table: "Scooters",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Scooters_Serial",
                table: "Scooters",
                column: "Serial",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_ScooterId",
                table: "ServiceRequests",
                column: "ScooterId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServiceRequests");

            migrationBuilder.DropTable(
                name: "Scooters");

            migrationBuilder.DropTable(
                name: "Clients");
        }
    }
}
