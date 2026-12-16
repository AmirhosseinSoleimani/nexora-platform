# Project Dependency Rules

**Status:** Normative target dependency policy. Actual `.csproj` references must be verified against this document.

## 1. Allowed Reference Matrix

| Source project | Allowed project references |
|---|---|
| `Nexora.Catalog.Domain` | None |
| `Nexora.Catalog.Application` | `Nexora.Catalog.Domain` |
| `Nexora.Catalog.Infrastructure` | `Nexora.Catalog.Application`, `Nexora.Catalog.Domain` |
| `Nexora.Identity.Domain` | None |
| `Nexora.Identity.Application` | `Nexora.Identity.Domain` |
| `Nexora.Identity.Infrastructure` | `Nexora.Identity.Application`, `Nexora.Identity.Domain` |
| `Nexora.Organization.Domain` | None |
| `Nexora.Organization.Application` | `Nexora.Organization.Domain` |
| `Nexora.Organization.Infrastructure` | `Nexora.Organization.Application`, `Nexora.Organization.Domain` |
| `Nexora.Ticket.Domain` | None |
| `Nexora.Ticket.Application` | `Nexora.Ticket.Domain` |
| `Nexora.Ticket.Infrastructure` | `Nexora.Ticket.Application`, `Nexora.Ticket.Domain` |
| `Nexora.Api` | Application and Infrastructure projects of Catalog, Identity, Organization, and Ticket |

The API does not receive a direct reference to module Domain projects under this policy. Infrastructure may expose dependency-registration extension methods to the API.

## 2. Dependency Graph

An arrow `A -> B` means project A has a compile-time project reference to project B.

```mermaid
flowchart BT
    CD[Catalog.Domain]
    CA[Catalog.Application]
    CI[Catalog.Infrastructure]
    ID[Identity.Domain]
    IA[Identity.Application]
    II[Identity.Infrastructure]
    OD[Organization.Domain]
    OA[Organization.Application]
    OI[Organization.Infrastructure]
    TD[Ticket.Domain]
    TA[Ticket.Application]
    TI[Ticket.Infrastructure]
    API[Nexora.Api]

    CA --> CD
    CI --> CA
    CI --> CD
    IA --> ID
    II --> IA
    II --> ID
    OA --> OD
    OI --> OA
    OI --> OD
    TA --> TD
    TI --> TA
    TI --> TD

    API --> CA
    API --> CI
    API --> IA
    API --> II
    API --> OA
    API --> OI
    API --> TA
    API --> TI
```

## 3. Prohibited References

The following are prohibited unless an ADR explicitly changes this policy:

- Domain -> Application, Infrastructure, API, or another module.
- Application -> Infrastructure, API, or another module's projects.
- Infrastructure -> API or another module's projects.
- API -> module Domain projects.
- Any production project in one module -> any internal project in another module.
- Any production project -> a test project.

## 4. Why Infrastructure References Application

Application owns abstractions required by use cases, such as `IOrganizationRepository` or `IEmailSender`. Infrastructure implements these abstractions. Therefore Infrastructure references Application, while Application does not reference Infrastructure.

Dependency injection does not reverse compile-time dependencies by itself. The abstraction must be owned by the inner layer, and the implementation must depend on that abstraction.

## 5. Composition Root

The API references Application and Infrastructure so it can invoke registration methods such as `AddOrganizationApplication()` and `AddOrganizationInfrastructure(configuration)`. These names are illustrative conventions, not existing methods guaranteed by this baseline.

The API should not manually construct repositories or use DbContexts to implement business workflows.

## 6. Cross-Module Dependencies

No module-to-module project reference is allowed by default. When a use case needs another module:

1. Identify the owning module and the information or capability required.
2. Define a public contract that does not expose internal Domain or Infrastructure types.
3. Decide whether the interaction is synchronous or event-driven based on the use case.
4. Record material boundary changes in an ADR.
5. Add only the minimum project/package dependency needed to expose the approved contract.

Do not create a shared project preemptively. A shared contract assembly, if eventually required, must have a narrow purpose and an explicit owner.

## 7. Test Project References

When test projects are introduced or inspected, apply these guidelines:

- Domain unit tests reference the relevant Domain project.
- Application tests reference the relevant Application project and use test doubles for outbound ports.
- Infrastructure integration tests reference the relevant Infrastructure project and use the required test infrastructure.
- API integration tests reference or host `Nexora.Api`.
- Architecture tests inspect production project references and enforce this document.

Test projects may reference production projects; production projects must never reference test projects.

## 8. Verification Commands

Run from the repository root:

```powershell
dotnet list .\src\Modules\Catalog\Nexora.Catalog.Application\Nexora.Catalog.Application.csproj reference
dotnet list .\src\Modules\Catalog\Nexora.Catalog.Infrastructure\Nexora.Catalog.Infrastructure.csproj reference
dotnet list .\src\Nexora.Api\Nexora.Api.csproj reference
dotnet build .\Nexora.slnx
```

Repeat the reference listing for each module when validating the complete graph. A successful build alone does not prove that prohibited references are absent.
