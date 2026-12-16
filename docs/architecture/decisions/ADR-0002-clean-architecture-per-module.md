# ADR-0002: Apply Clean Architecture Dependency Rules Within Each Module

- **Status:** Accepted
- **Decision type:** Internal module architecture

## Context

Each Nexora module has Domain, Application, and Infrastructure projects. Without explicit dependency rules, technical details can leak into business logic and modules can become difficult to test or change independently.

## Decision

Each module follows these compile-time dependencies:

- Application -> its own Domain.
- Infrastructure -> its own Application and Domain.
- Domain -> no other Nexora project.

`Nexora.Api` is the composition root and references each module's Application and Infrastructure projects. It does not reference module Domain projects directly under this baseline.

Application owns the abstractions required by its use cases. Infrastructure implements those abstractions. Dependency injection supplies implementations at runtime.

## Ports and Adapters

The module's Application layer acts as the application core. HTTP endpoints are inbound adapters. Infrastructure implementations such as EF Core repositories and external service clients are outbound adapters. Application defines outbound ports where it needs external capabilities.

An explicit interface for every use case is not mandatory. Add inbound ports where they provide a useful public boundary or decoupling benefit.

## Consequences

- Domain and Application remain independent of persistence providers and HTTP delivery details.
- Infrastructure can be replaced or tested without changing business rules, provided the contracts remain stable.
- The API has an explicit composition responsibility.
- The project-reference graph must be verified and later enforced by architecture tests.

## Rejected Alternative

Application -> Infrastructure was rejected because it reverses the intended dependency direction and couples use cases to technical implementations.

## Review Trigger

Revisit this decision if module responsibilities or the dependency graph need to change. Such a change requires an explicit ADR update and migration plan.
