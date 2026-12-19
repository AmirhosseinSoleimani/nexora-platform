
# ID-003: Authentication Session

Status: Domain Implemented
Module: Identity
Aggregate Root: AuthenticationSession

## Business Context

A user may have multiple authentication sessions
across different devices.

Each session has an independent lifecycle.

## Business Rules

- ID-AS-001: Every session belongs to one UserAccount.
- ID-AS-002: UserAccountId must not be empty.
- ID-AS-003: Every session has a unique identifier.
- ID-AS-004: Session lifetime must be positive.
- ID-AS-005: ExpiresAt must be later than CreatedAt.
- ID-AS-006: A session is active only within its
  validity window and when it is not revoked.
- ID-AS-007: Only active sessions can be revoked.
- ID-AS-008: Expired sessions cannot be revoked.
- ID-AS-009: Repeated revocation does not modify state.
- ID-AS-010: Revocation must not change ExpiresAt.
- ID-AS-011: A revoked session cannot become active again.
- ID-AS-012: Reactivating a user account does not
  reactivate revoked sessions.

## Session Lifecycle

Active -> Revoked
Active -> Expired

Expiration is time-derived, not an explicit
persisted status transition.

## Aggregate Boundary

AuthenticationSession is an independent Aggregate Root.

It references UserAccount by UserAccountId only.

UserAccount does not own a collection of sessions.

## Out of Scope

- Access token issuance
- Refresh token rotation
- Device metadata
- Persistence
- Database transactions
- Session concurrency
- Account status verification
