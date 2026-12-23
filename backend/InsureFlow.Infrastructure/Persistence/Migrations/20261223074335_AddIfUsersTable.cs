
using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace InsureFlow.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />cls
    /// 
    public partial class AddIfUsersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "if_users",
                columns: table => new
                {
                    Id = table.Column<long>(
                        type: "bigint",
                        nullable: false)
                        .Annotation(
                            "MySQL:ValueGenerationStrategy",
                            MySQLValueGenerationStrategy.IdentityColumn),

                    user_guid = table.Column<Guid>(
                        type: "char(36)",
                        nullable: false),

                    tenant_id = table.Column<ulong>(
                        type: "bigint unsigned",
                        nullable: false),

                    role_id = table.Column<long>(
                        type: "bigint",
                        nullable: false),

                    username = table.Column<string>(
                        type: "varchar(100)",
                        maxLength: 100,
                        nullable: false),

                    email = table.Column<string>(
                        type: "varchar(255)",
                        maxLength: 255,
                        nullable: false),

                    password_hash = table.Column<string>(
                        type: "varchar(500)",
                        maxLength: 500,
                        nullable: false),

                    is_active = table.Column<bool>(
                        type: "tinyint(1)",
                        nullable: false),

                    last_login_at_utc = table.Column<DateTime>(
                        type: "datetime(6)",
                        nullable: true),

                    created_at_utc = table.Column<DateTime>(
                        type: "datetime(6)",
                        nullable: false),

                    updated_at_utc = table.Column<DateTime>(
                        type: "datetime(6)",
                        nullable: true),

                    CreatedByUserId = table.Column<long>(
                        type: "bigint",
                        nullable: true),

                    UpdatedByUserId = table.Column<long>(
                        type: "bigint",
                        nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_if_users",
                        x => x.Id);

                    table.ForeignKey(
                        name: "FK_if_users_if_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "if_roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);

                    table.ForeignKey(
                        name: "FK_if_users_tenants_tenant_id",
                        column: x => x.tenant_id,
                        principalTable: "tenants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_if_users_role_id",
                table: "if_users",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "IX_if_users_tenant_id_email",
                table: "if_users",
                columns: new[] { "tenant_id", "email" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_if_users_tenant_id_username",
                table: "if_users",
                columns: new[] { "tenant_id", "username" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_if_users_user_guid",
                table: "if_users",
                column: "user_guid",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "if_users");
        }
    }
}
