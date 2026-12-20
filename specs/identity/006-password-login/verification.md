# ID-006: Password Login — Verification

**Status:** Pending Dedicated Application Tests

## 1. Verification Scope

Project: Nexora.Identity.Tests

Target Use Case: LoginWithPasswordHandler

## 2. Unit Test Scenarios

| Scenario | Expected Result |
|---|---|
| Account not found | Rejected |
| Incorrect password | Rejected |
| Account pending verification | Rejected |
| Account disabled | Rejected |
| Active account without password | Rejected |
| Valid password and Active account | Authenticated |
| VerifiedNeedsRehash | Authentication succeeds; upgrade is handled according to the agreed policy |
| Invalid credentials | Session issuer is not called |
| Session persistence fails | Credentials are not returned |
| Token generation fails | Credentials are not returned |
| Missing account | Password verification follows the anti-enumeration policy |
| Successful authentication | A session is created for the correct user |

## 3. Unit Test Dependencies

Use test doubles for:

- IUserAccountRepository
- IPasswordHasher
- Shared session issuance dependency

Test doubles must not require a live database or a real JWT signing key.

## 4. Integration Test Requirements

- Persist and reload an AuthenticationSession.
- Verify password hashing against the production implementation.
- Confirm successful Login with correct credentials.
- Confirm rejection of incorrect credentials.
- Confirm safe behavior under concurrent account disablement.
- Verify no session token is returned after failed persistence.
- Verify dependency injection and API integration.

## 5. Commands

Build:

`dotnet build .\Nexora.slnx`

Identity tests:

`dotnet test .\tests\Modules\Identity\Nexora.Identity.Tests\Nexora.Identity.Tests.csproj`

Full solution tests:

`dotnet test .\Nexora.slnx`

## 6. Execution Results

- Build: Pending confirmation for the latest implementation.
- Login Application Unit Tests: Pending implementation.
- Integration Tests: Pending implementation.

Record actual test results only after execution.

## 7. Completion Criteria

ID-006 is complete only when:

- The Use Case is tested.
- All authentication outcomes are correctly handled.
- Duplicate session issuance logic has been consolidated.
- Infrastructure contracts have working implementations.
- Authentication security requirements are enforced.
- Integration verification succeeds.