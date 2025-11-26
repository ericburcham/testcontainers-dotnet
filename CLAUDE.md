# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Testcontainers for .NET is a library that provides throwaway Docker container instances for integration testing. It supports net8.0, net9.0, net10.0, and netstandard2.0/2.1. The project consists of a core library and 62+ pre-configured modules for databases, message queues, cloud services, and other infrastructure components.

## Build and Test Commands

### Building the Project

```bash
# Full build and test (default target)
./build.sh              # Linux/macOS
build.ps1               # Windows

# Build only (skip tests)
./build.sh --target=Build
build.ps1 --target=Build

# Clean build artifacts
./build.sh --target=Clean
build.ps1 --target=Clean
```

### Running Tests

```bash
# Run all tests
./build.sh --target=Tests
build.ps1 --target=Tests

# Run a specific test project
./build.sh --target=Test --test-project=Testcontainers.PostgreSql
build.ps1 --target=Test --test-project=Testcontainers.PostgreSql

# Run tests with filter
./build.sh --target=Tests --test-filter="FullyQualifiedName~PostgreSql"
build.ps1 --target=Tests --test-filter="FullyQualifiedName~PostgreSql"

# Direct dotnet test (faster for development)
dotnet test tests/Testcontainers.Tests/
dotnet test tests/Testcontainers.PostgreSql.Tests/
```

### Configuration Options

