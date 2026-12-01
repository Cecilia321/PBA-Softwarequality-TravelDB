# Architecture Overview

## Purpose and stack

This reusable architecture uses C#/.NET 10, ASP.NET Core Web API, Angular 22, TypeScript, Bootstrap, MSSQL/Azure SQL, EF Core, Azure DevOps and Azure Web Apps. Use the compatible .NET target in the repository. The examples use neutral illustrative records; they do not prescribe a business domain or an existing implementation.

## Logical architecture and dependency direction

```mermaid
flowchart TD
  UI[Angular browser client] -. HTTP .-> P[API: ASP.NET Core API] --> A[Application: use cases and contracts]
  A --> D[Domain: models and business rules]
  I[Infrastructure: repositories and EF Core] --> A
  I --> D
  P -. composition root only .-> I
  I --> DB[(Azure SQL / MSSQL)]
```

Solid arrows between backend layers indicate allowed source dependencies; HTTP and database edges are runtime connections. Domain depends on no outer layer. Application depends on Domain only. Infrastructure implements Application contracts and may depend on Domain where needed. API depends on Application; only the composition root may register Infrastructure. The Angular client depends on OpenAPI-generated HTTP clients and contracts, not .NET implementations. OpenAPI is the contract specification; Scalar renders API documentation. Do not create cycles. Layers may live in one project, separate projects or class libraries. In a single project use namespaces, review and architecture tests to enforce direction; in separate projects restrict project references. Do not mandate physical packaging or restructure an existing solution without approval.

## Physical organization options

| Packaging | How to preserve the same architecture |
| --- | --- |
| Single .NET project | Use clearly named logical layer folders and namespaces. Enforce allowed dependencies with architecture tests/review and restrict provider-specific types to Infrastructure. |
| Separate .NET projects | Use references directed inward. The API composition root may reference Infrastructure for DI only. |
| Class libraries or mixed layout | Group by cohesion, ownership and deployment needs; public contracts still belong to the inner layer and implementation stays outside it. |

The Angular workspace may be a sibling directory, part of a solution or maintained separately. The browser/backend HTTP boundary stays the same. Neither project names nor folder names establish an architectural boundary by themselves.

## Runtime flow

```mermaid
flowchart TD
  UI[Angular: generated OpenAPI client] -->|HTTP| API[ASP.NET Core API]
  API --> H[Handler]
  H --> Rules[Domain rules]
  H --> F[IUnitOfWorkFactory]
  F --> U[IUnitOfWork]
  U --> R[Repository interfaces and implementations]
  R --> C[Infrastructure-owned DbContext]
  U -->|CommitAsync| C
  C --> SQL[(Azure SQL)]
```

A handler coordinates the use case, not the persistence mechanism. A Domain rule decides what is valid; repositories only retrieve and stage data. Commit persists once. The runtime flow is not a compile-time dependency diagram. See [Backend Architecture](Backend-Architecture.md) and [Persistence](Persistence-and-Transaction-Management.md).

## Design principles

### Design Patterns

 **Use Patterns with Purpose** :

* I like design patterns only when they solve a real problem
* I do not use patterns just for "beautiful code"
* Pattern choice is driven by maintainability and testability

 **Commonly Used Patterns** :

* **Handler Pattern** : Use case access points
* **Repository Pattern** : Data access abstraction
* **Unit of Work Pattern** : Logical persistence boundary and resource lifetime
* **Factory Pattern** : Object creation (e.g., UnitOfWorkFactory)
* **Orchestrator Pattern** : Coordinating multiple handlers

### SOLID Principles

 **Single Responsibility Principle (SRP)** :

* Each class has one reason to change
* Handlers focus on single use case
* Repositories handle data access only

 **Open/Closed Principle (OCP)** :

* Open for extension, closed for modification
* Use interfaces and dependency injection

 **Liskov Substitution Principle (LSP)** :

* Derived classes should be substitutable for base classes
* Interfaces define contracts that implementations must honor

 **Interface Segregation Principle (ISP)** :

* Many specific interfaces better than one general interface
* Repositories have focused interfaces per feature or persistence responsibility

 **Dependency Inversion Principle (DIP)** :

* Depend on abstractions, not concretions
* Use interfaces and dependency injection throughout

### GRASP Principles

 **Information Expert** :

* Assign responsibility to class with most information
* Domain rules own business decisions; handlers coordinate use cases
* Repositories have data access knowledge

 **Low Coupling** :

* Minimize dependencies between classes
* Use interfaces to decouple implementations

 **High Cohesion** :

* Keep related functionality together
* Handlers group related use case logic

 **Controller** :

* Handlers act as controllers for use cases
* Orchestrators coordinate multiple use cases

### DRY (Don't Repeat Yourself)

 **Centralize Logic** :

* Extract shared business logic when useful; repository methods remain self-contained under these rules
* Use static classes for stateless utility functions
* Avoid copy-paste programming

 **Balance with Readability** :

* Don't over-abstract for sake of DRY
* Sometimes duplication is clearer than complex abstraction
* Prefer readable code over clever DRY implementation


## Future evolution

Contracts express business-required persistence capabilities, not SQL or EF mechanics. Future graph or document stores may implement suitable contracts independently. Do not build provider selectors, distributed transactions or cross-store consistency abstractions now. One SQL commit does not guarantee cross-store atomicity; future integration needs its own design.
