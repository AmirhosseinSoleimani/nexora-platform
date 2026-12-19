
# ID-003: Authentication Session - Technical Plan

## 1. Architecture

Architecture: Modular Monolith

Internal Architecture: Clean Architecture

Module: Identity

Domain Project: Nexora.Identity.Domain

Application Project: Nexora.Identity.Application

Infrastructure Project: Nexora.Identity.Infrastructure

## 2. Domain Model

### Aggregate Root

AuthenticationSession

Responsibilities:

- Create an authentication session.
- Maintain session identity and ownership.
- Evaluate session validity.
- Revoke an active session.
- Issue the initial refresh token.
- Rotate refresh tokens.
- Detect refresh token replay.

### Child Entity

RefreshToken

Responsibilities:

- Maintain token identity.
- Maintain token hash.
- Track issuance time.
- Track expiration time.
- Track consumption time.
- Prevent repeated consumption.

### Result Type

RefreshTokenRotationResult

Possible results:

- Rotated
- InvalidToken
- ExpiredToken
- ReplayDetected
- SessionInactive

## 3. Domain Behaviors

AuthenticationSession exposes:

- IsActiveAt(DateTimeOffset now)
- Revoke(DateTimeOffset now)
- IssueInitialRefreshToken(...)
- RotateRefreshToken(...)

RefreshToken exposes internal lifecycle operations:

- MatchesHash(...)
- Consume(...)
- ValidateHash(...)

Refresh token lifecycle must be controlled through AuthenticationSession.

## 4. Time Management

Time values are supplied to Domain by Application.

Application should use TimeProvider to obtain UTC timestamps.

Domain must not depend on system clocks directly.

Session expiration is calculated using CreatedAt and Lifetime.

Refresh token expiration cannot exceed session expiration.

## 5. Application Responsibilities

Planned Use Cases:

- CreateAuthenticationSession
- RefreshSession
- Logout
- LogoutAllSessions
- GetActiveSessions
- RevokeAuthenticationSession

Application must:

- Verify account status.
- Verify session ownership.
- Generate cryptographically secure refresh tokens.
- Calculate token hashes.
- Coordinate token rotation.
- Issue access tokens.
- Coordinate persistence and transactions.
- Handle replay detection results.
- Ensure replay-triggered revocation is persisted.

## 6. Infrastructure Responsibilities

- EF Core persistence.
- AuthenticationSession mappings.
- RefreshToken mappings.
- Session repository implementation.
- Refresh token history persistence.
- Database transaction coordination.
- Optimistic concurrency control.
- Unique token hash constraints.
- Security audit logging.

## 7. Consistency Requirements

- Only one current unconsumed refresh token is expected per session.
- Successful rotation consumes the previous token and issues a new token.
- Consumed tokens remain identifiable for replay detection.
- Replay-triggered revocation must be persisted.
- Concurrent refresh requests must not both commit successfully.
- Account disabling must prevent continued authenticated access.
- Revoked sessions must not become active again.

## 8. Security Considerations

- Raw refresh tokens must never be persisted.
- Token generation must use a cryptographically secure random generator.
- Token hashes must be compared using a constant-time comparison.
- Token lifetime must be bounded by session lifetime.
- Consumed token history must remain available while needed for replay detection.
- Access token validation must account for session revocation.

## 9. Current Limitations

The current implementation covers Domain behavior only.

The following are not implemented yet:

- Application use cases.
- Access token generation.
- Raw refresh token generation.
- EF Core mappings.
- Transactional rotation.
- Database concurrency protection.
- Constant-time token hash comparison.
- Integration tests.