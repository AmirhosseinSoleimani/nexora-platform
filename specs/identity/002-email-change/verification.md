
# ID-002: Verification

## Test Project

Nexora.Identity.Tests

## Domain Test Coverage

- Pending email change creation
- Current email preservation
- Email normalization at the current model level
- Replacement and cancellation of old requests
- Manual cancellation
- Invalid request rejection
- Request ID validation
- Expiration boundaries
- Verification time boundaries
- Successful email application
- Replay prevention at the aggregate level
- Disabled account restrictions
- Reactivation behavior
- Preservation of state after rejected operations

## Test Command

dotnet test tests/Modules/Identity/Nexora.Identity.Tests/Nexora.Identity.Tests.csproj

## Status

Domain tests: Pending local execution
Application tests: Not implemented
Integration tests: Not implemented

## Required Integration Verification

- OTP cannot be reused.
- OTP belongs to the correct user and request.
- Concurrent requests cannot both become current.
- Normalized email uniqueness is enforced.
- Email application and challenge consumption are atomic.
- Failed transactions leave no partial email changes.
