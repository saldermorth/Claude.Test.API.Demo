# Claude Test API

A modern ASP.NET Core Web API built with Clean Architecture, FastEndpoints, and vertical slice architecture.

## 📚 Documentation

- **[Getting Started Guide](GETTING_STARTED.md)** - Quick start and first feature tutorial
- **[Project Structure](PROJECT_STRUCTURE.md)** - Detailed architecture overview
- **[Scalar Guide](SCALAR_GUIDE.md)** - Interactive API documentation guide
- **[Why No MediatR?](WHY_NO_MEDIATR.md)** - Architectural decisions explained

## Architecture

This project follows Clean Architecture principles with clear separation of concerns:

```
Claude.Test.API/
├── src/
│   ├── Claude.Test.API/                # API Layer - FastEndpoints
│   ├── Claude.Test.API.Application/    # Application Layer - Business Logic
│   ├── Claude.Test.API.Domain/         # Domain Layer - Entities & Interfaces
│   ├── Claude.Test.API.Infrastructure/ # Infrastructure Layer - Data Access
│   └── Claude.Test.API.Contracts/      # Shared DTOs
└── tests/
    └── Claude.Test.API.Tests/          # Integration Tests
```

## Technology Stack

- **.NET 10.0**
- **FastEndpoints** - Modern alternative to MVC controllers (replaces both controllers AND MediatR)
- **Scalar** - Beautiful, interactive API documentation
- **FluentValidation** - Request validation (integrated with FastEndpoints)
- **xUnit** - Testing framework
- **FluentAssertions** - Fluent test assertions
- **NSubstitute** - Mocking framework

## Key Features

- **Vertical Slice Architecture** - Features organized by business capability
- **Clean Architecture** - Clear separation between layers
- **Service Layer Pattern** - Simple, straightforward business logic organization
- **Integration Tests** - Using WebApplicationFactory
- **Scalar API Documentation** - Modern, interactive API explorer
- **No paid dependencies** - All free, open-source libraries

## Project Structure

### Domain Layer
Contains core business entities and repository interfaces. No dependencies on other layers.

### Application Layer
Contains business logic and services that orchestrate domain operations.

### Infrastructure Layer
Implements repository interfaces and handles data access.

### API Layer
Contains FastEndpoints organized by feature. Each feature is self-contained.

### Contracts Layer
Shared DTOs used across layers for data transfer.

## Getting Started

### Prerequisites
- .NET 10 SDK

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run --project src/Claude.Test.API
```

The API will start and display the URL (usually `https://localhost:5001` or similar).

### Test
```bash
dotnet test
```

### Access API Documentation

**Scalar (Recommended):** `https://localhost:{port}/scalar/v1`

**Swagger UI (Alternative):** `https://localhost:{port}/swagger`

**Scalar Features:**
- 🚀 Modern, beautiful UI
- 🔍 Try endpoints directly in the browser
- 📝 Auto-generated request/response examples
- 💾 Generate code snippets in multiple languages
- 🎨 Dark mode support

## Example Feature: WeatherForecast

The WeatherForecast feature demonstrates the complete vertical slice:

1. **Domain** - `WeatherForecast` entity and `IWeatherForecastRepository` interface
2. **Application** - `WeatherForecastService` for business logic
3. **Infrastructure** - `WeatherForecastRepository` implementation
4. **API** - `GetWeatherForecasts` FastEndpoint
5. **Contracts** - `WeatherForecastResponse` DTO
6. **Tests** - Integration and unit tests

## Adding New Features

1. Create domain entities in `Domain/Entities`
2. Define repository interfaces in `Domain/Repositories`
3. Create services in `Application/{Feature}/Services`
4. Create repository implementations in `Infrastructure/Repositories`
5. Add FastEndpoints in `API/Features/{Feature}`
6. Create DTOs in `Contracts/{Feature}`
7. Write integration tests in `Tests/Features/{Feature}`
8. Write unit tests for services in `Tests/Application/{Feature}`

## Dependency Flow

```
API → Application → Domain
  ↓       ↓
Infrastructure → Domain
```

Infrastructure and API reference Application, but Application only references Domain.
