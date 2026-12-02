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
- Initial repository and development configuration.

**In Progress**
- Domain model and application use cases.
- Database context and persistence configuration.
- Initial API endpoints and automated tests.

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

### 2. Configure environment variables

Create a `.env` file in the repository root:

```dotenv
POSTGRES_PASSWORD=your_local_password
```

### 3. Start PostgreSQL

```bash
docker compose up -d
```

Check that the database container is healthy:

```bash
docker compose ps
```

### 4. Build the solution

```bash
dotnet build
```

### 5. Run tests

```bash
dotnet test
```

> The database environment is currently available for local development. Application-to-database integration is still under development.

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