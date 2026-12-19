# ID-005: Password Credentials — Verification

## 1. Test Project

Nexora.Identity.Tests

## 2. Test Classes

- Domain/Accounts/PasswordCredentialTests.cs
- Domain/Accounts/UserAccountPasswordTests.cs

## 3. Domain Test Coverage

### PasswordCredential

- Constructor stores credential values.
- Blank hashes are rejected.
- Default timestamps are rejected.
- Timestamp values are normalized to UTC.
- Equal values produce equal Value Objects.
- Different hashes produce different Value Objects.
- Different timestamps produce different Value Objects.
- ToString does not expose the encoded hash.

### UserAccount Password Lifecycle

- New accounts have no password credential.
- Pending accounts can establish initial passwords.
- Active OTP-only accounts can establish initial passwords.
- Disabled accounts cannot establish initial passwords.
- Existing credentials cannot be overwritten through SetInitialPassword.
- Blank hashes and invalid timestamps are rejected.
- Password login requires an Active account with a credential.
- Disabling an account prevents password login.
- Reactivation preserves credentials.
- Changing a password replaces its Value Object.
- The previous Value Object remains unchanged.
- Accounts without passwords cannot execute ChangePassword.
- Pending and Disabled accounts cannot change passwords.
- Invalid credential replacements preserve the current credential.
- Password changes preserve account identity and email verification.
- Email changes preserve the password credential.

## 4. Execution Command

dotnet test tests/Modules/Identity/Nexora.Identity.Tests/Nexora.Identity.Tests.csproj

## 5. Verification Status

Domain Unit Tests: Pending confirmation of latest local run

Application Tests: Not Implemented

Integration Tests: Not Implemented

## 6. Future Verification

- Correct password authentication.
- Incorrect password rejection.
- Password hashing and verification using the production algorithm.
- Credential persistence across database reloads.
- Password recovery authorization.
- Session handling after password changes.
- Concurrent credential modifications.