
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace InsureFlow.Infrastructure.Persistence.Migrations
{
    public partial class CreateMissingAuthorizationTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuthorizationDiagnoses",
                columns: table => new
                {
                    Id = table.Column<long>(
                        type: "bigint",
                        nullable: false)
                        .Annotation(
                            "MySQL:ValueGenerationStrategy",
                            MySQLValueGenerationStrategy.IdentityColumn),

                    AuthorizationId = table.Column<long>(
                        type: "bigint",
                        nullable: false),

                    Description = table.Column<string>(
                        type: "longtext",
                        nullable: true),

                    Icd10Code = table.Column<string>(
                        type: "longtext",
                        nullable: false),

                    Sequence = table.Column<int>(
                        type: "int",
                        nullable: false),

                    TenantId = table.Column<long>(
                        type: "bigint",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuthorizationDiagnoses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuthorizationNotes",
                columns: table => new
                {
                    Id = table.Column<long>(
                        type: "bigint",
                        nullable: false)
                        .Annotation(
                            "MySQL:ValueGenerationStrategy",
                            MySQLValueGenerationStrategy.IdentityColumn),

                    AuthorizationId = table.Column<long>(
                        type: "bigint",
                        nullable: false),

                    CreatedAt = table.Column<DateTime>(
                        type: "datetime(6)",
                        nullable: false),

                    NoteText = table.Column<string>(
                        type: "longtext",
                        nullable: false),

                    NoteType = table.Column<string>(
                        type: "longtext",
                        nullable: false),

                    TenantId = table.Column<long>(
                        type: "bigint",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuthorizationNotes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuthorizationServiceLines",
                columns: table => new
                {
                    Id = table.Column<long>(
                        type: "bigint",
                        nullable: false)
                        .Annotation(
                            "MySQL:ValueGenerationStrategy",
                            MySQLValueGenerationStrategy.IdentityColumn),

                    ApprovedAmount = table.Column<decimal>(
                        type: "decimal(18,2)",
                        nullable: true),

                    AuthorizationId = table.Column<long>(
                        type: "bigint",
                        nullable: false),

                    CptHcpcsCode = table.Column<string>(
                        type: "longtext",
                        nullable: false),

                    DiagnosisCode = table.Column<string>(
                        type: "longtext",
                        nullable: true),

                    Modifier = table.Column<string>(
                        type: "longtext",
                        nullable: true),

                    RequestedAmount = table.Column<decimal>(
                        type: "decimal(18,2)",
                        nullable: true),

                    Status = table.Column<string>(
                        type: "longtext",
                        nullable: false),

                    TenantId = table.Column<long>(
                        type: "bigint",
                        nullable: false),

                    UnitsApproved = table.Column<int>(
                        type: "int",
                        nullable: true),

                    UnitsRequested = table.Column<int>(
                        type: "int",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuthorizationServiceLines", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "AuthorizationDiagnoses");
            migrationBuilder.DropTable(name: "AuthorizationNotes");
            migrationBuilder.DropTable(name: "AuthorizationServiceLines");
        }
    }
}
