
# ID-002: Email Change

Status: Domain Implemented; Application Pending
Module: Identity
Aggregate Root: UserAccount
Child Entity: EmailChangeRequest

## Business Rules

- ID-EC-001: Only Active accounts can request email changes.
- ID-EC-002: The current verified email remains unchanged
  until successful verification of the new email.
- ID-EC-003: An account can have at most one current
  pending email change request.
- ID-EC-004: Creating a new request cancels the previous one.
- ID-EC-005: A user can cancel the current request.
- ID-EC-006: Invalid requests must not modify existing state.
- ID-EC-007: Cancelled or replaced requests cannot be applied.
- ID-EC-008: Confirmation requires the current request ID.
- ID-EC-009: Verification must occur within the request lifetime.
- ID-EC-010: Applying a verified email updates Email
  and EmailVerifiedAt together.
- ID-EC-011: Disabling an account cancels its pending request.
- ID-EC-012: Reactivation does not restore cancelled requests.
- ID-EC-013: Reusing a completed request is forbidden.

## Security Requirements

- Require recent reauthentication before changing email.
- Verify control of the new email through a secure challenge.
- Notify the previously verified email address.
- Enforce challenge expiration and single-use semantics.
- Apply rate limits and verification attempt limits.
- Do not expose verification codes in logs.
- Enforce normalized email uniqueness.
- Protect against concurrent changes.

## Acceptance Criteria

- Requesting an email change does not change the current email.
- Only a valid current request can be completed.
- The previous request is invalidated on replacement.
- Users can cancel their current requests.
- Expired requests cannot be completed.
- Disabled accounts cannot apply email changes.
- Verification time is recorded when the new email is applied.

## Out of Scope for Current Domain Implementation

- OTP issuance and verification
- Email delivery
- Persistence mappings
- Database transactions
- Integration tests
