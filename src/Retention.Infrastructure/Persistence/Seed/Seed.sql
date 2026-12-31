-- Optional demonstration data. One atomic transaction with dates relative to the UTC seed day.
DO $seed$
DECLARE
    today date := (now() AT TIME ZONE 'UTC')::date;
    types text[] := ARRAY['Electricity', 'Gas', 'TV', 'Internet', 'Mobile'];
    prices numeric[] := ARRAY[120, 80, 50, 100, 45];
    service_ids uuid[] := ARRAY[]::uuid[];
    promotion_ids uuid[] := ARRAY[]::uuid[];
    percentages int[] := ARRAY[20, 15, 100, 10, 5, 12, 8, 25, 30, 18];
    periods int[] := ARRAY[12, 6, 3, 12, 6, 3, 12, 6, 3, 12];
    type_id uuid;
    service_id uuid;
    customer_id uuid;
    contract_id uuid;
    promotion_id uuid;
    offer_id uuid;
    message_id uuid;
    service_index int;
    term int;
    begins date;
    offer_state text;
    offered_at timestamptz;
BEGIN
    LOCK TABLE "Customers", "ServiceTypes", "Promotions" IN SHARE ROW EXCLUSIVE MODE;
    IF EXISTS (SELECT FROM "Customers") OR EXISTS (SELECT FROM "ServiceTypes")
        OR EXISTS (SELECT FROM "Promotions") THEN
        RAISE NOTICE 'Sample data requires an empty database. Skipping.';
        RETURN;
    END IF;

    FOR i IN 1..5 LOOP
        INSERT INTO "ServiceTypes" ("Name") VALUES (types[i]) RETURNING "ServiceTypeId" INTO type_id;
        INSERT INTO "Services" ("ServiceTypeId", "Name", "Description", "BaseMonthlyPrice", "IsAvailable")
        VALUES (type_id, types[i] || ' Basic', 'Base plan for ' || types[i], prices[i], true)
        RETURNING "ServiceId" INTO service_id;
        service_ids[i] := service_id;
    END LOOP;

    FOR i IN 1..10 LOOP
        service_index := 1 + (i - 1) % 5;
        INSERT INTO "Promotions" ("Name", "Description", "PromotionType", "DiscountPercentage",
            "StartDate", "EndDate", "DiscountDurationMonths", "Status", "CreatedAtUtc", "UpdatedAtUtc")
        VALUES (types[service_index] || ' ' || percentages[i] || '%', 'Renewal for ' || periods[i] || ' months of savings',
            CASE WHEN i = 3 THEN 'FreeMonths' ELSE 'PercentageDiscount' END, percentages[i],
            today - 90, CASE WHEN i = 10 THEN today - 1 ELSE today + 90 END, periods[i],
            CASE i WHEN 8 THEN 'Draft' WHEN 9 THEN 'Inactive' WHEN 10 THEN 'Expired' ELSE 'Active' END,
            now() - interval '100 days', now())
        RETURNING "PromotionId" INTO promotion_id;
        promotion_ids[i] := promotion_id;
        INSERT INTO "PromotionServices" ("PromotionId", "ServiceId") VALUES (promotion_id, service_ids[service_index]);
        INSERT INTO "PromotionConditions" ("PromotionId", "Argument", "Operator", "Value", "GroupNumber")
        VALUES (promotion_id, 'CustomerTenureMonths', 'GreaterOrEqual', (i * 3)::text, 1);
    END LOOP;

    INSERT INTO "PromotionServices" ("PromotionId", "ServiceId") VALUES (promotion_ids[4], service_ids[3]);
    INSERT INTO "PromotionConditions" ("PromotionId", "Argument", "Operator", "Value", "GroupNumber") VALUES
        (promotion_ids[1], 'NewContractDurationMonths', 'Equal', '36', 1),
        (promotion_ids[4], 'ActiveContractCount', 'GreaterOrEqual', '2', 1),
        (promotion_ids[4], 'CustomerAge', 'GreaterOrEqual', '25', 2),
        (promotion_ids[6], 'ActiveService', 'NotExists', service_ids[5]::text, 1),
        (promotion_ids[7], 'MonthlyPrice', 'GreaterOrEqual', '50.00', 1);

    FOR i IN 1..30 LOOP
        INSERT INTO "Customers" ("FirstName", "LastName", "DateOfBirth", "Email", "PhoneNumber",
            "MaritalStatus", "HasChildren", "HasPet", "Address", "RegisteredAtUtc", "Status")
        VALUES ('Alex' || i, 'Demo', date '1980-01-01' + i * 200, 'demo' || i || '@example.org',
            CASE WHEN i % 2 = 0 THEN '+120255501' || i::text END,
            CASE WHEN i % 2 = 0 THEN 'Married' ELSE 'Single' END, i % 3 = 0, i % 2 = 0,
            'Test Street ' || i, now() - interval '8 years', CASE WHEN i = 30 THEN 'Inactive' ELSE 'Active' END)
        RETURNING "CustomerId" INTO customer_id;

        service_index := 1 + (i - 1) % 5;
        term := (ARRAY[12,36,60])[1 + (i - 1) % 3];
        begins := (today + i - make_interval(months => term))::date;
        IF i = 30 THEN begins := begins - 100; END IF;
        INSERT INTO "Contracts" ("ContractNumber", "CustomerId", "ServiceId", "SignedDate", "StartDate",
            "DurationMonths", "MonthlyPrice", "DiscountPercentage", "Status")
        VALUES ('DEMO-' || i, customer_id, service_ids[service_index], begins - 3, begins,
            term, prices[service_index], 0, CASE WHEN i = 30 THEN 'Expired' ELSE 'Active' END)
        RETURNING "ContractId" INTO contract_id;

        INSERT INTO "Contracts" ("ContractNumber", "CustomerId", "ServiceId", "SignedDate", "StartDate",
            "DurationMonths", "MonthlyPrice", "DiscountPercentage", "Status", "CancelledDate")
        VALUES ('OLD-' || i, customer_id, service_ids[service_index], begins - 380, begins - 370, 12,
            prices[service_index] - 5, 0, CASE i % 3 WHEN 0 THEN 'Cancelled' WHEN 1 THEN 'Renewed' ELSE 'Expired' END,
            CASE WHEN i % 3 = 0 THEN begins - 120 END);

        IF i <= 5 THEN
            INSERT INTO "Contracts" ("ContractNumber", "CustomerId", "ServiceId", "SignedDate", "StartDate",
                "DurationMonths", "MonthlyPrice", "DiscountPercentage", "DiscountEndDate", "Status")
            VALUES ('EXTRA-' || i, customer_id, service_ids[5], today - 35, today - 30, 12, 45, 10, today + 60, 'Active');
        END IF;

        IF i BETWEEN 6 AND 25 THEN
            offer_state := (ARRAY['Accepted','Rejected','Pending','Expired'])[1 + i % 4];
            offered_at := now() - CASE WHEN offer_state = 'Expired' THEN interval '12 days' ELSE interval '1 day' END;
            INSERT INTO "CustomerOffers" ("CustomerId", "ContractId", "PromotionId", "CreatedAtUtc", "ValidUntilUtc",
                "OfferedDiscountPercentage", "OfferedDiscountDurationMonths", "OfferedMonthlyPrice",
                "OfferedContractDurationMonths", "OfferedTerms", "Status")
            SELECT customer_id, contract_id, "PromotionId", offered_at, offered_at + interval '7 days',
                "DiscountPercentage", "DiscountDurationMonths", prices[service_index], 36,
                "Name" || ' / ' || "Description", offer_state
            FROM "Promotions" WHERE "PromotionId" = promotion_ids[service_index]
            RETURNING "CustomerOfferId" INTO offer_id;

            INSERT INTO "Communications" ("CustomerId", "ContractId", "CustomerOfferId", "CommunicationType",
                "CommunicationReason", "ScheduledAtUtc", "SentAtUtc", "Status")
            VALUES (customer_id, contract_id, offer_id, 'Email', 'OfferCreated', offered_at,
                offered_at + interval '5 minutes', 'Sent') RETURNING "CommunicationId" INTO message_id;
            INSERT INTO "CommunicationAttempts" ("CommunicationId", "AttemptNumber", "AttemptedAtUtc", "Status", "ErrorMessage")
            VALUES (message_id, 1, offered_at, 'Failed', 'Timeout'),
                   (message_id, 2, offered_at + interval '5 minutes', 'Sent', NULL);
        END IF;

        IF i BETWEEN 8 AND 29 THEN
            INSERT INTO "Communications" ("CustomerId", "ContractId", "CommunicationType", "CommunicationReason",
                "ScheduledAtUtc", "Status")
            VALUES (customer_id, contract_id, 'Email', 'ContractExpiring7Days', now() + make_interval(days => i - 7), 'Pending');
        END IF;
    END LOOP;
END;
$seed$;
