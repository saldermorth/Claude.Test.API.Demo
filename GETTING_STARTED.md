# Getting Started with Claude Test API

## Quick Start

### 1. Build the Project
```bash
dotnet build
```

### 2. Run the Tests
```bash
dotnet test
```

Expected output: **7 tests passing**

### 3. Run the API
```bash
dotnet run --project src/Claude.Test.API
```

The application will start and show you the URL, typically:
```
Now listening on: https://localhost:5001
Now listening on: http://localhost:5000
```

### 4. Access the Interactive API Documentation

Open your browser and navigate to:

**`https://localhost:5001/scalar/v1`**

You'll see a beautiful, modern API documentation interface where you can:
- Browse all endpoints
- Try API calls directly
- View request/response schemas
- Generate code snippets

### 5. Test the WeatherForecast Endpoint

In Scalar:
1. Find the `GET /weatherforecast` endpoint
2. Click "Send Request"
3. See the response with 5 weather forecasts

Or use curl:
```bash
curl -k https://localhost:5001/weatherforecast
```

## What's Included

### Project Structure
```
Claude.Test.API/
├── src/
│   ├── Claude.Test.API/           # API endpoints (FastEndpoints)
│   ├── Claude.Test.API.Application/  # Services & business logic
│   ├── Claude.Test.API.Domain/       # Entities & interfaces
│   ├── Claude.Test.API.Infrastructure/  # Repository implementations
│   └── Claude.Test.API.Contracts/    # DTOs
└── tests/
    └── Claude.Test.API.Tests/     # Integration & unit tests
```

### Key Features
- ✅ FastEndpoints (no controllers, no MediatR)
- ✅ Clean Architecture
- ✅ Vertical Slice organization
- ✅ Scalar interactive documentation
- ✅ Comprehensive tests
- ✅ No paid dependencies

## Example Feature: WeatherForecast

The project includes a complete example feature showing the full architecture:

### 1. Domain Layer
- **Entity**: [WeatherForecast.cs](src/Claude.Test.API.Domain/Entities/WeatherForecast.cs)
- **Interface**: [IWeatherForecastRepository.cs](src/Claude.Test.API.Domain/Repositories/IWeatherForecastRepository.cs)

### 2. Application Layer
- **Service**: [WeatherForecastService.cs](src/Claude.Test.API.Application/WeatherForecasts/Services/WeatherForecastService.cs)
  - Maps domain entities to DTOs
  - Contains business logic

### 3. Infrastructure Layer
- **Repository**: [WeatherForecastRepository.cs](src/Claude.Test.API.Infrastructure/Repositories/WeatherForecastRepository.cs)
  - In-memory implementation (for demo)
  - Replace with EF Core for real data

### 4. API Layer
- **Endpoint**: [GetWeatherForecasts.cs](src/Claude.Test.API/Features/WeatherForecasts/GetWeatherForecasts.cs)
  - FastEndpoint implementation
  - Direct service injection

### 5. Contracts Layer
- **DTO**: [WeatherForecastResponse.cs](src/Claude.Test.API.Contracts/WeatherForecast/WeatherForecastResponse.cs)
  - Response model

### 6. Tests
- **Integration**: [GetWeatherForecastsTests.cs](tests/Claude.Test.API.Tests/Features/WeatherForecasts/GetWeatherForecastsTests.cs)
  - Full API testing
- **Unit**: [WeatherForecastServiceTests.cs](tests/Claude.Test.API.Tests/Application/WeatherForecasts/WeatherForecastServiceTests.cs)
  - Service logic testing

## Adding Your First Feature

Let's say you want to add a "Products" feature:

### 1. Domain Layer
```csharp
// src/Claude.Test.API.Domain/Entities/Product.cs
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}

// src/Claude.Test.API.Domain/Repositories/IProductRepository.cs
public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default);
}
```

### 2. Contracts Layer
```csharp
// src/Claude.Test.API.Contracts/Products/ProductResponse.cs
public class ProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}
```

### 3. Application Layer
```csharp
// src/Claude.Test.API.Application/Products/Services/ProductService.cs
public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProductResponse>> GetAllAsync(CancellationToken ct)
    {
        var products = await _repository.GetAllAsync(ct);
        return products.Select(p => new ProductResponse
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price
        });
    }
}

// Register in DependencyInjection.cs
services.AddScoped<ProductService>();
```

### 4. Infrastructure Layer
```csharp
// src/Claude.Test.API.Infrastructure/Repositories/ProductRepository.cs
public class ProductRepository : IProductRepository
{
    public Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default)
    {
        // Implementation
    }
}

// Register in DependencyInjection.cs
services.AddScoped<IProductRepository, ProductRepository>();
```

### 5. API Layer
```csharp
// src/Claude.Test.API/Features/Products/GetProducts.cs
public class GetProducts : EndpointWithoutRequest<IEnumerable<ProductResponse>>
{
    public required ProductService Service { get; init; }

    public override void Configure()
    {
        Get("/products");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        Response = await Service.GetAllAsync(ct);
    }
}
```

### 6. Test
```csharp
// tests/Claude.Test.API.Tests/Features/Products/GetProductsTests.cs
public class GetProductsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public GetProductsTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetProducts_ShouldReturnOk()
    {
        var response = await _client.GetAsync("/products");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
```

## Next Steps

1. **Read the documentation**:
   - [README.md](README.md) - Overview
   - [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md) - Detailed structure
   - [WHY_NO_MEDIATR.md](WHY_NO_MEDIATR.md) - Architectural decisions
   - [SCALAR_GUIDE.md](SCALAR_GUIDE.md) - API documentation

2. **Explore the code**:
   - Start with [Program.cs](src/Claude.Test.API/Program.cs)
   - Look at the WeatherForecast feature
   - Run the tests

3. **Add your features**:
   - Follow the vertical slice pattern
   - Keep layers separated
   - Write tests

4. **Add a database**:
   - Install Entity Framework Core
   - Create DbContext
   - Update repositories

## Common Commands

```bash
# Build
dotnet build

# Run
dotnet run --project src/Claude.Test.API

# Test
dotnet test

# Test with verbose output
dotnet test --verbosity detailed

# Add a package to API project
dotnet add src/Claude.Test.API package PackageName

# Create a new project in solution
dotnet new classlib -n Claude.Test.API.NewProject -o src/Claude.Test.API.NewProject
dotnet sln add src/Claude.Test.API.NewProject
```

## Questions?

Check the documentation files or explore the example WeatherForecast feature to see how everything works together.

Happy coding! 🚀
