
# ID-003: Technical Plan

## Architecture

Modular Monolith
Clean Architecture
Identity Module

## Domain

Aggregate Root:
AuthenticationSession

Properties:
- Id
- UserAccountId
- CreatedAt
- ExpiresAt
- RevokedAt

Behaviors:
- IsActiveAt(DateTimeOffset now)
- Revoke(DateTimeOffset now)

## Time Management

Time is supplied to Domain by Application.

Application should use TimeProvider.

Domain must not depend on ASP.NET Core,
Entity Framework Core or database implementations.

ExpiresAt is calculated using CreatedAt and Lifetime.

## Application Responsibilities

Planned Use Cases:

- CreateAuthenticationSession
- Logout
- LogoutAllSessions
- GetActiveSessions
- RevokeAuthenticationSession

Application must verify the owning account
and coordinate persistence.

## Infrastructure Responsibilities

- Session persistence
- Database mappings
- Transaction coordination
- Concurrency protection

## Aggregate Consistency

UserAccount and AuthenticationSession are
independent aggregates.

Disabling an account must prevent continued
authenticated access.

Revoking database sessions alone does not
automatically invalidate previously issued
self-contained access tokens.

## Dependencies

Identity.Application -> Identity.Domain

Identity.Infrastructure -> Identity.Application
Identity.Infrastructure -> Identity.Domain
