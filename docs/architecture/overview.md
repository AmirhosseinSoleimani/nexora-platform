# Nexora Architecture Overview

**Status:** Initial architecture baseline

## 1. Architectural Style

Nexora uses a **Modular Monolith** at the system level and **Clean Architecture dependency rules** inside each module. Ports and Adapters (Hexagonal Architecture) is used as a way to define the boundaries between each module's application core and external delivery or infrastructure mechanisms.

These concepts operate at different levels and are complementary:

- Modular Monolith describes how the overall application is divided and deployed.
- Clean Architecture describes the direction of source-code dependencies.
- Ports and Adapters describes how the application core communicates with external actors and technologies.
- SOLID provides design principles for the classes and abstractions inside those boundaries.
- SDD defines the workflow used to specify, plan, implement, and verify changes.

## 2. System Shape

The current solution contains one host project and four business modules:

```text
Nexora.slnx
|
+-- src/
|   +-- Nexora.Api/
|   +-- Modules/
|       +-- Catalog/
|       |   +-- Nexora.Catalog.Domain/
|       |   +-- Nexora.Catalog.Application/
|       |   +-- Nexora.Catalog.Infrastructure/
|       +-- Identity/
|       |   +-- Nexora.Identity.Domain/
|       |   +-- Nexora.Identity.Application/
|       |   +-- Nexora.Identity.Infrastructure/
|       +-- Organization/
|       |   +-- Nexora.Organization.Domain/
|       |   +-- Nexora.Organization.Application/
|       |   +-- Nexora.Organization.Infrastructure/
|       +-- Ticket/
|           +-- Nexora.Ticket.Domain/
|           +-- Nexora.Ticket.Application/
|           +-- Nexora.Ticket.Infrastructure/
|
+-- tests/
+-- .specify/
+-- docs/
+-- specs/
```

The exact test project names and test-layer organization are not established by this baseline. They must be documented when the test projects are created or inspected.

## 3. Module Internal Architecture

Each module follows the same logical responsibilities:

- **Domain:** entities, value objects, domain services, domain events, and business invariants.
- **Application:** use cases, application workflows, input/output models, and outbound ports required by use cases.
- **Infrastructure:** persistence implementations, external service adapters, framework-specific integrations, and dependency registration.
- **API:** inbound HTTP adapters and the application composition root. API is outside the individual module layers.

The three projects do not imply that every module must contain every possible pattern. Add abstractions and patterns only when they solve a real boundary or domain problem.

## 4. Dependency Rule

The permitted compile-time dependency direction is inward:

```text
Nexora.Api
  -> each module's Application and Infrastructure

Module.Infrastructure
  -> same module's Application and Domain

Module.Application
  -> same module's Domain

Module.Domain
  -> no other Nexora project
```

See [Dependency Rules](dependency-rules.md) for the complete matrix and prohibited references.

## 5. Runtime Composition

`Nexora.Api` is the composition root. It invokes module registration methods exposed by Application and Infrastructure projects. Infrastructure implementations are registered against Application-owned ports through dependency injection.

The Application layer depends on abstractions at compile time. At runtime, the dependency injection container supplies the Infrastructure implementation. This distinction between compile-time dependency direction and runtime control flow is intentional.

## 6. Module Communication

Modules are isolated by default. Direct references to another module's internal projects are prohibited. A feature that requires cross-module collaboration must define the required public contract and ownership in its technical plan. The chosen mechanism must not expose another module's Domain or Infrastructure internals.

The exact synchronous/asynchronous integration mechanism is intentionally not prescribed globally; choose it based on the use case and record material decisions.

## 7. Deployment Boundary

The current target is one ASP.NET Core host and one deployable application. The internal modules are not independently deployable services. Introducing separate deployments or network communication requires a new ADR and an explicit migration plan.

## 8. Technology Independence

Domain and Application should remain independent of database providers and delivery frameworks wherever practical. Technology-specific code belongs in Infrastructure or the API host. The architecture must make replacement and testing of external mechanisms possible without rewriting business rules.
