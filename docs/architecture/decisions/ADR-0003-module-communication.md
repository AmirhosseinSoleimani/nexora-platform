# ADR-0003: Protect Module Boundaries and Govern Cross-Module Communication

- **Status:** Accepted
- **Decision type:** Module integration

## Context

Catalog, Identity, Organization, and Ticket are modules in one deployable application. Direct project references between modules would allow internal models and persistence details to leak across boundaries.

## Decision

Production projects in one module must not directly reference another module's Domain, Application, or Infrastructure project by default.

When a use case requires cross-module collaboration, the design must expose the minimum public contract needed without exposing the owning module's internal Domain or Infrastructure types. The technical plan must select and document the interaction mechanism and its consistency and failure semantics.

The mechanism may be synchronous or event-driven depending on the use case. This ADR does not mandate one mechanism for all cross-module communication.

## Consequences

- Module internals remain changeable without forcing unrelated modules to compile against them.
- Cross-module dependencies become explicit design decisions.
- Some integration contracts or orchestration components may be needed when real use cases require them.
- A generic shared project must not be created before a concrete shared contract is identified.

## Rejected Alternative

Direct references between module projects were rejected as the default because they weaken module ownership and create compile-time coupling.

## Review Trigger

Revisit this decision when the first concrete cross-module use case is designed, especially if it requires a new public contract, event mechanism, or shared abstraction.
