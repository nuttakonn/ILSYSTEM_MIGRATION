# Eligibility Rules

## Customer Eligibility
- **Age**: Primary borrower must be 20-65 years old.
- **Blacklist**: Must pass AMLO check. Must not be on internal fraud lists.
- **Existing Loans**: Cannot exceed the maximum allowable active loans product-wide limit.

## Product Eligibility
- **Income Threshold**: Monthly verifiable income must meet product minimums.
- **DSR (Debt Service Ratio)**: Monthly debt obligations (from NCB + Internal) / Monthly Income must not exceed 70%.

## Rule Implementation
- Rules are implemented as `IEligibilityRule` strategies.
- Each rule returns a `RuleResult` with `Passed`, `Message`, and `RuleCode`.
