using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBUnoescII.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Client",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstMidName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnrollmentDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Client", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Flower",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FlowerID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Flower", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Flower_Flower_FlowerID",
                        column: x => x.FlowerID,
                        principalTable: "Flower",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "FlowerClients",
                columns: table => new
                {
                    ClientID = table.Column<int>(type: "int", nullable: false),
                    FlowerID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlowerClients", x => new { x.ClientID, x.FlowerID });
                    table.ForeignKey(
                        name: "FK_FlowerClients_Client_ClientID",
                        column: x => x.ClientID,
                        principalTable: "Client",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FlowerClients_Flower_FlowerID",
                        column: x => x.FlowerID,
                        principalTable: "Flower",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Flower_FlowerID",
                table: "Flower",
                column: "FlowerID");

            migrationBuilder.CreateIndex(
                name: "IX_FlowerClients_FlowerID",
                table: "FlowerClients",
                column: "FlowerID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FlowerClients");

            migrationBuilder.DropTable(
                name: "Client");

            migrationBuilder.DropTable(
                name: "Flower");
        }
    }
}
