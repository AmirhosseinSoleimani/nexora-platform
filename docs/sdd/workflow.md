# Nexora Spec-Driven Development Workflow

## 1. Purpose

SDD makes the intended behavior, architecture, implementation tasks, and verification evidence explicit before a change is considered complete. It is a working process, not a requirement to create large documents for trivial edits.

## 2. Artifact Location

Store each feature or substantial change under:

```text
specs/<feature-or-change-name>/
  spec.md
  plan.md
  tasks.md
  verification.md
```

Use the templates in `.specify/templates/`.

## 3. Workflow

### Step 1: Specify

Create `spec.md` describing the problem, users or actors, desired behavior, business rules, constraints, non-goals, and testable acceptance criteria.

The specification describes **what** the system must do, not the detailed code structure.

### Step 2: Plan

Create `plan.md` describing how the feature fits the current architecture. Identify the owning module, affected layers, API contracts, domain changes, persistence changes, ports and adapters, cross-module interactions, risks, and test strategy.

Any proposed project-reference change or architecture exception must be called out explicitly and supported by an ADR.

### Step 3: Break Down Tasks

Create `tasks.md` with small, ordered, verifiable tasks. Every task should trace to one or more specification requirements or technical-plan decisions.

Separate implementation, tests, documentation, and migration work where that improves reviewability.

### Step 4: Implement

Implement only the approved scope. Keep changes within the identified module and layers. If implementation reveals a requirement or architecture mismatch, update the specification or plan before silently expanding scope.

### Step 5: Verify

Create or update `verification.md` with evidence for each acceptance criterion. Record commands and actual outcomes; do not mark a check as passed without running it.

At minimum, consider:

- solution build;
- relevant unit and integration tests;
- API contract tests where applicable;
- dependency-rule compliance;
- database migration validation where applicable;
- security and authorization checks where applicable;
- documentation and ADR updates.

## 4. Required Depth by Change Type

| Change type | Minimum artifacts |
|---|---|
| Small isolated bug fix | concise problem/acceptance note and verification evidence |
| New use case or API capability | spec, plan, tasks, verification |
| Domain or persistence change | spec, plan, tasks, verification, migration considerations |
| Cross-module change | full SDD artifacts and explicit module-boundary design |
| Architecture or dependency change | full SDD artifacts plus ADR and migration plan |
| Security-sensitive change | full SDD artifacts plus threat/authorization considerations and security verification |

## 5. Completion Criteria

A change is complete only when:

- acceptance criteria are addressed;
- implementation matches the approved plan or deviations are documented;
- relevant tests and verification steps have actual recorded results;
- prohibited project dependencies have not been introduced;
- required documentation and ADRs are updated.

## 6. Change Traceability

Use stable identifiers such as `FR-01`, `AC-01`, and `TASK-01`. Tasks and verification results should refer back to these identifiers so reviewers can trace a requirement from specification to implementation and evidence.
