
# ID-004: Refresh Token Rotation - Technical Plan

## 1. Architecture

Architecture: Modular Monolith

Internal Architecture: Clean Architecture

Module: Identity

## 2. Domain Components

### AuthenticationSession

Aggregate Root.

Responsibilities:

- IssueInitialRefreshToken
- RotateRefreshToken
- Revoke
- IsActiveAt

### RefreshToken

Child Entity.

Properties:

- Id
- TokenHash
- IssuedAt
- ExpiresAt
- ConsumedAt

Responsibilities:

- Validate token hash format.
- Track token issuance.
- Track token expiration.
- Track token consumption.
- Prevent repeated consumption.

### RefreshTokenRotationResult

Result values:

- Rotated
- InvalidToken
- ExpiredToken
- ReplayDetected
- SessionInactive

## 3. Implemented Domain Behaviors

- Initial refresh token issuance.
- Refresh token rotation.
- Previous token consumption.
- Historical token tracking.
- Replay detection.
- Session revocation on replay.
- Token expiration validation.
- Session expiration enforcement.
- Token hash format validation.
- Prevention of token hash reuse.

## 4. Application Responsibilities

Planned implementation:

### Refresh Token Generation

- Generate cryptographically secure random tokens.
- Generate raw token values.
- Calculate SHA-256 hashes.
- Return raw token values only to the authorized client.

### RefreshSession Use Case

1. Receive the presented refresh token.
2. Calculate its hash.
3. Identify the associated session.
4. Verify account status.
5. Verify session ownership and validity.
6. Generate a replacement refresh token.
7. Execute Domain rotation.
8. Persist the updated session.
9. Issue a new access token.
10. Return the new credentials.

### Replay Handling

When ReplayDetected is returned:

- Revoke the session.
- Persist the revocation.
- Record a security event.
- Reject the refresh request.

Replay-triggered revocation must not be rolled back merely because the request is rejected.

## 5. Infrastructure Responsibilities

- EF Core mappings for AuthenticationSession.
- EF Core mappings for RefreshToken.
- Session repository implementation.
- Complete token history loading.
- Database transaction coordination.
- Optimistic concurrency control.
- Unique token hash constraints.
- Security audit logging.
- Token history retention policies.

## 6. Consistency Requirements

- Token consumption and replacement issuance must be atomic.
- Concurrent refresh requests must not both succeed.
- Replay-triggered revocation must be persisted.
- Failed transactions must not leave partial rotation state.
- Token history must remain available for replay detection.

## 7. Security Requirements

- Use cryptographically secure random token generation.
- Never persist raw refresh tokens.
- Use constant-time hash comparison.
- Do not expose internal replay details to clients.
- Validate account and session status.
- Enforce session expiration.
- Reject previously consumed tokens.
- Enforce TLS for token transmission.

## 8. Implementation Status

### Implemented

- Domain Aggregate
- RefreshToken Child Entity
- RefreshTokenRotationResult
- Initial token issuance
- Token rotation
- Replay detection
- Domain Unit Tests

### Pending

- Application Use Cases
- Secure token generation
- Constant-time hash comparison
- EF Core persistence
- Transactional rotation
- Concurrency control
- Integration tests
- Access token invalidation strategy