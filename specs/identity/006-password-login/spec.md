# ID-006: Password Login

**Status:** Application Implementation In Progress  
**Module:** Identity  
**Primary Use Case:** LoginWithPassword  
**Related Specifications:** ID-001, ID-003, ID-004, ID-005

## 1. Business Goal

A registered user must be able to authenticate using an email address and password.

Successful authentication establishes an independent AuthenticationSession.

Invalid credentials must not create a session.

## 2. Inputs

- Email
- Password

The raw password must not be persisted or logged.

Email lookup must follow a consistent normalization policy.

Password must be verified without trimming or modifying the supplied value.

## 3. Outputs

The Use Case returns one of:

- Rejected
- Authenticated(SessionCredentials)

Rejected does not expose whether the email address exists, the password is incorrect, or the account is inactive.

Authenticated contains credentials issued for the newly established session.

## 4. Business Rules

- ID-PL-001: The system must resolve the account by email.
- ID-PL-002: Only an Active account with a PasswordCredential is eligible for password login.
- ID-PL-003: Supplied passwords must be checked using a password verification abstraction.
- ID-PL-004: Invalid credentials must not create an AuthenticationSession.
- ID-PL-005: Missing accounts and accounts without passwords must not cause observable account-enumeration differences where practicable.
- ID-PL-006: Verified and VerifiedNeedsRehash are successful password-verification outcomes.
- ID-PL-007: VerifiedNeedsRehash requires a separate credential-upgrade workflow.
- ID-PL-008: Session issuance must occur only after successful authentication.
- ID-PL-009: Credentials must not be returned before successful session persistence.
- ID-PL-010: Authentication failures must produce generic client-facing responses.
- ID-PL-011: Raw passwords, refresh tokens and sensitive credential contents must not be logged.
- ID-PL-012: Password login must be protected by rate limiting and abuse controls.
- ID-PL-013: Account disablement and session revocation must be enforced during subsequent authorization according to the session security policy.

## 5. Main Workflow

1. Receive email and password.
2. Resolve UserAccount by normalized email.
3. Read the current PasswordCredential, if present.
4. Verify the supplied password.
5. Check whether the account is eligible for password login.
6. Return Rejected when authentication fails.
7. Create an AuthenticationSession after successful verification.
8. Issue access and refresh credentials.
9. Persist the session.
10. Return Authenticated with SessionCredentials.

## 6. Failure Scenarios

- Account not found.
- Password credential not configured.
- Account pending verification.
- Account disabled.
- Incorrect password.
- Session or token generation failure.
- Session persistence failure.

Expected behavior: authentication failures return Rejected without sensitive detail. Infrastructure failures must not be misrepresented as incorrect passwords.

## 7. Security Requirements

- Secure password hashing and verification.
- No plaintext password persistence.
- Generic authentication rejection.
- No exposure of password hashes.
- No session creation before verification.
- No credential delivery before persistence.
- Throttling and monitoring of failed authentication attempts.
- Safe handling of credential rehash upgrades.
- Concurrency protection for session persistence.

## 8. Out of Scope

- Email OTP Login.
- Password recovery.
- Two-factor authentication.
- HTTP endpoint implementation.
- Database mappings.
- Implementation of cryptographic algorithms.

## 9. Acceptance Criteria

- Valid credentials for an Active account produce an authenticated result.
- Unknown emails produce a rejected result.
- Incorrect passwords produce a rejected result.
- Inactive accounts cannot authenticate.
- Accounts without passwords cannot authenticate with passwords.
- Session issuance is not called after failed authentication.
- Successful sessions are persisted before credentials are returned.
- Sensitive information is not exposed through result formatting.