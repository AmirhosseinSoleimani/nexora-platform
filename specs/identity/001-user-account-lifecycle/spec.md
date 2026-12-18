# ID-001: User Account Lifecycle

Status: Implemented - Verification Pending
Module: Identity
Layer: Domain
Aggregate Root: UserAccount

## Business Rules

- ID-BR-001: New accounts start in PendingVerification.
- ID-BR-002: Only pending accounts can become verified.
- ID-BR-003: Email verification activates the account.
- ID-BR-004: Active accounts must have EmailVerifiedAt.
- ID-BR-005: Only Active accounts can be disabled.
- ID-BR-006: Only Disabled accounts can be reactivated.
- ID-BR-007: Reactivation preserves EmailVerifiedAt.
- ID-BR-008: Account identity remains unchanged during transitions.

## State Transitions

PendingVerification -> Active: MarkEmailAsVerified
Active -> Disabled: Disable
Disabled -> Active: Reactivate

All other transitions are forbidden.

## Out of Scope

- Email verification challenges and OTP validation
- Session revocation
- Email change
- Persistence and database uniqueness
- Authorization of administrative operations