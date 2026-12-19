
# ID-004: Refresh Token Rotation

**Status:** Domain Implemented; Application Pending

**Module:** Identity

**Aggregate Root:** AuthenticationSession

**Child Entity:** RefreshToken

## 1. Business Context

Refresh tokens allow users to renew authentication without repeatedly providing their credentials.

To reduce the risk of token theft and reuse, Nexora uses Refresh Token Rotation.

Each successful rotation consumes the previous token and issues a replacement token.

Previously consumed tokens are retained for replay detection.

## 2. Business Rules

- ID-RT-001: Each active session may issue one initial refresh token.
- ID-RT-002: Only one unconsumed refresh token is expected per session.
- ID-RT-003: Refresh token lifetime must be positive.
- ID-RT-004: Refresh token expiration cannot exceed session expiration.
- ID-RT-005: Successful rotation consumes the previous token.
- ID-RT-006: Successful rotation issues a new refresh token.
- ID-RT-007: Consumed tokens cannot be used again.
- ID-RT-008: Reuse of a known consumed token is considered a replay.
- ID-RT-009: Replay detection revokes the associated active session.
- ID-RT-010: Unknown tokens are rejected without revoking the session.
- ID-RT-011: Expired tokens cannot be rotated.
- ID-RT-012: Inactive sessions cannot rotate tokens.
- ID-RT-013: Token hashes must be unique within a session.
- ID-RT-014: Failed validation must not partially rotate a token.
- ID-RT-015: Historical consumed tokens must remain identifiable.

## 3. Refresh Token Lifecycle

Initial issuance:

Active Session -> Initial Refresh Token

Successful rotation:

Current Token -> Consumed

New Token -> Issued

Replay detection:

Consumed Token Reused -> ReplayDetected -> Session Revoked

Unknown token:

Unknown Token -> InvalidToken

## 4. Security Requirements

- Generate opaque tokens using a cryptographically secure random generator.
- Use at least 256 bits of token entropy.
- Store only SHA-256 token hashes.
- Never log raw refresh tokens.
- Protect token transport using TLS.
- Enforce account and session authorization.
- Enforce token expiration.
- Apply single-use semantics.
- Protect against concurrent refresh requests.
- Persist rotation and replay-triggered revocation atomically.
- Retain consumed token history while required for replay detection.

## 5. Aggregate Boundary

AuthenticationSession is the Aggregate Root.

RefreshToken is a Child Entity.

Refresh tokens must be created, consumed and managed through AuthenticationSession.

RefreshToken must not be modified independently through a repository.

## 6. Out of Scope

- Access token issuance.
- HTTP refresh endpoints.
- Raw token generation.
- Email or notification delivery.
- EF Core persistence implementation.
- Database concurrency implementation.
- Client-side token storage.

## 7. Related Specifications

- ID-003: Authentication Session
- ID-001: User Account Lifecycle