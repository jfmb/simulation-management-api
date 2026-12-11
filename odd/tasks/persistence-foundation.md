# Persistence Foundation — implementation tracking
Approved specification: `.junie/plans/persistence-foundation.md`; follow it in order without changing its scope.
Branch: `feature/persistence-foundation`; target: `dev`.

## Specs
1. S1 — “Keep `SimulationManagementDbContext`, Npgsql configuration and database health-check registration in Infrastructure.” “Use the external `ConnectionStrings__DefaultConnection` configuration. Never hardcode credentials.” “Keep migrations manual. Do not apply them automatically at API startup.”
2. S2 — “Implement focused provider-registration tests and PostgreSQL integration tests, clearly separating their database requirements.” “Include a manual HTTP smoke test for `/health/ready`.”
3. S3 — “Update the README with the approved connection-string, migration and testing workflow.” “Follow the approved plan in its defined order: Infrastructure persistence, API readiness endpoint, then EF migration workflow and documentation.” “Keep the initial migration empty if the current model has no entities. Do not invent placeholder entities or tables.” “Do not add dependencies beyond those justified in the approved plan.”

## Tasks
- T1 (S1-S2) — [done] Add Infrastructure DbContext, provider and health-check registration plus provider test; commit: `9a69312`.
- T2 (S1-S2) — [done] Add external-configuration startup validation, `/health/ready`, and PostgreSQL integration test; manually verify HTTP endpoint; commit: `9a69312`.
- T3 (S2-S3) — [done] Pin EF CLI, scaffold/apply empty initial migration, update README, and verify migration/tests; commit: `9a69312`.

## Log
- L1 — User request verbatim:

Implement the approved **Persistence Foundation** plan in the current repository.

### Context
- Repository: `simulation-management-api`
- Branch: `feature/persistence-foundation`
- Target branch: `dev`
- Read and follow `AGENTS.md`.
- The approved implementation plan is the authoritative task specification.
- Use Engram first for relevant existing decisions, if available.

### Execution instructions

1. Follow the approved plan in its defined order: Infrastructure persistence, API readiness endpoint, then EF migration workflow and documentation.
2. Keep `SimulationManagementDbContext`, Npgsql configuration and database health-check registration in Infrastructure.
3. Keep the API limited to configuration, dependency registration and HTTP endpoint mapping.
4. Use the external `ConnectionStrings__DefaultConnection` configuration. Never hardcode credentials.
5. Keep migrations manual. Do not apply them automatically at API startup.
6. Keep the initial migration empty if the current model has no entities. Do not invent placeholder entities or tables.
7. Implement focused provider-registration tests and PostgreSQL integration tests, clearly separating their database requirements.
8. Include a manual HTTP smoke test for `/health/ready`.
9. Update the README with the approved connection-string, migration and testing workflow.

### Constraints
- Follow existing architecture and project conventions.
- No repositories, Unit of Work, unnecessary abstractions or unrelated features.
- Do not add dependencies beyond those justified in the approved plan.
- Do not modify unrelated files.
- Do not change the approved plan without explaining the reason and requesting approval.

### Validation and reporting

Build the solution and execute the relevant tests. Run PostgreSQL integration tests against the existing Docker Compose database. Verify migration creation/application and the readiness endpoint.

Do not claim success for checks that were not actually executed.

At completion, report:
- Implemented changes.
- Important technical decisions.
- Files created or modified.
- Dependencies added and justification.
- Build and test results, including skipped checks.
- Migration and endpoint verification results.
- Time spent by phase and models used, when available.
- Remaining issues.

Execute the approved plan. Do not produce another implementation plan or perform unrelated refactoring.

- L2 — T1 implementation verified: the focused provider-registration test was observed failing before the implementation (missing Infrastructure types), then passing after adding the context, Npgsql registration, and EF database health check. `dotnet test ... --filter FullyQualifiedName~InfrastructureRegistrationTests`: 1 passed, 0 failed.
- L3 — T2 verified: the PostgreSQL integration health-check test passed against the Compose database (1 passed); the running API returned HTTP 200 and body `Healthy` from `/health/ready`. Connection-string startup validation is configured in Program.cs.
- L4 — EF CLI 10.0.15 migration creation was attempted with the approved Infrastructure target and API startup project; it stopped before scaffolding because `SimulationManagement.Api` does not reference `Microsoft.EntityFrameworkCore.Design`. The only existing Design reference is in Infrastructure and has `PrivateAssets=all`. The plan calls for API startup but lists no API Design dependency.
- L5 — User explicitly approved the minimal deviation: “Approve the minimal API Design reference”. Added only version-aligned EF Core Design 10.0.15 to API with `PrivateAssets=all`; the approved plan file remains unchanged.
- L6 — T3 verified: local `dotnet-ef` 10.0.15 was restored from `.config/dotnet-tools.json`; the empty `InitialCreate` migration was generated and applied successfully; the PostgreSQL integration test then confirmed `InitialCreate` is applied and there are no pending migrations (1 passed). README now documents external configuration, manual migrations, separated test commands, and the HTTP smoke test.
- L7 — Implementation commit: `9a69312` (`feat(persistence): add PostgreSQL readiness and migrations`). The approved `.junie` plan and pre-existing `AGENTS.md` changes were not included.
