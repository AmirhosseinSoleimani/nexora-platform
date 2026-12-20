# ID-005: Password Credentials — Technical Plan

## 1. Architecture

**Architecture:** Modular Monolith / Clean Architecture

**Module:** Identity

**Domain Project:** Nexora.Identity.Domain

**Application Project:** Nexora.Identity.Application

**Infrastructure Project:** Nexora.Identity.Infrastructure

## 2. Domain Components

### UserAccount

Aggregate Root.

Password-related members:

- PasswordCredential
- HasPassword
- CanLoginWithPassword
- SetInitialPassword
- ChangePassword

Responsibilities:

- Enforce account status requirements.
- Enforce initial credential establishment rules.
- Enforce credential replacement rules.
- Preserve unrelated account properties during password changes.

### PasswordCredential

Immutable Value Object.

Properties:

- EncodedHash
- SetAt

Responsibilities:

- Validate credential construction.
- Normalize timestamps to UTC.
- Provide value-based equality.
- Avoid exposing the encoded hash through ordinary ToString output.

## 3. Domain Invariants

- An account has zero or one current password credential.
- A disabled account cannot set or change credentials.
- Only an active account with an existing credential may change its password.
- Invalid replacement attempts must preserve the previous credential.
- Credential replacement must not modify account identity, email or verification state.

## 4. Application Responsibilities

### 4.1 Establish Initial Password — Pending

Workflow:

1. Identify the account through a trusted registration or authenticated account workflow.
2. Authorize password establishment.
3. Enforce the password security policy.
4. Hash the raw password securely.
5. Invoke UserAccount.SetInitialPassword.
6. Persist the aggregate.

The Application must ensure that an unauthorized caller cannot establish credentials for another account.

### 4.2 Change Password — Pending

Workflow:

1. Authenticate the current user.
2. Require recent reauthentication or another approved authorization proof.
3. Verify the current password or an authorized recovery challenge.
4. Enforce the password security policy.
5. Verify that the new raw password is not the same as the current password, according to the agreed policy.
6. Hash the new password securely.
7. Invoke UserAccount.ChangePassword.
8. Persist the aggregate.
9. Apply the defined session-revocation policy.

The Domain checks credential replacement rules but does not verify the current plaintext password.

### 4.3 Password Login — In Progress

Related specification: ID-006 Password Login.

Workflow:

1. Receive LoginWithPasswordCommand.
2. Resolve UserAccount by normalized email.
3. Retrieve the current PasswordCredential when available.
4. Verify the supplied password using IPasswordHasher.
5. Check UserAccount.CanLoginWithPassword.
6. Return LoginWithPasswordResult.Rejected when authentication fails.
7. Establish an AuthenticationSession after successful verification.
8. Issue access and refresh credentials.
9. Persist the session.
10. Return LoginWithPasswordResult.Authenticated.

Application components introduced:

- LoginWithPasswordCommand
- LoginWithPasswordHandler
- LoginWithPasswordResult
- IPasswordHasher
- PasswordCheckResult
- AuthenticationSessionIssuer

The existing session creation workflow must be reviewed to avoid duplicate session issuance logic.

Outstanding requirements:

- Dedicated LoginWithPasswordHandler unit tests.
- Complete VerifiedNeedsRehash handling.
- Session issuance consolidation.
- Account enumeration protection.
- Authentication rate limiting.
- Transaction and concurrency verification.

## 5. Infrastructure Responsibilities

### Password Hashing

- Implement secure password hashing and verification.
- Use an appropriate password hashing algorithm and parameters.
- Support password hash algorithm/version evolution.
- Support password rehashing when older parameters are detected.

### Persistence

- Map PasswordCredential using EF Core as an owned or complex value.
- Persist EncodedHash and SetAt with UserAccount.
- Support accounts without PasswordCredential.
- Enforce appropriate persistence concurrency controls.

### Security

- Protect raw passwords and encoded hashes from accidental logging.
- Avoid exposing credential values in API responses.
- Implement account enumeration mitigations.
- Implement authentication throttling and abuse protection.
- Protect secrets and cryptographic configuration.

## 6. Security Decisions Pending

The Application and Infrastructure implementation must define:

- Password hashing algorithm and parameters.
- Password strength and breach-check policy.
- Password reset and recovery flow.
- Session revocation behavior after password changes.
- Password hash upgrade strategy.
- Authentication attempt throttling.
- Concurrent credential replacement behavior.
- Reauthentication requirements for sensitive operations.

## 7. Testing Strategy

### Domain Unit Tests — Implemented

- PasswordCredential construction and equality.
- Initial password establishment.
- Password replacement.
- Account state restrictions.
- Credential immutability.
- Regression tests for account lifecycle.

### Application Unit Tests — Pending

- Password verification.
- Authorization before credential changes.
- Rejection of incorrect passwords.
- Account enumeration protection.
- Session issuance after successful authentication.
- Credential upgrade behavior.
- Validation of unsuccessful authentication results.

### Integration Tests — Pending

- EF Core credential persistence.
- Actual password hashing and verification.
- Password changes under concurrent requests.
- Session invalidation policy.
- Successful password authentication through the API.
- Rejection of unauthorized password changes.

## 8. Implementation Status

| Component | Status |
|---|---|
| PasswordCredential Value Object | Implemented |
| UserAccount Password Lifecycle | Implemented |
| Domain Unit Tests | Implemented; execution verification required |
| Password Login Application | In Progress |
| SetInitialPassword Application Use Case | Pending |
| ChangePassword Application Use Case | Pending |
| Password Hasher Infrastructure | Pending |
| EF Core Credential Mapping | Pending |
| Password Login Integration Tests | Pending |
| Password Recovery | Pending |

## 9. Related Specifications

- ID-001: User Account Lifecycle
- ID-003: Authentication Session
- ID-004: Refresh Token Rotation
- ID-006: Password Login