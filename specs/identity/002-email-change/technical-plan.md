
# ID-002: Technical Plan

## Architecture

Architecture: Modular Monolith / Clean Architecture
Module: Identity

### Domain

Aggregate Root:
- UserAccount

Child Entity:
- EmailChangeRequest

Enum:
- EmailChangeStatus

Public Aggregate Operations:
- RequestEmailChange
- CancelEmailChange
- ApplyVerifiedEmailChange

Internal Child Operations:
- Cancel
- Confirm

## Application Responsibilities

RequestEmailChange Use Case:
1. Authenticate the requesting user.
2. Require recent reauthentication.
3. Validate and normalize the proposed email.
4. Check email availability.
5. Load UserAccount.
6. Create the pending request.
7. Persist the aggregate safely.
8. Issue a verification challenge for the new email.
9. Notify the old email.

VerifyEmailChange Use Case:
1. Authenticate and authorize the request.
2. Load the current pending request.
3. Validate the challenge against user and request IDs.
4. Reject expired, invalid and reused challenges.
5. Recheck email uniqueness.
6. ApplyVerifiedEmailChange.
7. Atomically consume the challenge and persist the change.

CancelEmailChange Use Case:
1. Authenticate the user.
2. Load UserAccount.
3. Cancel the matching pending request.
4. Persist the aggregate.

## Infrastructure Responsibilities

- EF Core persistence
- Database transaction coordination
- Optimistic concurrency or equivalent protection
- Unique normalized email constraint
- Secure challenge storage and validation
- Email notification delivery
- Security audit logging

## Consistency Requirements

- Only one current pending request per account.
- Applying an email change must not leave a reusable challenge.
- Concurrent requests must not violate aggregate invariants.
- Detached cancelled requests must not be relied on
  as durable history without explicit persistence.
- Historical operations must be recorded separately
  when required by audit policies.

## Dependencies

Identity.Application -> Identity.Domain

Identity.Infrastructure -> Identity.Application
Identity.Infrastructure -> Identity.Domain

Identity.Domain must not depend on Infrastructure.

## Current Limitations

Domain unit tests do not prove OTP security,
database uniqueness or transaction correctness.
These require Application and Integration tests.
