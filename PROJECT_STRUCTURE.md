# Project Structure

## Solution Overview

```
Claude.Test.API.sln
├── src/
│   ├── Claude.Test.API/                         # API Layer
│   │   ├── Features/
│   │   │   └── WeatherForecasts/
│   │   │       └── GetWeatherForecasts.cs       # FastEndpoint
│   │   └── Program.cs                           # Application entry point
│   │
│   ├── Claude.Test.API.Application/             # Application Layer
│   │   ├── WeatherForecasts/
│   │   │   └── Services/
│   │   │       └── WeatherForecastService.cs    # Business logic service
│   │   └── DependencyInjection.cs
│   │
│   ├── Claude.Test.API.Domain/                  # Domain Layer
│   │   ├── Entities/
│   │   │   └── WeatherForecast.cs               # Domain entity
│   │   └── Repositories/
│   │       └── IWeatherForecastRepository.cs    # Repository interface
│   │
│   ├── Claude.Test.API.Infrastructure/          # Infrastructure Layer
│   │   ├── Repositories/
│   │   │   └── WeatherForecastRepository.cs     # Repository implementation
│   │   └── DependencyInjection.cs
│   │
│   └── Claude.Test.API.Contracts/               # Contracts Layer
│       └── WeatherForecast/
│           └── WeatherForecastResponse.cs       # Response DTO
│
└── tests/
    └── Claude.Test.API.Tests/                   # Test Project
        ├── Features/
        │   └── WeatherForecasts/
        │       └── GetWeatherForecastsTests.cs  # Integration tests
        └── Application/
            └── WeatherForecasts/
                └── WeatherForecastServiceTests.cs  # Unit tests
```

## Layer Responsibilities

### Domain Layer (No Dependencies)
- Core business entities
- Repository interfaces
- Domain logic and rules
- Value objects

### Application Layer (Depends on: Domain)
- Business logic services
- Data transformation (Entity to DTO mapping)
- Service orchestration
- Validation rules (with FluentValidation)

### Infrastructure Layer (Depends on: Domain, Application)
- Repository implementations
- Database context
- External service integrations
- Third-party API clients
- File system access

### API Layer (Depends on: Application, Infrastructure)
- FastEndpoints
- API configuration
- Middleware setup
- Dependency injection setup

### Contracts Layer (No Dependencies)
- Shared DTOs
- Request/Response models
- Can be shared between client and server

## Testing Strategy

### Integration Tests
Test the complete API endpoint flow:
- HTTP requests/responses
- Endpoint behavior
- Authentication/Authorization
- Validation

### Unit Tests
Test business logic in isolation:
- Service classes
- Domain logic
- Validators
- Use mocks for dependencies (NSubstitute)

## Key Files

| File | Purpose |
|------|---------|
| [Program.cs](src/Claude.Test.API/Program.cs) | Application entry point, DI configuration |
| [GetWeatherForecasts.cs](src/Claude.Test.API/Features/WeatherForecasts/GetWeatherForecasts.cs) | FastEndpoint example |
| [WeatherForecastService.cs](src/Claude.Test.API.Application/WeatherForecasts/Services/WeatherForecastService.cs) | Business logic service |
| [WeatherForecast.cs](src/Claude.Test.API.Domain/Entities/WeatherForecast.cs) | Domain entity |
| [IWeatherForecastRepository.cs](src/Claude.Test.API.Domain/Repositories/IWeatherForecastRepository.cs) | Repository contract |
| [WeatherForecastRepository.cs](src/Claude.Test.API.Infrastructure/Repositories/WeatherForecastRepository.cs) | Repository implementation |

## Commands

```bash
# Build
dotnet build

# Run
dotnet run --project src/Claude.Test.API

# Test
dotnet test

# Add new package to API
dotnet add src/Claude.Test.API package PackageName

# Add new project reference
dotnet add src/ProjectA reference src/ProjectB
```
