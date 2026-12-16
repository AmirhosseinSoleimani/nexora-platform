# ADR-0001: Adopt Modular Monolith as the System Architecture

- **Status:** Accepted
- **Decision type:** System architecture

## Context

Nexora needs clear business-module boundaries without introducing the operational and distributed-systems complexity of independently deployed services at the current stage.

## Decision

Nexora will be developed as a Modular Monolith. `Nexora.Api` is the host for the Catalog, Identity, Organization, and Ticket modules. The modules are separate logical units in the same solution and deployment.

## Consequences

### Positive

- One application is simpler to develop, test, deploy, and operate than multiple services.
- Module ownership can be established before considering service extraction.
- In-process communication avoids unnecessary network and distributed-transaction complexity.

### Constraints

- Module boundaries must be enforced in code; folders alone do not provide isolation.
- Direct references to another module's internal projects are prohibited by default.
- Modules must own their business rules and persistence abstractions.

### Trade-offs

- Modules share a deployment lifecycle and runtime resources.
- A defect or deployment issue in the host can affect the whole application.
- Future extraction into services may require explicit contract and data-boundary work.

## Rejected Alternatives

- **Microservices from the beginning:** rejected because independent deployment and distributed operation are not currently required by the established project scope.
- **Unstructured monolith:** rejected because it does not provide enforceable module ownership.

## Review Trigger

Revisit this decision when independent scaling, deployment, team ownership, or fault isolation becomes a demonstrated requirement.
