# ID-006: Password Login — Technical Plan

## 1. Architecture

**Module:** Identity  
**Architecture:** Modular Monolith / Clean Architecture  
**Primary Layer:** Application

Password login orchestrates Domain rules and Infrastructure capabilities without depending directly on database or cryptography implementations.

## 2. Application Components

### LoginWithPasswordCommand

Represents the input of the password authentication Use Case.

Contains:
- Email
- Password

Responsibilities:
- Represent the request.
- Reject structurally invalid input.
- Avoid exposing the plaintext password through ordinary string formatting.

### LoginWithPasswordHandler

Coordinates the password login workflow.

Responsibilities:
- Retrieve the account.
- Request password verification.
- Evaluate account eligibility.
- Reject invalid authentication attempts.
- Initiate session issuance after successful authentication.
- Return the appropriate result.

The Handler must not implement database access, password hashing algorithms or JWT generation.

### LoginWithPasswordResult

Represents two explicit outcomes:

- Rejected
- Authenticated(SessionCredentials)

The current design uses nested record types to keep outcome types grouped under the LoginWithPasswordResult contract.

### IUserAccountRepository

Provides account lookup by email.

Implementation belongs to Infrastructure.

The contract must allow a missing account.

### IPasswordHasher

Provides password verification independent of the hashing technology.

Expected verification outcomes:

- Invalid
- Verified
- VerifiedNeedsRehash

A missing account or credential must be handled without leaking account existence through avoidable timing differences.

Actual hashing, dummy verification and hash-upgrade logic remain Infrastructure/Application implementation requirements.

### Session Issuance

Session issuance is shared by successful authentication workflows.

The implementation must have one authoritative session-creation path.

Existing CreateAuthenticationSessionHandler and AuthenticationSessionIssuer implementations must be reviewed to remove duplicated issuance logic before declaring the workflow complete.

## 3. Workflow

1. Receive LoginWithPasswordCommand.
2. Resolve account with IUserAccountRepository.
3. Obtain the current encoded credential, if available.
4. Call IPasswordHasher.Verify.
5. Reject missing, inactive or credential-invalid accounts.
6. Establish the session through the shared session-issuance workflow.
7. Save the session.
8. Return LoginWithPasswordResult.Authenticated.

## 4. Dependency Direction

Application depends on Domain.

Infrastructure implements contracts owned by Application.

The API depends on the Application Use Cases.

Application must not reference EF Core, ASP.NET Core Identity implementation details or JWT libraries directly.

## 5. Consistency and Security

- Session creation must occur only after successful authentication.
- Credential issuance must not be exposed before persistence succeeds.
- Session creation must consider account disablement races.
- Authentication failures must not disclose account existence.
- Raw credentials must not be logged.
- Password checks and session issuance require appropriate abuse protection.
- Concurrent session operations must respect persistence concurrency requirements.

## 6. Implementation Boundaries

Implemented or introduced in the current Application iteration:

- Password login command and result models.
- Account lookup contract.
- Password verification contract.
- Password login orchestration.
- Session issuance orchestration.

Still requiring implementation or verification:

- Application unit tests.
- Elimination of duplicate session issuance paths.
- Complete VerifiedNeedsRehash handling.
- Production password hashing.
- Real persistence and transaction integration.
- API and dependency injection integration.
- Authentication throttling.
- End-to-end authentication tests.

## 7. Related Work

- ID-001: User Account Lifecycle.
- ID-003: Authentication Session.
- ID-004: Refresh Token Rotation.
- ID-005: Password Credentials.