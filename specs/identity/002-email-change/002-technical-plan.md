# ID-002: Technical Plan

## Architecture

UserAccount: Aggregate Root
EmailChangeRequest: Child Entity

## Domain Responsibilities

- Validate email-change state transitions.
- Maintain only the current pending request.
- Cancel the old request when replacing it.
- Apply verified email changes atomically.

## Application Responsibilities

- Authorize the current user.
- Require recent reauthentication.
- Create and validate verification challenges.
- Check email uniqueness.
- Coordinate persistence and notifications.

## Infrastructure Responsibilities

- Persist aggregate changes.
- Enforce normalized email uniqueness.
- Protect against concurrent aggregate updates.
- Send verification and security notifications.

## Testing

- Domain unit tests for every state transition.
- Application tests for challenge validation.
- Integration tests for uniqueness and concurrency.

## Project References

Identity.Application -> Identity.Domain

Identity.Infrastructure -> Identity.Application
Identity.Infrastructure -> Identity.Domain

Identity.Domain has no infrastructure dependencies.