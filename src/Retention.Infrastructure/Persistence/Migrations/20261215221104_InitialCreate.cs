using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Retention.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:btree_gist", ",,");

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    Email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    MaritalStatus = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: true),
                    HasChildren = table.Column<bool>(type: "boolean", nullable: true),
                    HasPet = table.Column<bool>(type: "boolean", nullable: true),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    RegisteredAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                    table.CheckConstraint("CK_Customers_Contact", "COALESCE(\"Email\", '') ~ '[^[:space:]]' OR COALESCE(\"PhoneNumber\", '') ~ '[^[:space:]]'");
                    table.CheckConstraint("CK_Customers_MaritalStatus", "\"MaritalStatus\" IN ('Single', 'Married', 'Divorced', 'Widowed', 'Separated')");
                    table.CheckConstraint("CK_Customers_Profile", "\"FirstName\" ~ '[^[:space:]]' AND \"LastName\" ~ '[^[:space:]]'\nAND \"Address\" ~ '[^[:space:]]'\nAND \"DateOfBirth\" <= (\"RegisteredAtUtc\" AT TIME ZONE 'UTC')::date");
                    table.CheckConstraint("CK_Customers_Status", "\"Status\" IN ('Active', 'Inactive')");
                });

            migrationBuilder.CreateTable(
                name: "Promotions",
                columns: table => new
                {
                    PromotionId = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    PromotionType = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    DiscountPercentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DiscountDurationMonths = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Promotions", x => x.PromotionId);
                    table.CheckConstraint("CK_Promotions_Dates", "\"EndDate\" >= \"StartDate\" AND \"UpdatedAtUtc\" >= \"CreatedAtUtc\"");
                    table.CheckConstraint("CK_Promotions_PromotionType", "\"PromotionType\" IN ('PercentageDiscount', 'FreeMonths')");
                    table.CheckConstraint("CK_Promotions_Status", "\"Status\" IN ('Draft', 'Active', 'Inactive', 'Expired')");
                    table.CheckConstraint("CK_Promotions_Terms", "\"Name\" ~ '[^[:space:]]' AND \"DiscountDurationMonths\" > 0\nAND \"DiscountPercentage\" BETWEEN 0 AND 100\nAND (\"PromotionType\" <> 'FreeMonths' OR \"DiscountPercentage\" = 100)");
                });

            migrationBuilder.CreateTable(
                name: "ServiceTypes",
                columns: table => new
                {
                    ServiceTypeId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceTypes", x => x.ServiceTypeId);
                    table.CheckConstraint("CK_ServiceTypes_Name", " \"Name\" ~ '[^[:space:]]' ");
                });

            migrationBuilder.CreateTable(
                name: "PromotionConditions",
                columns: table => new
                {
                    PromotionConditionId = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    PromotionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Argument = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    Operator = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    Value = table.Column<string>(type: "text", nullable: false),
                    GroupNumber = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromotionConditions", x => x.PromotionConditionId);
                    table.CheckConstraint("CK_PromotionConditions_Argument", "\"Argument\" IN ('CustomerAge', 'CustomerTenureMonths', 'ActiveContractCount', 'ServiceType', 'MonthlyPrice', 'TotalMonthlyPrice', 'RemainingDays', 'NewContractDurationMonths', 'ActiveService')");
                    table.CheckConstraint("CK_PromotionConditions_Operator", "\"Operator\" IN ('Equal', 'NotEqual', 'GreaterThan', 'GreaterOrEqual', 'LessThan', 'LessOrEqual', 'Exists', 'NotExists')");
                    table.CheckConstraint("CK_PromotionConditions_Rule", "\"GroupNumber\" > 0 AND \"Value\" ~ '[^[:space:]]'\nAND ((\"Argument\" = 'ActiveService') = (\"Operator\" IN ('Exists', 'NotExists')))\nAND CASE\n    WHEN \"Argument\" = 'ActiveService' THEN \"Value\" ~* '^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$'\n    WHEN \"Argument\" = 'ServiceType' THEN \"Value\" ~ '^[1-9][0-9]*$'\n    WHEN \"Argument\" = 'NewContractDurationMonths' THEN \"Value\" IN ('12', '36', '60')\n    WHEN \"Argument\" IN ('MonthlyPrice', 'TotalMonthlyPrice') THEN \"Value\" ~ '^[0-9]+([.][0-9]{1,2})?$'\n    ELSE \"Value\" ~ '^[0-9]+$'\nEND");
                    table.ForeignKey(
                        name: "FK_PromotionConditions_Promotions_PromotionId",
                        column: x => x.PromotionId,
                        principalTable: "Promotions",
                        principalColumn: "PromotionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    ServiceId = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    ServiceTypeId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    BaseMonthlyPrice = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    IsAvailable = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.ServiceId);
                    table.CheckConstraint("CK_Services_Tariff", "\"BaseMonthlyPrice\" BETWEEN 0 AND 99999999.99 AND \"Name\" ~ '[^[:space:]]'");
                    table.ForeignKey(
                        name: "FK_Services_ServiceTypes_ServiceTypeId",
                        column: x => x.ServiceTypeId,
                        principalTable: "ServiceTypes",
                        principalColumn: "ServiceTypeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Contracts",
                columns: table => new
                {
                    ContractId = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    ContractNumber = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                    ServiceId = table.Column<Guid>(type: "uuid", nullable: false),
                    SignedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DurationMonths = table.Column<int>(type: "integer", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false, computedColumnSql: "(\"StartDate\" + make_interval(months => \"DurationMonths\"))::date", stored: true),
                    MonthlyPrice = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    DiscountPercentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    DiscountEndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    CancelledDate = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contracts", x => x.ContractId);
                    table.UniqueConstraint("AK_Contracts_ContractId_CustomerId", x => new { x.ContractId, x.CustomerId });
                    table.CheckConstraint("CK_Contracts_Cancellation", "(\"Status\" = 'Cancelled' AND \"CancelledDate\" IS NOT NULL\n    AND \"CancelledDate\" >= \"SignedDate\" AND \"CancelledDate\" < \"EndDate\")\nOR (\"Status\" <> 'Cancelled' AND \"CancelledDate\" IS NULL)");
                    table.CheckConstraint("CK_Contracts_Dates", " \"SignedDate\" <= \"StartDate\" ");
                    table.CheckConstraint("CK_Contracts_Discount", "(\"DiscountPercentage\" = 0 AND \"DiscountEndDate\" IS NULL)\nOR (\"DiscountPercentage\" > 0 AND \"DiscountPercentage\" <= 100\n    AND \"DiscountEndDate\" IS NOT NULL AND \"DiscountEndDate\" > \"StartDate\"\n    AND \"DiscountEndDate\" <= \"EndDate\")");
                    table.CheckConstraint("CK_Contracts_Duration", " \"DurationMonths\" IN (12, 36, 60) ");
                    table.CheckConstraint("CK_Contracts_Number", " \"ContractNumber\" ~ '[^[:space:]]' ");
                    table.CheckConstraint("CK_Contracts_Price", " \"MonthlyPrice\" BETWEEN 0 AND 99999999.99 ");
                    table.CheckConstraint("CK_Contracts_Status", "\"Status\" IN ('Pending', 'Active', 'Expired', 'Cancelled', 'Renewed')");
                    table.ForeignKey(
                        name: "FK_Contracts_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contracts_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "ServiceId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PromotionServices",
                columns: table => new
                {
                    PromotionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ServiceId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromotionServices", x => new { x.PromotionId, x.ServiceId });
                    table.ForeignKey(
                        name: "FK_PromotionServices_Promotions_PromotionId",
                        column: x => x.PromotionId,
                        principalTable: "Promotions",
                        principalColumn: "PromotionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PromotionServices_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "ServiceId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CustomerOffers",
                columns: table => new
                {
                    CustomerOfferId = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: false),
                    PromotionId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ValidUntilUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    OfferedDiscountPercentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    OfferedDiscountDurationMonths = table.Column<int>(type: "integer", nullable: false),
                    OfferedMonthlyPrice = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    OfferedContractDurationMonths = table.Column<int>(type: "integer", nullable: false),
                    OfferedTerms = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerOffers", x => x.CustomerOfferId);
                    table.UniqueConstraint("AK_CustomerOffers_CustomerOfferId_ContractId", x => new { x.CustomerOfferId, x.ContractId });
                    table.CheckConstraint("CK_CustomerOffers_Status", "\"Status\" IN ('Pending', 'Accepted', 'Rejected', 'Expired')");
                    table.CheckConstraint("CK_CustomerOffers_Terms", "\"ValidUntilUtc\" > \"CreatedAtUtc\" AND \"OfferedTerms\" ~ '[^[:space:]]'\nAND \"OfferedDiscountPercentage\" BETWEEN 0 AND 100\nAND \"OfferedMonthlyPrice\" BETWEEN 0 AND 99999999.99\nAND \"OfferedContractDurationMonths\" IN (12, 36, 60)\nAND \"OfferedDiscountDurationMonths\" BETWEEN 1 AND \"OfferedContractDurationMonths\"");
                    table.ForeignKey(
                        name: "FK_CustomerOffers_Contracts_ContractId_CustomerId",
                        columns: x => new { x.ContractId, x.CustomerId },
                        principalTable: "Contracts",
                        principalColumns: new[] { "ContractId", "CustomerId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerOffers_Promotions_PromotionId",
                        column: x => x.PromotionId,
                        principalTable: "Promotions",
                        principalColumn: "PromotionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Communications",
                columns: table => new
                {
                    CommunicationId = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: false),
                    CustomerOfferId = table.Column<Guid>(type: "uuid", nullable: true),
                    CommunicationType = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    CommunicationReason = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    ScheduledAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SentAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Communications", x => x.CommunicationId);
                    table.CheckConstraint("CK_Communications_CommunicationReason", "\"CommunicationReason\" IN ('ContractExpiring7Days', 'ContractExpiring30Days', 'OfferCreated', 'OfferReminder', 'RenewalConfirmed')");
                    table.CheckConstraint("CK_Communications_CommunicationType", "\"CommunicationType\" IN ('Email', 'Sms', 'PhoneCall', 'CallCenterNotification')");
                    table.CheckConstraint("CK_Communications_Reason", "\"CommunicationReason\" NOT IN ('OfferCreated', 'OfferReminder') OR \"CustomerOfferId\" IS NOT NULL");
                    table.CheckConstraint("CK_Communications_Status", "\"Status\" IN ('Pending', 'Sent', 'Failed', 'Cancelled')");
                    table.CheckConstraint("CK_Communications_StatusAndTime", "(\"Status\" = 'Sent') = (\"SentAtUtc\" IS NOT NULL) AND \"AttemptCount\" >= 0");
                    table.ForeignKey(
                        name: "FK_Communications_Contracts_ContractId_CustomerId",
                        columns: x => new { x.ContractId, x.CustomerId },
                        principalTable: "Contracts",
                        principalColumns: new[] { "ContractId", "CustomerId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Communications_CustomerOffers_CustomerOfferId_ContractId",
                        columns: x => new { x.CustomerOfferId, x.ContractId },
                        principalTable: "CustomerOffers",
                        principalColumns: new[] { "CustomerOfferId", "ContractId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CommunicationAttempts",
                columns: table => new
                {
                    CommunicationAttemptId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CommunicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    AttemptNumber = table.Column<int>(type: "integer", nullable: false),
                    AttemptedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    ErrorMessage = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommunicationAttempts", x => x.CommunicationAttemptId);
                    table.CheckConstraint("CK_CommunicationAttempts_Number", " \"AttemptNumber\" > 0 ");
                    table.CheckConstraint("CK_CommunicationAttempts_Status", "\"Status\" IN ('Sent', 'Failed')");
                    table.ForeignKey(
                        name: "FK_CommunicationAttempts_Communications_CommunicationId",
                        column: x => x.CommunicationId,
                        principalTable: "Communications",
                        principalColumn: "CommunicationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CommunicationAttempts_CommunicationId_AttemptNumber",
                table: "CommunicationAttempts",
                columns: new[] { "CommunicationId", "AttemptNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Communications_ContractId_CommunicationType_CommunicationRe~",
                table: "Communications",
                columns: new[] { "ContractId", "CommunicationType", "CommunicationReason" },
                unique: true,
                filter: " \"CustomerOfferId\" IS NULL OR \"CommunicationReason\" IN ('ContractExpiring7Days', 'ContractExpiring30Days') ");

            migrationBuilder.CreateIndex(
                name: "IX_Communications_ContractId_CustomerId",
                table: "Communications",
                columns: new[] { "ContractId", "CustomerId" });

            migrationBuilder.CreateIndex(
                name: "IX_Communications_CustomerId_ScheduledAtUtc",
                table: "Communications",
                columns: new[] { "CustomerId", "ScheduledAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Communications_CustomerOfferId_CommunicationType_Communicat~",
                table: "Communications",
                columns: new[] { "CustomerOfferId", "CommunicationType", "CommunicationReason" },
                unique: true,
                filter: " \"CustomerOfferId\" IS NOT NULL ");

            migrationBuilder.CreateIndex(
                name: "IX_Communications_CustomerOfferId_ContractId",
                table: "Communications",
                columns: new[] { "CustomerOfferId", "ContractId" });

            migrationBuilder.CreateIndex(
                name: "IX_Communications_Status_ScheduledAtUtc",
                table: "Communications",
                columns: new[] { "Status", "ScheduledAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_ContractNumber",
                table: "Contracts",
                column: "ContractNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_CustomerId_Status",
                table: "Contracts",
                columns: new[] { "CustomerId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_EndDate",
                table: "Contracts",
                column: "EndDate");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_ServiceId",
                table: "Contracts",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerOffers_ContractId_CustomerId",
                table: "CustomerOffers",
                columns: new[] { "ContractId", "CustomerId" });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerOffers_CustomerId_Status_ValidUntilUtc",
                table: "CustomerOffers",
                columns: new[] { "CustomerId", "Status", "ValidUntilUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerOffers_PromotionId",
                table: "CustomerOffers",
                column: "PromotionId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionConditions_PromotionId_GroupNumber",
                table: "PromotionConditions",
                columns: new[] { "PromotionId", "GroupNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_Status_EndDate",
                table: "Promotions",
                columns: new[] { "Status", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_PromotionServices_ServiceId",
                table: "PromotionServices",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_ServiceTypeId",
                table: "Services",
                column: "ServiceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTypes_Name",
                table: "ServiceTypes",
                column: "Name",
                unique: true);

            // Each customer can have only one discount at a time, across all contracts.
            migrationBuilder.Sql("""
                ALTER TABLE "Contracts" ADD CONSTRAINT "EX_Contracts_CustomerDiscount"
                EXCLUDE USING gist (
                    "CustomerId" WITH =,
                    daterange("StartDate", GREATEST("StartDate", LEAST("DiscountEndDate", "CancelledDate")), '[)') WITH &&
                ) WHERE ("DiscountPercentage" > 0);

                CREATE FUNCTION retention_count_attempts() RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                    IF TG_OP IN ('DELETE', 'UPDATE') THEN
                        UPDATE "Communications" SET "AttemptCount" = "AttemptCount" - 1
                        WHERE "CommunicationId" = OLD."CommunicationId";
                    END IF;
                    IF TG_OP IN ('INSERT', 'UPDATE') THEN
                        UPDATE "Communications" SET "AttemptCount" = "AttemptCount" + 1
                        WHERE "CommunicationId" = NEW."CommunicationId";
                    END IF;
                    RETURN NULL;
                END;
                $$;

                CREATE TRIGGER count_attempts
                AFTER INSERT OR DELETE OR UPDATE OF "CommunicationId" ON "CommunicationAttempts"
                FOR EACH ROW EXECUTE FUNCTION retention_count_attempts();

                CREATE FUNCTION retention_touch_promotion() RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                    NEW."UpdatedAtUtc" := clock_timestamp();
                    RETURN NEW;
                END;
                $$;

                CREATE TRIGGER touch_promotion BEFORE UPDATE ON "Promotions"
                FOR EACH ROW EXECUTE FUNCTION retention_touch_promotion();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CommunicationAttempts");

            migrationBuilder.DropTable(
                name: "PromotionConditions");

            migrationBuilder.DropTable(
                name: "PromotionServices");

            migrationBuilder.DropTable(
                name: "Communications");

            migrationBuilder.DropTable(
                name: "CustomerOffers");

            migrationBuilder.DropTable(
                name: "Contracts");

            migrationBuilder.DropTable(
                name: "Promotions");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "ServiceTypes");

            migrationBuilder.Sql("DROP FUNCTION retention_count_attempts(); DROP FUNCTION retention_touch_promotion();");
        }
    }
}
