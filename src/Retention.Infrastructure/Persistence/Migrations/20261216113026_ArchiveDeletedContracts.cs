using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Retention.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ArchiveDeletedContracts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ArchivedContracts",
                columns: table => new
                {
                    ArchivedContractId = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    DeletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "clock_timestamp()"),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractNumber = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                    ServiceId = table.Column<Guid>(type: "uuid", nullable: false),
                    SignedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DurationMonths = table.Column<int>(type: "integer", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    MonthlyPrice = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    DiscountPercentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    DiscountEndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    CancelledDate = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArchivedContracts", x => x.ArchivedContractId);
                    table.CheckConstraint("CK_ArchivedContracts_Status", "\"Status\" IN ('Pending', 'Active', 'Expired', 'Cancelled', 'Renewed')");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArchivedContracts_ContractId",
                table: "ArchivedContracts",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_ArchivedContracts_CustomerId_DeletedAtUtc",
                table: "ArchivedContracts",
                columns: new[] { "CustomerId", "DeletedAtUtc" });

            migrationBuilder.Sql("""
                CREATE FUNCTION retention_archive_contract() RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                    -- OLD contains the final values, including the computed end date.
                    INSERT INTO "ArchivedContracts" (
                        "ContractId", "ContractNumber", "CustomerId", "ServiceId",
                        "SignedDate", "StartDate", "DurationMonths", "EndDate",
                        "MonthlyPrice", "DiscountPercentage", "DiscountEndDate", "Status", "CancelledDate"
                    ) VALUES (
                        OLD."ContractId", OLD."ContractNumber", OLD."CustomerId", OLD."ServiceId",
                        OLD."SignedDate", OLD."StartDate", OLD."DurationMonths", OLD."EndDate",
                        OLD."MonthlyPrice", OLD."DiscountPercentage", OLD."DiscountEndDate", OLD."Status", OLD."CancelledDate"
                    );
                    RETURN NULL;
                END;
                $$;

                CREATE TRIGGER archive_deleted_contract
                AFTER DELETE ON "Contracts"
                FOR EACH ROW EXECUTE FUNCTION retention_archive_contract();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP TRIGGER archive_deleted_contract ON "Contracts";
                DROP FUNCTION retention_archive_contract();
                """);

            migrationBuilder.DropTable(
                name: "ArchivedContracts");
        }
    }
}
