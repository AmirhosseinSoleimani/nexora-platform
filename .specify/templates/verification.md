# Verification: <Feature Name>

- **Related specification:** `spec.md`
- **Related plan:** `plan.md`
- **Verification status:** Not Run | Passed | Failed | Partially Passed

## 1. Acceptance Criteria Evidence

| Criterion | Verification method | Actual result | Status | Evidence |
|---|---|---|---|---|
| AC-01 | <Automated/manual> | <Observed result> | Not Run | <Test/output reference> |

## 2. Build and Test Results

| Command or test suite | Actual result | Status |
|---|---|---|
| `dotnet build .\Nexora.slnx` | Not run | Not Run |
| <Relevant test command> | Not run | Not Run |

Only update the result after executing the command.

## 3. Architecture Verification

- [ ] Domain has no prohibited project references.
- [ ] Application references only its own Domain project.
- [ ] Infrastructure references only its own Application and Domain projects.
- [ ] API references module Application and Infrastructure projects, not module Domain projects.
- [ ] No direct module-to-module project references were introduced.
- [ ] Cross-module contracts and ADRs are documented where applicable.

## 4. Data and Migration Verification

- [ ] Migration created and reviewed, if required.
- [ ] Upgrade path tested, if required.
- [ ] Rollback or recovery approach documented, if required.

## 5. Security and Operational Verification

- [ ] Authorization and validation verified, if applicable.
- [ ] Sensitive data handling and audit behavior verified, if applicable.
- [ ] Logging and failure behavior reviewed, if applicable.

## 6. Deviations and Follow-up Work

Record deviations from the specification or plan, their approval, and remaining work.

## 7. Final Decision

- **Decision:** Accepted | Rejected | Needs Changes
- **Reason:** <Evidence-based explanation>
