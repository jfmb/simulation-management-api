# Project Instructions

## 1. Project Context

Simulation Management API is a professional portfolio project, not a
commercial product.

Its purpose is to manage simulation experiments and executions performed
by external applications, independently of their technology or domain.

The first integration will be NEAT-Cars.

The project must be completed in a few days. Prioritize a working,
demonstrable MVP over completeness or unnecessary sophistication.

## 2. Technology

- C# and .NET 10.
- ASP.NET Core Web API.
- Entity Framework Core.
- PostgreSQL.
- ASP.NET Core Identity.
- SignalR.
- xUnit.
- Docker and Docker Compose.

Use the existing development environment. Do not install alternative
IDEs or unnecessary tools.

## 3. Architecture

Use pragmatic Clean Architecture with four projects:

- Domain: business entities, value objects and domain rules.
- Application: use cases, application services and contracts.
- Infrastructure: EF Core, PostgreSQL, Identity and external adapters.
- Api: HTTP endpoints, SignalR and application composition.

Dependencies must point inwards:

- Domain has no project dependencies.
- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- Api depends on Application and Infrastructure.

Keep the architecture simple. Add abstractions only when they provide
a concrete benefit.

## 4. Engineering Principles

- Apply SOLID and Clean Code pragmatically.
- Prefer simple, readable and maintainable solutions.
- Avoid unnecessary layers, interfaces, wrappers and indirection.
- Keep classes focused and reasonably small.
- Use native .NET dependency injection.
- Use asynchronous APIs where appropriate.
- Validate external input.
- Handle errors explicitly.
- Never expose internal entities directly through API contracts.
- Use DTOs for data exchanged through the API.
- Keep domain logic independent of infrastructure.

Do not introduce the following without explicit justification:

- MediatR or external DI containers.
- Generic repositories or custom Unit of Work.
- Formal CQRS or Event Sourcing.
- Microservices or distributed infrastructure.
- Redis, message brokers or Kubernetes.
- Unnecessary third-party dependencies.

EF Core already provides persistence and change tracking.
Do not build redundant abstractions around it.

## 5. Scope Control

The agreed MVP requirements are the project's scope baseline.

Do not add features merely because they are common in commercial
platforms or enterprise systems.

For every proposed addition, assess whether it:
1. Is required for the MVP.
2. Demonstrates relevant professional engineering skills.
3. Can be deferred without compromising the project.

Prefer deferring nonessential features.

Do not expand tasks beyond their requested scope.

## 6. Development Workflow

- Junie prepares a concise implementation plan before substantial changes.
- Pi executes the approved plan.
- Pi selects the most appropriate model for each task, balancing quality,
  time and cost. Prefer free or cheaper models when sufficient.
- Consult Engram first for existing architecture decisions and conventions,
  when available.
- Avoid broad repository exploration and rediscovery.
- Inspect only files relevant to the task.
- Use additional agents only to investigate specific uncertainties or risks.
- Source code and serialized project assets take precedence over memory.
- Do not modify unrelated files.
- Do not install dependencies without a concrete reason.
- Do not make architectural changes without explaining their justification.

Implement small, complete and testable increments.
Validate each increment before moving to the next.

## 7. Testing and Quality

- Add tests for relevant business rules and application behaviour.
- Use xUnit.
- Prefer meaningful tests over tests that only increase coverage numbers.
- Build and run relevant tests after changes.
- Do not claim tests pass unless they have actually been executed.
- Fix regressions introduced by the implementation.

## 8. Reporting

At the end of each task, report briefly:

- What was implemented.
- Important decisions made.
- Build and test results.
- Dependencies added, if any, and why.
- Time spent by phase and models used, when available.
- Remaining issues or justified follow-up work.

Keep reports concise and factual.
