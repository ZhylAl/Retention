# Retention · Promotion eligibility

Section 2.5 of the project specification requires the system to store rules that determine whether a promotion is available to a customer. Each row in `PromotionConditions` represents one condition. A promotion can have multiple conditions.

## Condition fields

| Field | Purpose |
|---|---|
| `PromotionConditionId` | Condition identifier |
| `PromotionId` | Reference to the promotion |
| `Argument` | The property or fact to check |
| `Operator` | The comparison to perform |
| `Value` | The threshold, identifier, or other comparison value |
| `GroupNumber` | The positive number that identifies the condition group |

A condition belongs to a promotion. When selecting an offer, the application evaluates the condition for the customer and, where applicable, the contract. Once the offer is created, `CustomerOffers` records which promotion and contract it applies to.

## Argument reference

| `Argument` | What it checks | Example `Operator` | Example `Value` |
|---|---|---|---|
| `CustomerAge` | The customer's age in full years | `GreaterOrEqual` | `25` |
| `CustomerTenureMonths` | The number of months the customer has been with the company | `GreaterOrEqual` | `12` |
| `ActiveContractCount` | The customer's number of active contracts | `GreaterOrEqual` | `2` |
| `ServiceType` | A service type identified by its ID in `ServiceTypes` | `Equal` | `4` |
| `MonthlyPrice` | The monthly price of the current contract | `GreaterOrEqual` | `50.00` |
| `TotalMonthlyPrice` | The combined monthly price of the customer's active contracts | `GreaterOrEqual` | `140.00` |
| `RemainingDays` | The number of days until the current contract ends | `LessOrEqual` | `30` |
| `NewContractDurationMonths` | The proposed contract term in months | `Equal` | `36` |
| `ActiveService` | Whether the customer has a specific active service | `Exists` or `NotExists` | A UUID from `Services.ServiceId` |

Use a decimal point for monetary values such as `140.00`. For `TotalMonthlyPrice`, this value is the promotion threshold. The application calculates the customer's actual total during eligibility evaluation.

The comparison operators are `Equal` (=), `NotEqual` (≠), `GreaterThan` (>), `GreaterOrEqual` (≥), `LessThan` (<), and `LessOrEqual` (≤). `ActiveService` accepts only `Exists` and `NotExists`.

## Example with multiple conditions

A customer qualifies if they have been with the company for at least 12 months and have at least two active contracts, **or** if they are at least 25 years old.

| `GroupNumber` | `Argument` | `Operator` | `Value` |
|---:|---|---|---|
| 1 | `CustomerTenureMonths` | `GreaterOrEqual` | `12` |
| 1 | `ActiveContractCount` | `GreaterOrEqual` | `2` |
| 2 | `CustomerAge` | `GreaterOrEqual` | `25` |

All conditions within a group must match (AND). A match in any one group is sufficient (OR).

## Database validation

PostgreSQL requires a positive group number, a nonblank value, a compatible operator, and a value in the expected format. For example, `ActiveService` validates the UUID format. Application code must verify that the referenced service exists.

Customer eligibility will be evaluated by application code. That evaluation is still pending. A future promotion editor can use this reference for field labels and input hints.

## Open business questions

1. Should `TotalMonthlyPrice` use contract prices before discounts or include currently active discounts?
2. Should `ServiceType` check the current contract's service type or consider all of the customer's active services?
3. For a promotion that offers 15% for adding a service, should the discount apply to the new service or to the renewal of an existing one? `NotExists` checks whether the service is absent when the offer is selected. The service activation must be confirmed before applying the discount.

## Project files

- [Condition model](Models/PromotionCondition.cs)
- [Arguments](Enums/ConditionArgument.cs) and [operators](Enums/ComparisonOperator.cs)
- [EF Core configuration](Data/Configurations/PromotionConditionsConfiguration.cs)
- [Sample conditions](Data/Seed.sql)
