# Nexora SDD and Architecture Baseline

This package adds a lightweight Spec-Driven Development (SDD) workflow and records the intended architecture of Nexora.

## Included

- `.specify/memory/constitution.md`: project-wide engineering principles and architecture constraints.
- `.specify/templates/`: reusable feature specification, technical plan, task, and verification templates.
- `docs/architecture/`: architecture overview, project structure, module boundaries, and dependency rules.
- `docs/architecture/decisions/`: Architecture Decision Records (ADRs).
- `docs/sdd/workflow.md`: the expected SDD lifecycle.
- `specs/README.md`: where feature-specific specifications are stored.

## Installation

Copy the contents of this package into the root of the Nexora repository, alongside `Nexora.slnx`, `src/`, and `tests/`.

The package documents the intended reference graph. It does not modify `.csproj` files, install NuGet packages, or claim that project references have already been applied. Verify the actual references and build separately.

## Important

This is an SDD documentation baseline. It does not install the Spec Kit CLI or any other command-line tooling. The templates can be used manually or integrated with a future SDD toolchain.