The build system uses Cake Frosting (C# DSL). Available parameters:
- `--configuration=Release|Debug` - Build configuration (default: Release)
- `--test-project=<name>` - Run single test project (without .Tests suffix)
- `--test-filter=<filter>` - xUnit test filter expression
- `--target=<task>` - Build task to execute

## Architecture Overview

### Core Library Structure

**Testcontainers Core** (`src/Testcontainers/`)
- **Builder Pattern**: Fluent API with `ContainerBuilder<TBuilder, TContainer, TConfig>` generic hierarchy
- **Resource Management**: Abstract `Resource` base class with lifecycle (Create → Start → Stop → Delete)
- **Wait Strategies**: Extensible system for waiting until containers are ready (health checks, port checks, log patterns, etc.)
- **Docker Client**: Abstraction over Docker.DotNet API with multi-transport authentication (Unix socket, npipe, TCP, mTLS)
- **Configuration System**: Immutable configuration objects with Clone/Merge pattern
- **Resource Reaper**: Automatic Docker resource cleanup via Ryuk container (testcontainers/ryuk:0.14.0)

### Module Architecture

Each module follows a standard pattern with three components:

1. **Builder** (`{Service}Builder`) - Inherits `ContainerBuilder<TBuilder, TContainer, TConfig>`
   - Pre-configured defaults (image, ports, environment variables)
   - Service-specific fluent methods (e.g., `WithDatabase()`, `WithUsername()`)
   - Custom wait strategies in `Init()` override

2. **Configuration** (`{Service}Configuration`) - Inherits `ContainerConfiguration`
   - Immutable service-specific properties
   - Merge constructors for builder composition

3. **Container** (`{Service}Container`) - Inherits `Resource`, implements `IContainer`
   - Runtime container instance
   - Service-specific accessors (e.g., `GetConnectionString()` for databases)

**Module Categories** (62 modules in `src/`):
- Databases: PostgreSql, MySql, MsSql, Oracle, MongoDB, Cassandra, Redis, etc.
- Message Queues: Kafka, RabbitMq, Pulsar, Nats, ActiveMq, etc.
- Cloud Services: LocalStack, Azurite, GCloud, AWS services
- Search/Analytics: Elasticsearch, OpenSearch, Milvus, Qdrant, etc.
- Infrastructure: Consul, Grafana, InfluxDb, Keycloak, K3s, Ollama

### Testing Infrastructure

**Test Organization**:
- `tests/Testcontainers.Tests/` - Core library unit/integration tests
- `tests/Testcontainers.{Module}.Tests/` - One test project per module
- `tests/Testcontainers.Commons/` - Shared test utilities

**Testing Patterns**:
- **xUnit Fixtures**: `ContainerFixture<TBuilder, TContainer>` for shared containers per test class
- **Base Test Classes**: `ContainerTest<TBuilder, TContainer>` for per-method container lifecycle
- **Database Testing**: `DbContainerTest<TBuilder, TContainer>` with DbConnection helpers

**Common Test Utilities** (`tests/Testcontainers.Commons/`):
- `CommonImages` - Standard test image references
- `CommonCredentials` - Default credentials
- `TestSession` - Test session tracking
- `DockerCli` - Direct docker command execution

### Key Architectural Patterns

**Immutability**: All builders and configurations use immutable design. Each fluent method returns a new instance with the modified configuration.

**Async-First**: All I/O operations are async with proper cancellation token support and `ConfigureAwait(false)`.

**Resource Cleanup**: Automatic via Resource Reaper (Ryuk) or manual via `DisposeAsync()`. Resources are labeled with session IDs for cleanup tracking.

**Wait Strategies**: Composable wait conditions with timeout/interval/retry configuration:
- `Wait.ForUnixContainer().UntilPortIsAvailable()`
- `Wait.ForUnixContainer().UntilMessageIsLogged()`
- `Wait.ForUnixContainer().UntilContainerIsHealthy()`
- Custom via `IWaitUntil` / `IWaitWhile` interfaces

**Platform Abstraction**: Unix/Windows differences abstracted via `IOperatingSystem` interface.

## Development Workflow

### Creating a New Module

1. Use the module template in `src/Templates/`
2. Create three files: `{Service}Builder.cs`, `{Service}Configuration.cs`, `{Service}Container.cs`
3. Inherit from appropriate base classes
4. Override `Init()` in builder for defaults
5. Implement service-specific methods
6. Add custom wait strategy if needed
7. Create corresponding test project in `tests/`

### Key Design Principles

**Avoid Over-Engineering**: The library maintains simplicity. Only add configuration options that are genuinely needed. Most modules expose ~3-5 configuration methods.

**Pre-Configured Modules**: Modules should work with zero configuration for common use cases. Defaults are critical.

**Strong Typing**: Generic type parameters ensure compile-time safety throughout the builder → configuration → container lifecycle.

**Thread Safety**: All resource operations use `SemaphoreSlim` for concurrent access protection.

### Common Extension Points

- **Custom Wait Strategies**: Implement `IWaitUntil` or `IWaitWhile`
- **Custom Output Consumers**: Implement `IOutputConsumer` to capture stdout/stderr
- **Custom Authentication**: Implement `IDockerEndpointAuthenticationConfiguration`
- **Custom Configurations**: Extend `IContainerConfiguration` for specialized settings

## Project Configuration

**SDK Version**: .NET 10.0.100 (`global.json`)

**Target Frameworks**: net8.0, net9.0, net10.0, netstandard2.0, netstandard2.1

**Package Management**: Central Package Management with `Directory.Packages.props`

**Assembly Signing**: Strong-named assemblies using `src/strongname.snk`

**Code Analysis**:
- SonarQube integration for code quality
- Code coverage via XPlat Code Coverage (OpenCover format)
- Warnings treated as errors in Release builds

## Solution Structure

- `Testcontainers.sln` - Main solution file
- `Testcontainers.slnx` - New SLNX format (Visual Studio 17.12+)
- `Directory.Build.props` - Shared project properties
- `Directory.Packages.props` - Centralized NuGet package versions
- `.editorconfig` - Code style configuration
- `build/` - Cake Frosting build system

## Module-Specific Notes

**Database Modules** implement `IDatabaseContainer` with `GetConnectionString()` method.

**License Acceptance**: Some modules (MSSQL, Oracle, Db2) require license acceptance via environment variables or builder methods.

**Platform-Specific**: Some tests are Unix-only or Windows-only (see `Testcontainers.Platform.*.Tests`).

**Resource Reaper**: Can be disabled with `WithCleanUp(false)` but is enabled by default for automatic resource cleanup.
