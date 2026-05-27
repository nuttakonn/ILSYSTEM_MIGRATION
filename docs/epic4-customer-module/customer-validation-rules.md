# Customer Validation Rules

## Domain Rules
- **Citizen ID**: Must be exactly 13 digits. Must pass Thai Citizen ID checksum algorithm. Must be unique across all active customers.
- **Age**: Customer must be between 20 and 65 years old at the time of creation.
- **Name**: First and Last Name (Thai) are required. No special characters allowed.
- **Contact**: At least one primary phone number is required.
- **Address**: Registered Address is mandatory. Current Address can be "Same as Registered".

## Integration Validations
- **AMLO Blacklist**: Customer creation must be blocked if the `IAmloService` returns `IsBlacklisted = true`.
- **NCB Check**: An NCB consent record must exist if proceeding to loan origination, but is optional for basic customer creation.

## Implementation
- Implement rules using FluentValidation in the `ILCore.Application` layer.
- Ensure the Thai Citizen ID checksum is implemented as a custom FluentValidation rule.
- Frontend Zod schemas must replicate all synchronous rules (length, format, required fields).
