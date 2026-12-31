using Microsoft.EntityFrameworkCore.Migrations;

namespace Retention.Infrastructure.Persistence.Migrations;

public partial class SyncCustomerStatus : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE FUNCTION retention_customer_status(customer_id uuid)
            RETURNS text LANGUAGE sql STABLE AS $$
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM "Contracts" c
                    WHERE c."CustomerId" = customer_id AND c."Status" = 'Active'
                      AND c."StartDate" <= (now() AT TIME ZONE 'UTC')::date
                      AND c."EndDate" > (now() AT TIME ZONE 'UTC')::date
                ) THEN 'Active' ELSE 'Inactive' END;
            $$;

            CREATE FUNCTION retention_refresh_customer_statuses(target_id uuid DEFAULT NULL)
            RETURNS void LANGUAGE plpgsql AS $$
            DECLARE
                id uuid;
                new_status text;
            BEGIN
                -- Lock before recalculating so concurrent cancellations see each other's changes.
                FOR id IN
                    SELECT "CustomerId" FROM "Customers"
                    WHERE "CustomerId" = target_id OR
                        (target_id IS NULL AND "Status" <> retention_customer_status("CustomerId"))
                    ORDER BY "CustomerId" FOR NO KEY UPDATE
                LOOP
                    new_status := retention_customer_status(id);
                    UPDATE "Customers" SET "Status" = new_status
                    WHERE "CustomerId" = id AND "Status" <> new_status;
                END LOOP;
            END;
            $$;

            CREATE FUNCTION retention_contract_changed() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN
                IF TG_OP = 'DELETE' THEN
                    PERFORM retention_refresh_customer_statuses(OLD."CustomerId");
                ELSE
                    IF TG_OP = 'UPDATE' AND NEW."CustomerId" <> OLD."CustomerId" THEN
                        PERFORM retention_refresh_customer_statuses(OLD."CustomerId");
                    END IF;
                    PERFORM retention_refresh_customer_statuses(NEW."CustomerId");
                END IF;
                RETURN NULL;
            END;
            $$;

            CREATE TRIGGER sync_customer_status
            AFTER INSERT OR DELETE OR UPDATE OF "CustomerId", "Status", "StartDate", "DurationMonths"
            ON "Contracts" FOR EACH ROW EXECUTE FUNCTION retention_contract_changed();

            SELECT retention_refresh_customer_statuses();
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DROP TRIGGER sync_customer_status ON "Contracts";
            DROP FUNCTION retention_contract_changed();
            DROP FUNCTION retention_refresh_customer_statuses(uuid);
            DROP FUNCTION retention_customer_status(uuid);
            """);
    }
}
