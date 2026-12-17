# ID-002: Email Change

Status: Planned
Module: Identity
Aggregate Root: UserAccount

## Business Rules

- ID-EC-001: Only Active accounts can request an email change.
- ID-EC-002: The current verified email remains unchanged
  until the new email is verified.
- ID-EC-003: A user can have at most one valid pending
  email change request.
- ID-EC-004: A new request invalidates the previous request.
- ID-EC-005: Requests have a configurable expiration time.
- ID-EC-006: Expired or cancelled requests cannot be confirmed.
- ID-EC-007: Confirmation must match the current request ID.
- ID-EC-008: Email and EmailVerifiedAt change together.
- ID-EC-009: Disabled accounts cannot confirm email changes.
- ID-EC-010: Email uniqueness must be enforced during confirmation.

## Security Requirements

- Require recent reauthentication before requesting a change.
- Verify control of the new email address.
- Notify the existing verified email.
- Verification challenges must be single-use and time-limited.
- Apply rate limits and attempt limits.
- Do not expose verification codes in logs.

## Acceptance Criteria

- Current email remains usable before confirmation.
- Replacing a request invalidates the old request.
- Confirmation updates the verified email.
- Invalid or expired requests do not change the account.
- Concurrent requests cannot violate the single-pending rule.