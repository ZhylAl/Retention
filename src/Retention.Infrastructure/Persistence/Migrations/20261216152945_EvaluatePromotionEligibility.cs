using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Retention.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EvaluatePromotionEligibility : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_PromotionConditions_Argument",
                table: "PromotionConditions");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PromotionConditions_Rule",
                table: "PromotionConditions");

            migrationBuilder.Sql("""
                UPDATE "PromotionConditions"
                SET "Argument" = 'ActiveServiceType',
                    "Operator" = CASE "Operator" WHEN 'Equal' THEN 'Exists' ELSE 'NotExists' END
                WHERE "Argument" = 'ServiceType' AND "Operator" IN ('Equal', 'NotEqual');
                """);

            migrationBuilder.AddCheckConstraint(
                name: "CK_PromotionConditions_Argument",
                table: "PromotionConditions",
                sql: "\"Argument\" IN ('CustomerAge', 'CustomerTenureMonths', 'ActiveContractCount', 'ActiveServiceType', 'MonthlyPrice', 'TotalMonthlyPrice', 'RemainingDays', 'NewContractDurationMonths', 'ActiveService')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PromotionConditions_Rule",
                table: "PromotionConditions",
                sql: "\"GroupNumber\" > 0 AND \"Value\" ~ '[^[:space:]]'\nAND ((\"Argument\" IN ('ActiveService', 'ActiveServiceType')) = (\"Operator\" IN ('Exists', 'NotExists')))\nAND CASE\n    WHEN \"Argument\" = 'ActiveService' THEN \"Value\" ~* '^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$'\n    WHEN \"Argument\" = 'ActiveServiceType' THEN \"Value\" ~ '^[1-9][0-9]*$'\n    WHEN \"Argument\" = 'NewContractDurationMonths' THEN \"Value\" IN ('12', '36', '60')\n    WHEN \"Argument\" IN ('MonthlyPrice', 'TotalMonthlyPrice') THEN \"Value\" ~ '^[0-9]+([.][0-9]{1,2})?$'\n    ELSE \"Value\" ~ '^[0-9]+$'\nEND");
            migrationBuilder.Sql("""
                CREATE FUNCTION is_promotion_eligible(
                    promotion_id uuid, contract_id uuid, check_date date, new_contract_months integer
                ) RETURNS boolean LANGUAGE sql STABLE AS $$
                WITH context AS (
                    SELECT c.*, customer."DateOfBirth"
                    FROM "Contracts" c
                    JOIN "Customers" customer USING ("CustomerId")
                    JOIN "PromotionServices" link ON link."ServiceId" = c."ServiceId"
                    JOIN "Promotions" p ON p."PromotionId" = link."PromotionId"
                    WHERE c."ContractId" = contract_id AND p."PromotionId" = promotion_id
                      AND p."Status" = 'Active' AND check_date BETWEEN p."StartDate" AND p."EndDate"
                      AND new_contract_months IN (12, 36, 60)
                ), priced_contracts AS (
                    SELECT c.*, round(CASE
                        WHEN check_date >= c."StartDate" AND check_date < c."DiscountEndDate"
                         AND (c."CancelledDate" IS NULL OR check_date < c."CancelledDate")
                        THEN c."MonthlyPrice" * (1 - c."DiscountPercentage" / 100)
                        ELSE c."MonthlyPrice"
                    END, 2) AS effective_price
                    FROM "Contracts" c JOIN context x USING ("CustomerId")
                ), active_contracts AS (
                    SELECT c.*, s."ServiceTypeId"
                    FROM priced_contracts c JOIN "Services" s USING ("ServiceId")
                    WHERE c."Status" = 'Active' AND c."StartDate" <= check_date AND check_date < c."EndDate"
                ), tenure AS (
                    SELECT min(h."StartDate") AS first_start
                    FROM (
                        SELECT "StartDate", "Status", "CancelledDate" FROM priced_contracts
                        UNION ALL
                        SELECT a."StartDate", a."Status", a."CancelledDate"
                        FROM "ArchivedContracts" a JOIN context x USING ("CustomerId")
                    ) h
                    WHERE h."StartDate" <= check_date AND h."Status" <> 'Pending'
                      AND (h."CancelledDate" IS NULL OR h."CancelledDate" > h."StartDate")
                ), rule_values AS (
                    SELECT r.*, CASE r."Argument"
                        WHEN 'CustomerAge' THEN extract(year FROM age(check_date, x."DateOfBirth"))
                        WHEN 'CustomerTenureMonths' THEN
                            extract(year FROM age(check_date, t.first_start)) * 12
                            + extract(month FROM age(check_date, t.first_start))
                        WHEN 'ActiveContractCount' THEN (SELECT count(*) FROM active_contracts)
                        WHEN 'MonthlyPrice' THEN (SELECT effective_price FROM priced_contracts WHERE "ContractId" = contract_id)
                        WHEN 'TotalMonthlyPrice' THEN (SELECT coalesce(sum(effective_price), 0) FROM active_contracts)
                        WHEN 'RemainingDays' THEN x."EndDate" - check_date
                        WHEN 'NewContractDurationMonths' THEN new_contract_months
                    END AS actual_value
                    FROM "PromotionConditions" r CROSS JOIN context x CROSS JOIN tenure t
                    WHERE r."PromotionId" = promotion_id
                ), results AS (
                    SELECT "GroupNumber", CASE "Argument"
                        WHEN 'ActiveService' THEN
                            EXISTS (SELECT FROM "Services" s WHERE s."ServiceId" = r."Value"::uuid)
                            AND (EXISTS (SELECT FROM active_contracts a WHERE a."ServiceId" = r."Value"::uuid))
                                = (r."Operator" = 'Exists')
                        WHEN 'ActiveServiceType' THEN
                            EXISTS (SELECT FROM "ServiceTypes" s WHERE s."ServiceTypeId"::text = lower(r."Value"))
                            AND (EXISTS (SELECT FROM active_contracts a WHERE a."ServiceTypeId"::text = lower(r."Value")))
                                = (r."Operator" = 'Exists')
                        ELSE CASE "Operator"
                            WHEN 'Equal' THEN actual_value = "Value"::numeric
                            WHEN 'NotEqual' THEN actual_value <> "Value"::numeric
                            WHEN 'GreaterThan' THEN actual_value > "Value"::numeric
                            WHEN 'GreaterOrEqual' THEN actual_value >= "Value"::numeric
                            WHEN 'LessThan' THEN actual_value < "Value"::numeric
                            WHEN 'LessOrEqual' THEN actual_value <= "Value"::numeric
                            ELSE false
                        END
                    END AS matched
                    FROM rule_values r
                )
                SELECT EXISTS (SELECT FROM context)
                    AND (NOT EXISTS (SELECT FROM results)
                         OR EXISTS (SELECT FROM results GROUP BY "GroupNumber" HAVING bool_and(coalesce(matched, false))));
                $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION is_promotion_eligible(uuid, uuid, date, integer);");
            migrationBuilder.DropCheckConstraint(
                name: "CK_PromotionConditions_Argument",
                table: "PromotionConditions");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PromotionConditions_Rule",
                table: "PromotionConditions");

            migrationBuilder.Sql("""
                UPDATE "PromotionConditions"
                SET "Argument" = 'ServiceType',
                    "Operator" = CASE "Operator" WHEN 'Exists' THEN 'Equal' ELSE 'NotEqual' END
                WHERE "Argument" = 'ActiveServiceType' AND "Operator" IN ('Exists', 'NotExists');
                """);

            migrationBuilder.AddCheckConstraint(
                name: "CK_PromotionConditions_Argument",
                table: "PromotionConditions",
                sql: "\"Argument\" IN ('CustomerAge', 'CustomerTenureMonths', 'ActiveContractCount', 'ServiceType', 'MonthlyPrice', 'TotalMonthlyPrice', 'RemainingDays', 'NewContractDurationMonths', 'ActiveService')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PromotionConditions_Rule",
                table: "PromotionConditions",
                sql: "\"GroupNumber\" > 0 AND \"Value\" ~ '[^[:space:]]'\nAND ((\"Argument\" = 'ActiveService') = (\"Operator\" IN ('Exists', 'NotExists')))\nAND CASE\n    WHEN \"Argument\" = 'ActiveService' THEN \"Value\" ~* '^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$'\n    WHEN \"Argument\" = 'ServiceType' THEN \"Value\" ~ '^[1-9][0-9]*$'\n    WHEN \"Argument\" = 'NewContractDurationMonths' THEN \"Value\" IN ('12', '36', '60')\n    WHEN \"Argument\" IN ('MonthlyPrice', 'TotalMonthlyPrice') THEN \"Value\" ~ '^[0-9]+([.][0-9]{1,2})?$'\n    ELSE \"Value\" ~ '^[0-9]+$'\nEND");
        }
    }
}
