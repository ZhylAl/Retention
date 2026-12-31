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
| `CustomerTenureMonths` | Full months since the customer's first contract started, including archived contracts | `GreaterOrEqual` | `12` |
| `ActiveContractCount` | The number of active contracts that have started and are still in effect | `GreaterOrEqual` | `2` |
| `ActiveServiceType` | Whether any active service belongs to the specified service type | `Exists` or `NotExists` | A UUID from `ServiceTypes.ServiceTypeId` |
| `MonthlyPrice` | The current contract's monthly price after any discount in effect | `GreaterOrEqual` | `50.00` |
| `TotalMonthlyPrice` | The sum of monthly prices after discounts across all active contracts | `GreaterOrEqual` | `140.00` |
| `RemainingDays` | The number of days until the current contract ends | `LessOrEqual` | `30` |
| `NewContractDurationMonths` | The proposed contract term in months | `Equal` | `36` |
| `ActiveService` | Whether the customer has a specific active service | `Exists` or `NotExists` | A UUID from `Services.ServiceId` |

Use a decimal point for monetary values such as `140.00`. For `TotalMonthlyPrice`, this value is the promotion threshold. The application calculates the customer's actual total during eligibility evaluation.

The comparison operators are `Equal` (=), `NotEqual` (≠), `GreaterThan` (>), `GreaterOrEqual` (≥), `LessThan` (<), and `LessOrEqual` (≤). `ActiveService` and `ActiveServiceType` accept only `Exists` and `NotExists`.

## Example with multiple conditions

A customer qualifies if they have been with the company for at least 12 months and have at least two active contracts, **or** if they are at least 25 years old.

| `GroupNumber` | `Argument` | `Operator` | `Value` |
|---:|---|---|---|
| 1 | `CustomerTenureMonths` | `GreaterOrEqual` | `12` |
| 1 | `ActiveContractCount` | `GreaterOrEqual` | `2` |
| 2 | `CustomerAge` | `GreaterOrEqual` | `25` |

All conditions within a group must match (AND). A match in any one group is sufficient (OR).

## Database validation

PostgreSQL requires a positive group number, a nonblank value, a compatible operator, and a value in the expected format. The eligibility function also checks that a referenced service or service type exists.

The `EvaluatePromotionEligibility` migration creates `is_promotion_eligible(promotion_id, contract_id, check_date, new_contract_months)`. The function resolves the customer from the current contract and requires an active promotion linked to its service on the given date. A matching promotion with no conditions qualifies.

Active contracts must have status `Active` and satisfy `StartDate <= check_date < EndDate`. Discounts apply from the start date up to, but excluding, the discount end date or an earlier cancellation date. Each discounted monthly price is rounded to two decimal places before summing.

## Open business questions

For a promotion that offers 15% for adding a service, should the discount apply to the new service or to the renewal of an existing one? `NotExists` checks whether the service is absent when the offer is selected. The service activation must be confirmed before applying the discount.

## Project files

- [Condition model](../src/Retention.Core/Entities/PromotionCondition.cs)
- [Arguments](../src/Retention.Core/Enums/ConditionArgument.cs) and [operators](../src/Retention.Core/Enums/ComparisonOperator.cs)
- [EF Core configuration](../src/Retention.Infrastructure/Persistence/Configurations/PromotionConditionsConfiguration.cs)
- [Sample conditions](../src/Retention.Infrastructure/Persistence/Seed/Seed.sql)
