
# ID-004: Refresh Token Rotation - Verification

## 1. Test Project

Nexora.Identity.Tests

## 2. Test Class

Domain/Sessions/AuthenticationSessionRefreshTokenTests.cs

## 3. Domain Unit Test Coverage

- Initial token issuance.
- Unique token identifiers.
- Invalid hash rejection.
- Invalid lifetime rejection.
- Session expiration enforcement.
- Initial token issuance restrictions.
- Successful token rotation.
- Multiple consecutive rotations.
- Previous token consumption.
- Historical token retention.
- Replay detection.
- Replay-triggered session revocation.
- Older token replay detection.
- Unknown token rejection.
- Expired token rejection.
- Revoked session rejection.
- Duplicate token hash rejection.
- State preservation after failed operations.
- UTC timestamp normalization.

## 4. Test Command

dotnet test tests/Modules/Identity/Nexora.Identity.Tests/Nexora.Identity.Tests.csproj

## 5. Verification Status

Domain Unit Tests: Passed

Application Tests: Not Implemented

Integration Tests: Not Implemented

## 6. Required Future Integration Tests

- Concurrent refresh attempts.
- Atomic token consumption and issuance.
- Replay revocation persistence.
- Transaction rollback behavior.
- Session expiration enforcement.
- Disabled account rejection.
- Refresh token hash uniqueness.
- Access token rejection after session revocation.
- Historical token persistence and replay detection.