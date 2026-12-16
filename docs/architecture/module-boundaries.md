# Module Boundaries

## 1. Modules

Nexora currently contains four modules:

- **Catalog**
- **Identity**
- **Organization**
- **Ticket**

Each module owns its Domain, Application, and Infrastructure projects. The module name indicates its broad business capability, but this document does not invent detailed business rules or aggregate boundaries that have not yet been specified.

The exact scope of a capability, its aggregates, invariants, and public contracts must be established in the relevant feature specification and technical plan.

## 2. Ownership Rules

Each module is the authority for:

- its domain model and business invariants;
- its application use cases;
- its persistence model and infrastructure implementations;
- changes to its internal contracts and implementation.

Other modules must not read or write its persistence model directly and must not reference its internal Domain or Infrastructure projects.

## 3. Cross-Module Collaboration

A cross-module requirement must not be implemented by reaching into another module's internal classes.

The technical plan must identify:

- the initiating module;
- the module that owns the required capability or data;
- the minimum public contract needed;
- whether the interaction is synchronous or asynchronous;
- failure, consistency, and transaction expectations;
- tests that prove the boundary is respected.

Possible mechanisms include an explicit application-level contract or an integration event. This baseline does not select a universal mechanism for every interaction. The choice must fit the use case and be documented.

## 4. Shared Concepts

Do not introduce a shared kernel or common project solely for convenience. A concept belongs in a shared abstraction only when its semantics are genuinely common and stable, its ownership is clear, and the decision is documented.

## 5. Boundary Review Checklist

For every feature:

- Is the owning module identified?
- Are domain rules located in the owning Domain project?
- Are use cases located in the owning Application project?
- Are technical implementations located in the owning Infrastructure project?
- Does the change avoid direct references to another module's internals?
- If modules collaborate, is the public contract and failure behavior specified?
- Are data ownership and transaction boundaries clear?
