# Nexora Engineering Constitution

**Version:** 1.0.0  
**Status:** Initial architecture baseline

This constitution defines the principles that every feature, refactoring, and architectural change in Nexora must respect. It is normative: implementation plans and code reviews must identify any affected principle.

## 1. Product and Architecture Principles

### 1.1 Modular Monolith by default

Nexora is developed as a Modular Monolith. The modules are independently organized business capabilities inside one application and are currently hosted by `Nexora.Api`.

- Do not introduce independently deployable services, network boundaries, or distributed infrastructure without an explicit architectural decision.
- A module must have a clear responsibility and own its internal implementation.
- A modular monolith is not permission for unrestricted references between modules.

### 1.2 Clean Architecture within each module

Each module uses the following dependency direction:

- `Domain` has no project reference to another Nexora layer or module.
- `Application` references its own `Domain` only.
- `Infrastructure` references its own `Application` and `Domain`.
- `Nexora.Api` references the `Application` and `Infrastructure` projects of each module as the composition root.

Source-code dependencies point inward. Runtime control flow may cross these boundaries through interfaces and injected implementations.

### 1.3 Domain independence

The Domain layer contains business concepts and rules. It must not depend on:

- ASP.NET Core or HTTP concerns;
- Entity Framework Core or database providers;
- Infrastructure implementations;
- API request/response models;
- another module's internal types.

Do not move business rules into controllers, persistence configurations, or infrastructure services merely for convenience.

### 1.4 Application owns required abstractions

Application contains use cases and the abstractions (ports) those use cases need from external systems, such as persistence, messaging, time, or email capabilities.

Infrastructure implements those abstractions. Application must not reference Infrastructure or instantiate infrastructure implementations.

Do not create an interface for every class automatically. Introduce an abstraction when it protects an architectural boundary, supports a meaningful substitution, or represents a required port.

### 1.5 Infrastructure contains technical details

Infrastructure contains implementations of outbound ports and technology-specific concerns, including persistence, external service clients, and framework integrations.

Infrastructure must not own business policy that belongs in Domain or Application.

### 1.6 API is the composition root and inbound delivery boundary

`Nexora.Api` is responsible for HTTP delivery concerns and application composition:

- map HTTP requests to Application inputs;
- map Application results to HTTP responses;
- register Application and Infrastructure services;
- configure middleware and host-level concerns.

The API must not implement business rules or access module persistence directly. It must not reference module Domain projects directly under the baseline dependency policy.

## 2. Module Boundary Principles

### 2.1 No direct module-to-module project references

A production project in one module must not directly reference a Domain, Application, or Infrastructure project belonging to another module.

Cross-module collaboration requires an explicit public contract and a documented design. The concrete mechanism (for example, an application-level contract, an integration event, or an orchestrator) must be selected for the use case and recorded when it changes module boundaries.

### 2.2 Module-owned data

Each module owns the persistence model and data access for its business capability. Another module must not bypass the owning module by directly using its DbContext, repository implementation, or tables.

A shared physical database does not remove logical data ownership.

### 2.3 No premature Shared Kernel

Do not create a generic `Common`, `Shared`, or `Kernel` project merely to avoid project references. A shared abstraction must have stable semantics, genuine cross-module ownership, and an approved decision explaining why it is shared.

## 3. Ports and Adapters Principles

- HTTP endpoints and message consumers are inbound (driving) adapters.
- Application use cases are the entry points into the application core. An explicit inbound port interface may be used when it provides a useful boundary; it is not mandatory for every handler.
- Interfaces required by Application for external capabilities are outbound (driven) ports owned by Application.
- Infrastructure implementations are outbound (driven) adapters.
- The core must not depend on a specific delivery mechanism or external technology.

## 4. SDD Principles

For each meaningful feature or behavior change, maintain traceability through:

1. Specification: what problem and behavior are required?
2. Technical plan: how will the change fit the architecture?
3. Tasks: what implementation and test work is required?
4. Verification: what evidence proves the acceptance criteria and architecture rules are satisfied?

Use a lightweight version for small, low-risk changes. Use the complete workflow for new capabilities, cross-module changes, persistence changes, security-sensitive changes, or architectural changes.

Any change to an accepted architecture constraint requires an ADR or an update to an existing ADR before implementation is considered complete.

## 5. Quality and Testing Principles

- Domain rules must be testable without a database or web host.
- Application use cases must be testable with test doubles for outbound ports.
- Infrastructure behavior must have integration tests where provider behavior matters.
- API behavior must be covered by endpoint or integration tests where applicable.
- Architecture rules must be validated by automated architecture tests when the test infrastructure is introduced.
- A change is not complete solely because it compiles; relevant tests and verification steps must pass.
- Do not claim a build or test passed without observing its result.

## 6. Change and Amendment Rules

A change to this constitution must:

1. state the problem with the current rule;
2. describe the proposed rule and its consequences;
3. update affected architecture documentation and ADRs;
4. identify migration work for existing code;
5. be reviewed as an explicit architecture change.

When a feature conflicts with this constitution, stop and resolve the conflict in the specification or an ADR rather than silently violating the rule.
