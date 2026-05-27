# Loan Validation Rules

## Business Rules
- **Customer Eligibility**: Customer must be in an `Active` state and not blacklisted (AMLO).
- **Product Eligibility**: Selected loan product must be active and applicable to the customer's age/occupation.
- **Loan Amount**: Must fall within the product's `MinAmount` and `MaxAmount`.
- **Branch Restrictions**: Loan can only be originated at the customer's registered branch or a designated central branch.

## Submission Rules (Draft -> Submitted)
- All mandatory documents (ID Card, Income Proof) must have an associated uploaded file ID.
- Application must have at least one valid Customer (Primary Borrower).
- Co-borrowers/Guarantors are required based on specific product configurations.

## Idempotency
- The submission command must generate a deterministic hash or accept a client-generated Idempotency Key to prevent double-submission (e.g., user double-clicking "Submit").
