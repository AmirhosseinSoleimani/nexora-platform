# Technical Plan: <Feature Name>

- **Related specification:** `spec.md`
- **Owner module:** <Module>
- **Status:** Draft | In Review | Approved

## 1. Architecture Fit

Explain how the change fits the Modular Monolith, module boundaries, and Clean Architecture dependency rules.

## 2. Affected Modules and Projects

| Module | Project/layer | Change | Reason |
|---|---|---|---|
| <Module> | <Domain/Application/Infrastructure/API> | <Add/Modify> | <Reason> |

## 3. Domain Design

Describe entities, value objects, domain services, events, invariants, and ownership. State explicitly if the Domain layer does not change.

## 4. Application Design

Describe use cases, inputs/outputs, orchestration, and outbound ports required by the use cases.

## 5. Ports and Adapters

| Port | Direction | Owner | Adapter | Purpose |
|---|---|---|---|---|
| <Contract> | Inbound/Outbound | <Layer> | <Adapter> | <Purpose> |

Do not introduce an interface without a clear boundary or substitution reason.

## 6. API Contract

Describe endpoints, request/response models, status codes, validation, authorization, and compatibility.

## 7. Persistence and Data Changes

Describe DbContext/configuration/repository changes, constraints, indexes, transactions, migrations, and rollback considerations.

## 8. Cross-Module Interaction

Identify the source and owning modules, public contracts, interaction style, consistency, failure behavior, and any ADR required. No direct references to another module's internal projects are allowed by default.

## 9. Project Reference Changes

List exact proposed `.csproj` references. If none, state "No project-reference changes". Any exception requires an ADR.

## 10. Security, Privacy, and Observability

Describe authorization, sensitive data handling, audit/logging, and operational signals where relevant.

## 11. Testing Strategy

List Domain unit tests, Application tests, Infrastructure integration tests, API tests, and architecture checks as applicable.

## 12. Alternatives and Trade-offs

Describe material alternatives considered and why the chosen design is appropriate.

## 13. Risks and Rollout

Describe compatibility, migration, deployment, rollback, and data risks.
