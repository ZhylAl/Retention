# Retention · PostgreSQL schema

![Retention ER diagram](ER.svg)

[Open the SVG separately](ER.svg)

<details>
<summary>Mermaid source</summary>

```text
erDiagram
    direction TB
    Customers {
        uuid CustomerId PK
        varchar FirstName
        varchar LastName
        date DateOfBirth
        varchar Email "nullable"
        varchar PhoneNumber "nullable"
        varchar MaritalStatus "nullable"
        boolean HasChildren "nullable"
        boolean HasPet "nullable"
        varchar Address
        timestamptz RegisteredAtUtc
        varchar Status
    }
    Promotions {
        uuid PromotionId PK
        varchar Name
        text Description
        varchar PromotionType
        numeric DiscountPercentage
        date StartDate
        date EndDate
        integer DiscountDurationMonths
        varchar Status
        timestamptz CreatedAtUtc
        timestamptz UpdatedAtUtc
    }
    ServiceTypes {
        integer ServiceTypeId PK
        varchar Name UK
    }
    PromotionConditions {
        uuid PromotionConditionId PK
        uuid PromotionId FK
        varchar Argument
        varchar Operator
        text Value
        integer GroupNumber
    }
    Services {
        uuid ServiceId PK
        integer ServiceTypeId FK
        varchar Name
        text Description
        numeric BaseMonthlyPrice
        boolean IsAvailable
    }
    Contracts {
        uuid ContractId PK
        varchar ContractNumber UK
        uuid CustomerId FK
        uuid ServiceId FK
        date SignedDate
        date StartDate
        integer DurationMonths
        date EndDate "computed"
        numeric MonthlyPrice
        numeric DiscountPercentage
        date DiscountEndDate "nullable"
        varchar Status
        date CancelledDate "nullable"
    }
    ArchivedContracts {
        uuid ArchivedContractId PK
        timestamptz DeletedAtUtc
        uuid ContractId
        varchar ContractNumber
        uuid CustomerId
        uuid ServiceId
        date SignedDate
        date StartDate
        integer DurationMonths
        date EndDate
        numeric MonthlyPrice
        numeric DiscountPercentage
        date DiscountEndDate "nullable"
        varchar Status
        date CancelledDate "nullable"
    }
    PromotionServices {
        uuid PromotionId PK, FK
        uuid ServiceId PK, FK
    }
    CustomerOffers {
        uuid CustomerOfferId PK
        uuid CustomerId FK
        uuid ContractId FK
        uuid PromotionId FK
        timestamptz CreatedAtUtc
        timestamptz ValidUntilUtc
        numeric OfferedDiscountPercentage
        integer OfferedDiscountDurationMonths
        numeric OfferedMonthlyPrice
        integer OfferedContractDurationMonths
        text OfferedTerms
        varchar Status
    }
    Communications {
        uuid CommunicationId PK
        uuid CustomerId FK
        uuid ContractId FK
        uuid CustomerOfferId FK "nullable"
        varchar CommunicationType
        varchar CommunicationReason
        timestamptz ScheduledAtUtc
        timestamptz SentAtUtc "nullable"
        varchar Status
        integer AttemptCount
    }
    CommunicationAttempts {
        integer CommunicationAttemptId PK
        uuid CommunicationId FK
        integer AttemptNumber
        timestamptz AttemptedAtUtc
        varchar Status
        text ErrorMessage "nullable"
    }
    Promotions ||--o{ PromotionConditions : "PromotionId"
    ServiceTypes ||--o{ Services : "ServiceTypeId"
    Customers ||--o{ Contracts : "CustomerId"
    Services ||--o{ Contracts : "ServiceId"
    Promotions ||--o{ PromotionServices : "PromotionId"
    Services ||--o{ PromotionServices : "ServiceId"
    Contracts ||--o{ CustomerOffers : "ContractId, CustomerId"
    Promotions ||--o{ CustomerOffers : "PromotionId"
    Contracts ||--o{ Communications : "ContractId, CustomerId"
    CustomerOffers |o--o{ Communications : "CustomerOfferId, ContractId"
    Communications ||--o{ CommunicationAttempts : "CommunicationId"
```

</details>

## Database rules

- An `AFTER DELETE` trigger copies all fields from a deleted `Contracts` row into `ArchivedContracts` and records when it was deleted. The archive keeps the original IDs without foreign keys. A transaction rollback reverses both the deletion and the archive insert.
- The contract end date is calculated from its start date and term in months. The discount end date is the first day charged at full price.
- A customer's discount periods cannot overlap. Early cancellation ends the discount. PostgreSQL uses the `btree_gist` extension to enforce this rule.
- Conditions within a group use AND. Groups use OR. Condition values are stored as text. The application must validate service IDs stored in `Value`.
- Composite foreign keys ensure that the contract belongs to the customer and that the offer belongs to the contract.
- Contract expiration reminders are unique per contract, channel, and reason (`ContractExpiring7Days` or `ContractExpiring30Days`). Offer communications are unique per offer, channel, and reason. Each delivery attempt is recorded separately, and a trigger updates the attempt count.

## Local setup

The PostgreSQL connection is configured in [appsettings.json](appsettings.json). See the [README](README.md) for machine-specific settings. The database role needs permission to install `btree_gist` if it is missing.

Run `dotnet run -- --migrate` to apply the migrations or `dotnet run -- --seed` to also load sample data into an empty database.
