
# ID-003: Verification

## Test Project

Nexora.Identity.Tests

## Test Class

Domain/Sessions/AuthenticationSessionTests.cs

## Unit Test Coverage

- Valid session creation
- Unique session identifiers
- Invalid UserAccountId rejection
- Invalid lifetime rejection
- UTC normalization
- Session activation time boundaries
- Session expiration boundaries
- Successful revocation
- Revocation at creation time
- Revocation immediately before expiration
- Expired session revocation rejection
- Repeated revocation
- Invalid revocation time
- UTC revocation timestamp
- Revoked session inactivity
- Preservation of session expiration

## Command

dotnet test tests/Modules/Identity/Nexora.Identity.Tests/Nexora.Identity.Tests.csproj

## Verification Status

Domain Tests: Pending local confirmation
Application Tests: Not implemented
Integration Tests: Not implemented

## Required Future Integration Tests

- Concurrent refresh and revocation
- Account disabling during active sessions
- Access token rejection after account disabling
- Refresh token rotation and replay detection
- Concurrent session creation and account disabling
