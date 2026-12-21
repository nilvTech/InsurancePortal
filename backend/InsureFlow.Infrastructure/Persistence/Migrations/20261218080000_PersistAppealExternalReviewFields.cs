
using System;
using InsureFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InsureFlow.Infrastructure.Persistence.Migrations;

[DbContext(typeof(InsureFlowDbContext))]
[Migration("20261218080000_PersistAppealExternalReviewFields")]
public partial class PersistAppealExternalReviewFields : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "external_id",
            table: "appeal_external_reviews",
            type: "char(36)",
            maxLength: 36,
            nullable: true);

        migrationBuilder.Sql(
            "UPDATE appeal_external_reviews " +
            "SET external_id = UUID() " +
            "WHERE external_id IS NULL;");

        migrationBuilder.AlterColumn<string>(
            name: "external_id",
            table: "appeal_external_reviews",
            type: "char(36)",
            maxLength: 36,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "char(36)",
            oldMaxLength: 36,
            oldNullable: true);

        migrationBuilder.AddColumn<string>(
            name: "external_reference_number",
            table: "appeal_external_reviews",
            type: "varchar(100)",
            maxLength: 100,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "review_due_at_utc",
            table: "appeal_external_reviews",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "responded_at_utc",
            table: "appeal_external_reviews",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_appeal_external_reviews_external_id",
            table: "appeal_external_reviews",
            column: "external_id",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_appeal_external_reviews_external_id",
            table: "appeal_external_reviews");

        migrationBuilder.DropColumn(
            name: "external_id",
            table: "appeal_external_reviews");

        migrationBuilder.DropColumn(
            name: "external_reference_number",
            table: "appeal_external_reviews");

        migrationBuilder.DropColumn(
            name: "review_due_at_utc",
            table: "appeal_external_reviews");

        migrationBuilder.DropColumn(
            name: "responded_at_utc",
            table: "appeal_external_reviews");
    }
}
