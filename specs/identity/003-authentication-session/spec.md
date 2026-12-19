
# ID-003: Authentication Session

**Status:** Domain Implemented; Application Pending

**Module:** Identity

**Layer:** Domain

**Aggregate Root:** AuthenticationSession

**Child Entity:** RefreshToken

## 1. Business Context

A user may authenticate from multiple devices.

Each successful authentication creates an independent session.

A session has its own lifecycle, expiration time and revocation state.

Refresh tokens are used to renew authentication without requiring the user to authenticate again.

## 2. Business Rules

- ID-AS-001: Every session belongs to exactly one UserAccount.
- ID-AS-002: UserAccountId must not be empty.
- ID-AS-003: Every session has a unique identifier.
- ID-AS-004: Session lifetime must be positive.
- ID-AS-005: ExpiresAt must be later than CreatedAt.
- ID-AS-006: A session is active only within its validity window and when it is not revoked.
- ID-AS-007: Only active sessions can be revoked.
- ID-AS-008: Expired sessions cannot be revoked.
- ID-AS-009: Repeated revocation does not modify session state.
- ID-AS-010: Revocation must not change ExpiresAt.
- ID-AS-011: A revoked session cannot become active again.
- ID-AS-012: Reactivating a UserAccount does not reactivate its revoked sessions.

## 3. Session Lifecycle

A session can have the following lifecycle conditions:

- Active
- Expired
- Revoked

Expiration is time-derived and does not require an explicit database status transition.

Revocation is an explicit business operation.

## 4. Aggregate Boundary

AuthenticationSession is an independent Aggregate Root.

RefreshToken is a Child Entity managed exclusively through AuthenticationSession.

AuthenticationSession references UserAccount through UserAccountId.

UserAccount does not expose a Sessions collection.

All refresh token lifecycle operations must be controlled through AuthenticationSession.

## 5. Aggregate Responsibilities

AuthenticationSession is responsible for:

- Maintaining session identity.
- Maintaining session ownership.
- Evaluating session validity.
- Managing session expiration.
- Revoking an active session.
- Issuing the initial refresh token.
- Rotating refresh tokens.
- Detecting reuse of consumed refresh tokens.

## 6. Out of Scope

- Access token generation.
- HTTP authentication endpoints.
- Device metadata management.
- EF Core persistence mappings.
- Database transaction implementation.
- Database concurrency control.
- Account status enforcement during API authorization.
- Application-level refresh token workflows.

## 7. Related Specifications

- ID-001: User Account Lifecycle
- ID-002: Email Change
- ID-004: Refresh Token Rotation