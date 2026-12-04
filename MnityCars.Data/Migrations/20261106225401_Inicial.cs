using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MnityCars.Data.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Caracteristica",
                columns: table => new
                {
                    CaracteristicaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaracteristicaNome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CaracteristicaDescricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Caracteristica", x => x.CaracteristicaId);
                });

            migrationBuilder.CreateTable(
                name: "Categoria",
                columns: table => new
                {
                    CategoriaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoriaNome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CategoriaDescricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CategoriaImagemURL = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CategoriaAtiva = table.Column<bool>(type: "bit", nullable: false),
                    CategoriaPaiId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categoria", x => x.CategoriaId);
                    table.CheckConstraint("CK_Categoria_Pai", "[CategoriaPaiId] IS NULL OR [CategoriaPaiId] <> [CategoriaId]");
                    table.ForeignKey(
                        name: "FK_Categoria_Categoria_CategoriaPaiId",
                        column: x => x.CategoriaPaiId,
                        principalTable: "Categoria",
                        principalColumn: "CategoriaId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Concessionario",
                columns: table => new
                {
                    ConcessionarioId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConcessionarioNome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ConcessionarioMorada = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ConcessionarioCodigoPostal = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    ConcessionarioLocalidade = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ConcessionarioTelefone = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: true),
                    ConcessionarioEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Concessionario", x => x.ConcessionarioId);
                });

            migrationBuilder.CreateTable(
                name: "Modelo",
                columns: table => new
                {
                    ModeloId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModeloNome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ModeloDescricao = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ModeloImagemURL = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modelo", x => x.ModeloId);
                });

            migrationBuilder.CreateTable(
                name: "TipoEnergia",
                columns: table => new
                {
                    TipoEnergiaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoEnergiaNome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TipoEnergiaDescricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoEnergia", x => x.TipoEnergiaId);
                });

            migrationBuilder.CreateTable(
                name: "TipoViatura",
                columns: table => new
                {
                    TipoViaturaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoViaturaNome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TipoViaturaDescricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoViatura", x => x.TipoViaturaId);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cliente",
                columns: table => new
                {
                    ClienteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteNIF = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: true),
                    ClienteTelefone = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: true),
                    ClienteMorada = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ClienteEstado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Pendente"),
                    UtilizadorId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cliente", x => x.ClienteId);
                    table.CheckConstraint("CK_Cliente_Estado", "[ClienteEstado] IN ('Pendente', 'Ativo', 'Inativo')");
                    table.ForeignKey(
                        name: "FK_Cliente_AspNetUsers_UtilizadorId",
                        column: x => x.UtilizadorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Versao",
                columns: table => new
                {
                    VersaoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VersaoNome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    VersaoDescricao = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    VersaoPreco = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    VersaoImagemURL = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ModeloId = table.Column<int>(type: "int", nullable: false),
                    TipoViaturaId = table.Column<int>(type: "int", nullable: false),
                    TipoEnergiaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Versao", x => x.VersaoId);
                    table.CheckConstraint("CK_Versao_Preco", "[VersaoPreco] >= 0");
                    table.ForeignKey(
                        name: "FK_Versao_Modelo_ModeloId",
                        column: x => x.ModeloId,
                        principalTable: "Modelo",
                        principalColumn: "ModeloId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Versao_TipoEnergia_TipoEnergiaId",
                        column: x => x.TipoEnergiaId,
                        principalTable: "TipoEnergia",
                        principalColumn: "TipoEnergiaId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Versao_TipoViatura_TipoViaturaId",
                        column: x => x.TipoViaturaId,
                        principalTable: "TipoViatura",
                        principalColumn: "TipoViaturaId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Marcacao",
                columns: table => new
                {
                    MarcacaoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MarcacaoDataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()"),
                    MarcacaoDataPretendida = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MarcacaoEstado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Pendente"),
                    MarcacaoDataEnvioDocumentos = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MarcacaoObservacoes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ClienteId = table.Column<int>(type: "int", nullable: false),
                    ConcessionarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Marcacao", x => x.MarcacaoId);
                    table.CheckConstraint("CK_Marcacao_Estado", "[MarcacaoEstado] IN ('Pendente', 'Confirmada', 'Rejeitada')");
                    table.ForeignKey(
                        name: "FK_Marcacao_Cliente_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Cliente",
                        principalColumn: "ClienteId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Marcacao_Concessionario_ConcessionarioId",
                        column: x => x.ConcessionarioId,
                        principalTable: "Concessionario",
                        principalColumn: "ConcessionarioId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CategoriaVersao",
                columns: table => new
                {
                    CategoriaId = table.Column<int>(type: "int", nullable: false),
                    VersaoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriaVersao", x => new { x.CategoriaId, x.VersaoId });
                    table.ForeignKey(
                        name: "FK_CategoriaVersao_Categoria_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categoria",
                        principalColumn: "CategoriaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CategoriaVersao_Versao_VersaoId",
                        column: x => x.VersaoId,
                        principalTable: "Versao",
                        principalColumn: "VersaoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VersaoCaracteristica",
                columns: table => new
                {
                    VersaoId = table.Column<int>(type: "int", nullable: false),
                    CaracteristicaId = table.Column<int>(type: "int", nullable: false),
                    VersaoCaracteristicaValor = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VersaoCaracteristica", x => new { x.VersaoId, x.CaracteristicaId });
                    table.ForeignKey(
                        name: "FK_VersaoCaracteristica_Caracteristica_CaracteristicaId",
                        column: x => x.CaracteristicaId,
                        principalTable: "Caracteristica",
                        principalColumn: "CaracteristicaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VersaoCaracteristica_Versao_VersaoId",
                        column: x => x.VersaoId,
                        principalTable: "Versao",
                        principalColumn: "VersaoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Viatura",
                columns: table => new
                {
                    ViaturaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ViaturaCodigoInterno = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ViaturaMatricula = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: true),
                    ViaturaNumeroChassis = table.Column<string>(type: "nvarchar(17)", maxLength: 17, nullable: true),
                    ViaturaAno = table.Column<int>(type: "int", nullable: false),
                    ViaturaQuilometragem = table.Column<int>(type: "int", nullable: false),
                    ViaturaAtiva = table.Column<bool>(type: "bit", nullable: false),
                    ViaturaVisivelClientes = table.Column<bool>(type: "bit", nullable: false),
                    ViaturaDisponivelTestDrive = table.Column<bool>(type: "bit", nullable: false),
                    VersaoId = table.Column<int>(type: "int", nullable: false),
                    ConcessionarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Viatura", x => x.ViaturaId);
                    table.CheckConstraint("CK_Viatura_Quilometragem", "[ViaturaQuilometragem] >= 0");
                    table.ForeignKey(
                        name: "FK_Viatura_Concessionario_ConcessionarioId",
                        column: x => x.ConcessionarioId,
                        principalTable: "Concessionario",
                        principalColumn: "ConcessionarioId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Viatura_Versao_VersaoId",
                        column: x => x.VersaoId,
                        principalTable: "Versao",
                        principalColumn: "VersaoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemMarcacao",
                columns: table => new
                {
                    ItemMarcacaoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MarcacaoId = table.Column<int>(type: "int", nullable: false),
                    ViaturaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemMarcacao", x => x.ItemMarcacaoId);
                    table.ForeignKey(
                        name: "FK_ItemMarcacao_Marcacao_MarcacaoId",
                        column: x => x.MarcacaoId,
                        principalTable: "Marcacao",
                        principalColumn: "MarcacaoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemMarcacao_Viatura_ViaturaId",
                        column: x => x.ViaturaId,
                        principalTable: "Viatura",
                        principalColumn: "ViaturaId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Caracteristica_CaracteristicaNome",
                table: "Caracteristica",
                column: "CaracteristicaNome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categoria_CategoriaPaiId",
                table: "Categoria",
                column: "CategoriaPaiId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriaVersao_VersaoId",
                table: "CategoriaVersao",
                column: "VersaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_UtilizadorId",
                table: "Cliente",
                column: "UtilizadorId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemMarcacao_MarcacaoId_ViaturaId",
                table: "ItemMarcacao",
                columns: new[] { "MarcacaoId", "ViaturaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemMarcacao_ViaturaId",
                table: "ItemMarcacao",
                column: "ViaturaId");

            migrationBuilder.CreateIndex(
                name: "IX_Marcacao_ClienteId",
                table: "Marcacao",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Marcacao_ConcessionarioId",
                table: "Marcacao",
                column: "ConcessionarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Modelo_ModeloNome",
                table: "Modelo",
                column: "ModeloNome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TipoEnergia_TipoEnergiaNome",
                table: "TipoEnergia",
                column: "TipoEnergiaNome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TipoViatura_TipoViaturaNome",
                table: "TipoViatura",
                column: "TipoViaturaNome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Versao_ModeloId_VersaoNome",
                table: "Versao",
                columns: new[] { "ModeloId", "VersaoNome" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Versao_TipoEnergiaId",
                table: "Versao",
                column: "TipoEnergiaId");

            migrationBuilder.CreateIndex(
                name: "IX_Versao_TipoViaturaId",
                table: "Versao",
                column: "TipoViaturaId");

            migrationBuilder.CreateIndex(
                name: "IX_VersaoCaracteristica_CaracteristicaId",
                table: "VersaoCaracteristica",
                column: "CaracteristicaId");

            migrationBuilder.CreateIndex(
                name: "IX_Viatura_ConcessionarioId",
                table: "Viatura",
                column: "ConcessionarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Viatura_VersaoId",
                table: "Viatura",
                column: "VersaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Viatura_ViaturaCodigoInterno",
                table: "Viatura",
                column: "ViaturaCodigoInterno",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "CategoriaVersao");

            migrationBuilder.DropTable(
                name: "ItemMarcacao");

            migrationBuilder.DropTable(
                name: "VersaoCaracteristica");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Categoria");

            migrationBuilder.DropTable(
                name: "Marcacao");

            migrationBuilder.DropTable(
                name: "Viatura");

            migrationBuilder.DropTable(
                name: "Caracteristica");

            migrationBuilder.DropTable(
                name: "Cliente");

            migrationBuilder.DropTable(
                name: "Concessionario");

            migrationBuilder.DropTable(
                name: "Versao");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Modelo");

            migrationBuilder.DropTable(
                name: "TipoEnergia");

            migrationBuilder.DropTable(
                name: "TipoViatura");
        }
    }
}
