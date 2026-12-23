using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InsureFlow.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameIfUsersToAppUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_if_users_if_roles_role_id",
                table: "if_users");

            migrationBuilder.DropForeignKey(
                name: "FK_if_users_tenants_tenant_id",
                table: "if_users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_if_users",
                table: "if_users");

            migrationBuilder.RenameTable(
                name: "if_users",
                newName: "app_users");

            migrationBuilder.RenameIndex(
                name: "IX_if_users_user_guid",
                table: "app_users",
                newName: "IX_app_users_user_guid");

            migrationBuilder.RenameIndex(
                name: "IX_if_users_tenant_id_username",
                table: "app_users",
                newName: "IX_app_users_tenant_id_username");

            migrationBuilder.RenameIndex(
                name: "IX_if_users_tenant_id_email",
                table: "app_users",
                newName: "IX_app_users_tenant_id_email");

            migrationBuilder.RenameIndex(
                name: "IX_if_users_role_id",
                table: "app_users",
                newName: "IX_app_users_role_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_app_users",
                table: "app_users",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_app_users_if_roles_role_id",
                table: "app_users",
                column: "role_id",
                principalTable: "if_roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_app_users_tenants_tenant_id",
                table: "app_users",
                column: "tenant_id",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_app_users_if_roles_role_id",
                table: "app_users");

            migrationBuilder.DropForeignKey(
                name: "FK_app_users_tenants_tenant_id",
                table: "app_users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_app_users",
                table: "app_users");

            migrationBuilder.RenameTable(
                name: "app_users",
                newName: "if_users");

            migrationBuilder.RenameIndex(
                name: "IX_app_users_user_guid",
                table: "if_users",
                newName: "IX_if_users_user_guid");

            migrationBuilder.RenameIndex(
                name: "IX_app_users_tenant_id_username",
                table: "if_users",
                newName: "IX_if_users_tenant_id_username");

            migrationBuilder.RenameIndex(
                name: "IX_app_users_tenant_id_email",
                table: "if_users",
                newName: "IX_if_users_tenant_id_email");

            migrationBuilder.RenameIndex(
                name: "IX_app_users_role_id",
                table: "if_users",
                newName: "IX_if_users_role_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_if_users",
                table: "if_users",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_if_users_if_roles_role_id",
                table: "if_users",
                column: "role_id",
                principalTable: "if_roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_if_users_tenants_tenant_id",
                table: "if_users",
                column: "tenant_id",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
