# ID-005: Password Credentials — Technical Plan

## 1. Architecture

Architecture: Modular Monolith / Clean Architecture

Module: Identity

Domain Project: Nexora.Identity.Domain

Application Project: Nexora.Identity.Application

Infrastructure Project: Nexora.Identity.Infrastructure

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

### Establish Initial Password

- Identify the account through a trusted registration or authenticated account workflow.
- Authorize password establishment.
- Enforce password security policy.
- Hash the raw password securely.
- Invoke UserAccount.SetInitialPassword.
- Persist the aggregate.

### Change Password

- Authenticate the current user.
- Require recent reauthentication or another approved authorization proof.
- Verify the current password or an authorized recovery challenge.
- Enforce password policy.
- Hash the new password securely.
- Invoke UserAccount.ChangePassword.
- Persist the aggregate.
- Apply the defined session-revocation policy.

### Password Login

- Receive account credentials.
- Resolve the account without exposing account existence to clients.
- Verify the account is eligible for password login.
- Verify the supplied password using the configured Password Hasher.
- Apply authentication abuse controls.
- Establish an AuthenticationSession only after successful verification.

## 5. Infrastructure Responsibilities

- Implement secure password hashing and verification.
- Support password hash algorithm/version evolution.
- Map PasswordCredential using EF Core as an owned or complex value.
- Persist EncodedHash and SetAt with UserAccount.
- Protect credential values from accidental logging.
- Enforce persistence concurrency requirements.

## 6. Security Decisions Pending

The Application and Infrastructure implementation must define:

- Password hashing algorithm and parameters.
- Password strength and breach-check policy.
- Password reset and recovery flow.
- Session revocation behavior after password changes.
- Password hash upgrade strategy.
- Authentication attempt throttling.

## 7. Testing Strategy

Domain Unit Tests:

- PasswordCredential construction and equality.
- Initial password establishment.
- Password replacement.
- Account state restrictions.
- Credential immutability.
- Regression tests for account lifecycle.

Application Tests:

- Password verification.
- Authorization before credential changes.
- Rejection of incorrect passwords.
- Account enumeration protection.
- Session issuance after successful authentication.

Integration Tests:

- EF Core credential persistence.
- Actual password hashing and verification.
- Password changes under concurrent requests.
- Session invalidation policy.

## 8. Implementation Status

Domain: Implemented

Application: Pending

Infrastructure: Pending

Integration Verification: Pending