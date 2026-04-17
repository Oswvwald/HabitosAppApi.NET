using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppGestorHabitos.API.Migrations
{
    /// <inheritdoc />
    public partial class MigracionInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    IdRol = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreRol = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DescripcionRol = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.IdRol);
                });

            migrationBuilder.CreateTable(
                name: "TipoFrecuenciaHabitos",
                columns: table => new
                {
                    IdTipoFrecuenciaHabito = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreFrecuencia = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoFrecuenciaHabitos", x => x.IdTipoFrecuenciaHabito);
                });

            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    IdCliente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRol = table.Column<int>(type: "int", nullable: false),
                    NombresCliente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ApellidosCliente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CorreoCliente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContraseniaCliente = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FechaIngresoCliente = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.IdCliente);
                    table.ForeignKey(
                        name: "FK_Clientes_Roles_IdRol",
                        column: x => x.IdRol,
                        principalTable: "Roles",
                        principalColumn: "IdRol",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Habitos",
                columns: table => new
                {
                    IdHabito = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCliente = table.Column<int>(type: "int", nullable: false),
                    IdTipoFrecuenciaHabito = table.Column<int>(type: "int", nullable: false),
                    NombreHabito = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DescripcionHabito = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaInicioHabito = table.Column<DateTime>(type: "date", nullable: false),
                    EstadoHabito = table.Column<bool>(type: "bit", nullable: false),
                    FrecuenciaSemanalObjetivo = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Habitos", x => x.IdHabito);
                    table.ForeignKey(
                        name: "FK_Habitos_Clientes_IdCliente",
                        column: x => x.IdCliente,
                        principalTable: "Clientes",
                        principalColumn: "IdCliente",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Habitos_TipoFrecuenciaHabitos_IdTipoFrecuenciaHabito",
                        column: x => x.IdTipoFrecuenciaHabito,
                        principalTable: "TipoFrecuenciaHabitos",
                        principalColumn: "IdTipoFrecuenciaHabito",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FrecuenciaDiasHabitos",
                columns: table => new
                {
                    IdFrecuenciaDia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdHabito = table.Column<int>(type: "int", nullable: false),
                    DiaFrecuencia = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FrecuenciaDiasHabitos", x => x.IdFrecuenciaDia);
                    table.ForeignKey(
                        name: "FK_FrecuenciaDiasHabitos_Habitos_IdHabito",
                        column: x => x.IdHabito,
                        principalTable: "Habitos",
                        principalColumn: "IdHabito",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RegistroHabitos",
                columns: table => new
                {
                    IdRegistroHabito = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdHabito = table.Column<int>(type: "int", nullable: false),
                    DiaRegistro = table.Column<DateTime>(type: "date", nullable: false),
                    RegistroCumplido = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistroHabitos", x => x.IdRegistroHabito);
                    table.ForeignKey(
                        name: "FK_RegistroHabitos_Habitos_IdHabito",
                        column: x => x.IdHabito,
                        principalTable: "Habitos",
                        principalColumn: "IdHabito",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_CorreoCliente",
                table: "Clientes",
                column: "CorreoCliente",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_IdRol",
                table: "Clientes",
                column: "IdRol");

            migrationBuilder.CreateIndex(
                name: "IX_FrecuenciaDiasHabitos_IdHabito_DiaFrecuencia",
                table: "FrecuenciaDiasHabitos",
                columns: new[] { "IdHabito", "DiaFrecuencia" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Habitos_IdCliente",
                table: "Habitos",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "IX_Habitos_IdTipoFrecuenciaHabito",
                table: "Habitos",
                column: "IdTipoFrecuenciaHabito");

            migrationBuilder.CreateIndex(
                name: "IX_RegistroHabitos_IdHabito_DiaRegistro",
                table: "RegistroHabitos",
                columns: new[] { "IdHabito", "DiaRegistro" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FrecuenciaDiasHabitos");

            migrationBuilder.DropTable(
                name: "RegistroHabitos");

            migrationBuilder.DropTable(
                name: "Habitos");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "TipoFrecuenciaHabitos");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
