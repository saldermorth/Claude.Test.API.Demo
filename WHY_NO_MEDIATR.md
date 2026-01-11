# Why No MediatR?

## The Problem with MediatR

1. **MediatR is now a paid package** - Requires a commercial license for production use
2. **FastEndpoints already replaces MediatR** - FastEndpoints was designed to replace both Controllers AND MediatR
3. **Unnecessary abstraction** - Adds complexity without significant benefit in most cases
4. **Extra layer of indirection** - Request → Endpoint → MediatR → Handler → Service → Repository

## The FastEndpoints Approach

FastEndpoints eliminates the need for MediatR by providing:

- **Direct endpoint handling** - Each endpoint is a self-contained handler
- **Built-in dependency injection** - Services injected directly into endpoints
- **Less ceremony** - No need for separate command/query classes and handlers
- **Better performance** - One less layer of abstraction

## Architecture Comparison

### With MediatR (Old)
```
HTTP Request
  ↓
FastEndpoint
  ↓
MediatR.Send(Query)
  ↓
QueryHandler
  ↓
Service/Repository
  ↓
Response
```

### Without MediatR (Current)
```
HTTP Request
  ↓
FastEndpoint
  ↓
Service
  ↓
Repository
  ↓
Response
```

## Code Example Comparison

### With MediatR
```csharp
// Query
public record GetWeatherForecastsQuery : IRequest<IEnumerable<WeatherForecastResponse>>;

// Handler
public class GetWeatherForecastsQueryHandler : IRequestHandler<GetWeatherForecastsQuery, IEnumerable<WeatherForecastResponse>>
{
    private readonly IWeatherForecastRepository _repository;

    public async Task<IEnumerable<WeatherForecastResponse>> Handle(GetWeatherForecastsQuery request, CancellationToken ct)
    {
        // Implementation
    }
}

// Endpoint
public class GetWeatherForecasts : EndpointWithoutRequest
{
    public required IMediator Mediator { get; init; }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var result = await Mediator.Send(new GetWeatherForecastsQuery(), ct);
        Response = result;
    }
}
```

### Without MediatR (Cleaner)
```csharp
// Service
public class WeatherForecastService
{
    private readonly IWeatherForecastRepository _repository;

    public async Task<IEnumerable<WeatherForecastResponse>> GetAllAsync(CancellationToken ct)
    {
        // Implementation
    }
}

// Endpoint
public class GetWeatherForecasts : EndpointWithoutRequest<IEnumerable<WeatherForecastResponse>>
{
    public required WeatherForecastService Service { get; init; }

    public override async Task HandleAsync(CancellationToken ct)
    {
        Response = await Service.GetAllAsync(ct);
    }
}
```

## When You Might Still Want MediatR

MediatR can be useful in specific scenarios:

1. **Cross-cutting concerns** - Pipeline behaviors for logging, validation, caching
2. **Event-driven architecture** - Domain events and notifications
3. **Legacy codebase** - Already heavily invested in MediatR
4. **Large teams** - Enforcing a consistent pattern across many developers

## Our Approach

For this ERP application, we use:

1. **Service Layer** - Business logic in service classes
2. **FastEndpoints** - Direct service injection
3. **Repository Pattern** - Data access abstraction
4. **Clean Architecture** - Clear separation of concerns

This gives us:
- ✅ Simpler code
- ✅ Fewer dependencies
- ✅ Better performance
- ✅ No licensing costs
- ✅ Easier to understand and maintain

## Alternative: Direct Repository Access

For even simpler scenarios, you can inject repositories directly into endpoints:

```csharp
public class GetWeatherForecasts : EndpointWithoutRequest<IEnumerable<WeatherForecastResponse>>
{
    public required IWeatherForecastRepository Repository { get; init; }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var forecasts = await Repository.GetAllAsync(ct);
        Response = forecasts.Select(f => new WeatherForecastResponse { /* mapping */ });
    }
}
```

Choose the level of abstraction that fits your needs:
- **Endpoint → Repository** - Simplest, for CRUD operations
- **Endpoint → Service → Repository** - Better for business logic
- **Endpoint → MediatR → Handler → Service** - Most complex, rarely needed

## Conclusion

FastEndpoints was created specifically to eliminate the need for both Controllers and MediatR. Using MediatR with FastEndpoints defeats the purpose and adds unnecessary complexity. Stick with FastEndpoints' built-in patterns for a simpler, more maintainable codebase.
