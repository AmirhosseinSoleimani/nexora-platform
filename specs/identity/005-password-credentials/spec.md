# ID-005: Password Credentials

**Status:** Domain Implemented; Password Login Application In Progress; Infrastructure Pending  
**Module:** Identity  
**Aggregate Root:** UserAccount  
**Value Object:** PasswordCredential

## 1. Business Context

Nexora supports password-based and email OTP-based authentication.

A UserAccount may exist without a password credential.

Users who authenticate through OTP may subsequently configure a password.

Each account may have at most one current password credential.

## 2. Domain Model

PasswordCredential is an immutable Value Object owned by UserAccount.

Properties:

- EncodedHash: The encoded output of a secure password hashing algorithm.
- SetAt: The UTC timestamp at which the credential was established.

PasswordCredential has no independent identity or lifecycle.

## 3. Business Rules

- ID-PC-001: A newly created account has no password credential.
- ID-PC-002: PasswordCredential is optional.
- ID-PC-003: UserAccount owns the current PasswordCredential.
- ID-PC-004: Password credentials must contain a nonblank encoded hash.
- ID-PC-005: PasswordSetAt must be a valid timestamp.
- ID-PC-006: Credential timestamps are normalized to UTC.
- ID-PC-007: PendingVerification accounts may establish an initial password.
- ID-PC-008: Active accounts without a password may establish an initial password.
- ID-PC-009: Disabled accounts cannot establish an initial password.
- ID-PC-010: An initial password cannot replace an existing credential.
- ID-PC-011: Only Active accounts with an existing password may change it.
- ID-PC-012: A credential change replaces the current Value Object.
- ID-PC-013: A credential change must not mutate the previous Value Object.
- ID-PC-014: The new credential timestamp cannot precede the previous SetAt.
- ID-PC-015: Reusing the exact same encoded hash is rejected.
- ID-PC-016: Password login eligibility requires an Active account with a password credential.
- ID-PC-017: Disabling an account preserves its password credential but prevents password login.
- ID-PC-018: Reactivation preserves the current credential.
- ID-PC-019: Changing an account email does not change its password credential.

## 4. Credential Lifecycle

No Credential → SetInitialPassword → Credential Available

Credential Available → ChangePassword → Credential Replaced

The account retains only the current credential in its Domain model.

## 5. Security Requirements

- Raw passwords must never be persisted.
- Password hashing and verification must use an appropriate password hashing algorithm.
- PasswordCredential must not implement cryptographic algorithms.
- Password verification must occur before an authorized password change.
- Setting the first password requires an authorized registration or account-security workflow.
- Encoded hashes must not be exposed in API responses or application logs.
- Password login must require successful account and credential validation.
- Comparing encoded hashes is not equivalent to comparing raw passwords.
- Authentication attempts must be protected by rate limiting and abuse controls.

## 6. Aggregate Boundary

UserAccount is the Aggregate Root.

PasswordCredential is an immutable Value Object.

All credential changes must be performed through UserAccount.

PasswordCredential must not have an independent repository.

## 7. Implementation Status

### Domain — Implemented

- PasswordCredential Value Object.
- Optional credential ownership in UserAccount.
- Initial password establishment.
- Password credential replacement.
- Password login eligibility rules.
- Domain unit tests.

### Application — In Progress

Password Login:

- LoginWithPasswordCommand introduced.
- LoginWithPasswordHandler introduced.
- LoginWithPasswordResult introduced.
- Password verification abstraction introduced.
- Account lookup contract extended.
- Session issuance orchestration introduced.

The implementation still requires dedicated unit tests, shared session issuance review, and complete security verification.

Password Management:

- SetInitialPassword Use Case: Pending.
- ChangePassword Use Case: Pending.
- Authorization and credential verification: Pending.
- Password hash upgrade handling: Pending.

### Infrastructure — Pending

- Production password hashing and verification.
- EF Core PasswordCredential mapping.
- Password credential persistence integration.
- Authentication security controls.

## 8. Out of Scope

The following capabilities are outside the scope of the ID-005 Domain implementation:

- Password hashing implementation.
- Password verification implementation.
- Password Login Use Case implementation, tracked by ID-006.
- Password reset and account recovery.
- Credential persistence mapping.
- Session revocation after password changes.
- Authentication rate limiting.

## 9. Related Specifications

- ID-001: User Account Lifecycle
- ID-003: Authentication Session
- ID-004: Refresh Token Rotation
- ID-006: Password Login