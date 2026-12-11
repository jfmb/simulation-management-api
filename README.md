# Simulation Management API

**A generic platform for managing simulation experiments, executions, and results.**

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-13-239120)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-18-4169E1)](https://www.postgresql.org/)
[![Status](https://img.shields.io/badge/status-in%20development-orange)]()

## Overview

Simulation Management API is a generic platform designed to centralize the management of simulation experiments and their executions.

It aims to provide a common backend for different simulation applications, regardless of the technologies or algorithms they use. Instead of implementing simulation logic itself, the platform focuses on experiment organization, execution management, data collection, and result analysis.

The initial integration will use **NEAT-Cars**, a Unity-based project that implements the NEAT (NeuroEvolution of Augmenting Topologies) algorithm. However, the platform is being designed to support independent simulation clients developed with different technologies, such as C#, Python, or C++.

## Goals

- Manage experiments and reusable simulation definitions.
- Register and manage external simulation clients.
- Create, monitor, and control simulation executions.
- Collect metrics, events, and execution results.
- Monitor running simulations in real time.
- Compare executions and visualize their results.
- Provide a technology-independent integration interface for simulation clients.

## Planned Features

The following capabilities define the intended scope of the project. They are not all implemented yet.

- **Experiment Management:** organize and manage related simulation executions.
- **Simulation Definitions:** store reusable, versioned simulation configurations.
- **Simulator Registration:** register external applications and manage their connections.
- **Execution Lifecycle:** create, monitor, cancel, and retry simulation runs.
- **Metrics and Results:** collect generic metrics, events, and structured results.
- **Real-Time Monitoring:** receive execution updates through SignalR.
- **Result Comparison:** compare executions using tables and charts.
- **Web Dashboard:** provide an interface to manage experiments, simulators, and executions.
- **Authentication and Authorization:** protect user resources and simulator communication.

## Architecture

The project follows a pragmatic **Clean Architecture** approach, organized as a modular monolith.

The solution is divided into four main projects:

| Project | Responsibility |
|---|---|
| `SimulationManagement.Domain` | Core domain entities, rules, and business logic. |
| `SimulationManagement.Application` | Use cases and application-level contracts. |
| `SimulationManagement.Infrastructure` | Persistence and external infrastructure integrations. |
| `SimulationManagement.Api` | HTTP API and application entry point. |

Dependencies are directed towards the domain and application layers, keeping business logic independent from infrastructure and delivery mechanisms.

The architecture prioritizes clear boundaries and maintainability without introducing unnecessary abstractions or distributed-system complexity.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# / .NET 10 | Main development platform |
| ASP.NET Core | Backend API |
| Entity Framework Core | Object-relational mapping |
| PostgreSQL | Relational database |
| Npgsql | PostgreSQL provider for EF Core |
| SignalR | Real-time communication |
| xUnit | Automated testing |
| Docker / Docker Compose | Local infrastructure |

## Current Development Status

The project is under active development.

**Implemented**
- Initial .NET solution and project structure.
- Domain, Application, Infrastructure, and API projects.
- Project dependency references.
- EF Core and Npgsql dependencies.
- PostgreSQL development environment using Docker Compose.
- Infrastructure-owned EF Core context and PostgreSQL readiness endpoint.
- Manual EF migration workflow and provider/integration tests.
- Initial repository and development configuration.

**In Progress**
- Domain model and application use cases.
- Business API endpoints and automated tests.

**Planned**
- Authentication and authorization.
- Simulator registration and communication.
- Execution lifecycle management.
- Metrics collection and real-time monitoring.
- Web dashboard and NEAT-Cars integration.
- CI pipeline and deployment.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Docker Engine
- Docker Compose

### 1. Clone the repository

```bash
git clone <https://github.com/jfmb/simulation-management-api>
cd simulation-management-api
```

### 2. Configure the database connection

Create a `.env` file in the repository root for Docker Compose:

```dotenv
POSTGRES_PASSWORD=your_local_password
```

Compose reads `.env` automatically; ASP.NET Core and EF tools do not. In each shell where you run the API, tests, or EF commands, set the connection string externally. This Bash example prompts without echoing the password:

```bash
read -rsp "PostgreSQL password: " POSTGRES_PASSWORD; echo
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=simulation_management;Username=simulation_user;Password=${POSTGRES_PASSWORD}"
unset POSTGRES_PASSWORD
```

### 3. Start PostgreSQL

```bash
docker compose up -d postgres
docker compose ps
```

Wait for the `postgres` service to report healthy before running database-backed checks.

### 4. Build the solution

```bash
dotnet build
```

### 5. Manage EF migrations manually

The repository pins `dotnet-ef` 10.0.15 in `.config/dotnet-tools.json`. Restore the local tool after checkout, then use the Infrastructure project as the migration target and API as the startup project. Apply the committed baseline migration with:

```bash
dotnet tool restore
dotnet ef database update --project src/SimulationManagement.Infrastructure/SimulationManagement.Infrastructure.csproj --startup-project src/SimulationManagement.Api/SimulationManagement.Api.csproj
```

When introducing future model changes, create a new migration separately (for example, `AddExperiment`):

```bash
dotnet ef migrations add AddExperiment --project src/SimulationManagement.Infrastructure/SimulationManagement.Infrastructure.csproj --startup-project src/SimulationManagement.Api/SimulationManagement.Api.csproj --output-dir Persistence/Migrations
```

The current initial migration is intentionally empty because there are no domain entities yet. Database updates are explicit CLI operations and are never applied automatically at API startup.

### 6. Run tests

Provider-registration tests do not require PostgreSQL:

```bash
dotnet test --filter "Category!=Integration"
```

PostgreSQL integration tests require the healthy Compose database, `ConnectionStrings__DefaultConnection` in the current shell, and the committed baseline migration to have already been applied (see the database update command above):

```bash
dotnet test --filter "Category=Integration"
```

An unfiltered `dotnet test` runs both categories and therefore also requires PostgreSQL.

### 7. Smoke-test API readiness

In the configured shell, start the API:

```bash
dotnet run --project src/SimulationManagement.Api/SimulationManagement.Api.csproj --urls http://localhost:5080
```

From another shell where the connection string is configured, request readiness:

```bash
curl --fail --include http://localhost:5080/health/ready
```

A reachable PostgreSQL database produces HTTP 200 with body `Healthy`. The endpoint checks database connectivity; it does not apply migrations.

## Project Context

This project is being developed as a software engineering portfolio project, with an emphasis on:

- Pragmatic software architecture.
- Backend development with modern .NET.
- Database design and persistence.
- API design and integration.
- Automated testing.
- Real-time communication.
- Integration with external simulation applications.

The goal is to build a functional, demonstrable platform while keeping the architecture and implementation proportionate to its actual requirements.

---

**Status:** Work in progress.