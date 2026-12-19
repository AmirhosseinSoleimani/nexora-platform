# ID-001: User Account Lifecycle — Verification

## Test Project

Nexora.Identity.Tests

## Relevant Test Classes

- Domain/Accounts/UserAccountTests.cs
- Domain/Accounts/UserAccountEmailChangeTests.cs
- Domain/Accounts/UserAccountPasswordTests.cs

## Acceptance Criteria

- Account creation initializes PendingVerification.
- Blank emails are rejected.
- Email verification sets Active and EmailVerifiedAt.
- Repeated verification is rejected.
- Pending accounts cannot be disabled.
- Active accounts can be disabled.
- Disabled accounts can be reactivated.
- Invalid state transitions are rejected.
- Reactivation preserves EmailVerifiedAt.
- Account identity remains unchanged during transitions.
- Password credentials are optional.
- Password login eligibility depends on account state.
- Password and email changes preserve unrelated aggregate properties.

## Test Command

dotnet test tests/Modules/Identity/Nexora.Identity.Tests/Nexora.Identity.Tests.csproj

## Verification Status

Domain Tests: Pending confirmation of latest local run

Application Tests: Not Implemented for the complete account lifecycle

Integration Tests: Not Implemented

## Related Verification

- ID-002: Email Change
- ID-005: Password Credentials