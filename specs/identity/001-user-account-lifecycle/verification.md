# ID-001: Verification

## Test Project

Nexora.Identity.Tests

## Acceptance Criteria

- Account creation initializes PendingVerification.
- Empty and whitespace emails are rejected.
- Email verification sets Active and EmailVerifiedAt.
- Repeated verification is rejected.
- Pending accounts cannot be disabled.
- Active accounts can be disabled.
- Disabled accounts can be reactivated.
- Invalid state transitions are rejected.
- Reactivation preserves verification time.
- Account Id and CreatedAt remain unchanged.

## Test Command

dotnet test tests/Modules/Identity/Nexora.Identity.Tests/Nexora.Identity.Tests.csproj

## Verification Status

Pending local test execution.