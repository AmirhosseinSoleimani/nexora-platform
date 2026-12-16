# Project Structure

## 1. Current Project Inventory

The following project paths were identified in the Nexora solution:

| Module | Domain | Application | Infrastructure |
|---|---|---|---|
| Catalog | `src/Modules/Catalog/Nexora.Catalog.Domain/Nexora.Catalog.Domain.csproj` | `src/Modules/Catalog/Nexora.Catalog.Application/Nexora.Catalog.Application.csproj` | `src/Modules/Catalog/Nexora.Catalog.Infrastructure/Nexora.Catalog.Infrastructure.csproj` |
| Identity | `src/Modules/Identity/Nexora.Identity.Domain/Nexora.Identity.Domain.csproj` | `src/Modules/Identity/Nexora.Identity.Application/Nexora.Identity.Application.csproj` | `src/Modules/Identity/Nexora.Identity.Infrastructure/Nexora.Identity.Infrastructure.csproj` |
| Organization | `src/Modules/Organization/Nexora.Organization.Domain/Nexora.Organization.Domain.csproj` | `src/Modules/Organization/Nexora.Organization.Application/Nexora.Organization.Application.csproj` | `src/Modules/Organization/Nexora.Organization.Infrastructure/Nexora.Organization.Infrastructure.csproj` |
| Ticket | `src/Modules/Ticket/Nexora.Ticket.Domain/Nexora.Ticket.Domain.csproj` | `src/Modules/Ticket/Nexora.Ticket.Application/Nexora.Ticket.Application.csproj` | `src/Modules/Ticket/Nexora.Ticket.Infrastructure/Nexora.Ticket.Infrastructure.csproj` |

Host project:

- `src/Nexora.Api/Nexora.Api.csproj`

Solution:

- `Nexora.slnx`

The `tests/` directory exists. Its project inventory must be added after the test projects are inspected or created.

## 2. Layer Responsibilities

### Domain

Owns business concepts, invariants, and domain behavior. It must not contain EF Core configurations, HTTP models, controllers, or infrastructure implementations.

### Application

Owns use cases and application-level contracts. It coordinates domain behavior and declares outbound ports required to complete a use case. It must not reference the Infrastructure project.

### Infrastructure

Implements outbound ports and contains technology-specific details such as persistence, external service clients, and framework integrations. It references only its own module's Application and Domain projects under the baseline policy.

### Nexora.Api

Owns HTTP delivery and application composition. It references each module's Application and Infrastructure projects. It should use Application contracts rather than accessing Domain or persistence internals directly.

## 3. Placement Rules

Before adding a class, answer:

1. Is this a business invariant or domain behavior? Put it in Domain.
2. Is this an application workflow or a port required by a use case? Put it in Application.
3. Is this a technology-specific implementation? Put it in Infrastructure.
4. Is this HTTP transport or host composition? Put it in Nexora.Api.

Do not place code based only on which project is easiest to reference.
