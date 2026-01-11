# Scalar API Documentation Guide

## What is Scalar?

Scalar is a modern, beautiful API documentation tool that replaces Swagger UI. It provides a better developer experience for testing and exploring your API.

## Access Scalar

When running the application in development mode:

```bash
dotnet run --project src/Claude.Test.API
```

Navigate to: **`https://localhost:{port}/scalar/v1`**

For example: `https://localhost:5001/scalar/v1`

## Features

### 1. Beautiful, Modern UI
- Clean, intuitive interface
- Purple theme (configurable)
- Dark mode support
- Responsive design

### 2. Interactive API Testing
- Try endpoints directly in the browser
- Edit request parameters
- View real-time responses
- Copy response data

### 3. Code Generation
- Generate HTTP client code in multiple languages:
  - C# (HttpClient)
  - JavaScript (fetch, axios)
  - cURL
  - Python
  - Go
  - And many more!

### 4. Auto-Generated Documentation
- Request/response schemas
- Example values
- Parameter descriptions
- Response status codes

## How to Use Scalar

### Testing an Endpoint

1. **Open Scalar** - Navigate to the Scalar URL in your browser
2. **Select Endpoint** - Click on the endpoint you want to test (e.g., `GET /weatherforecast`)
3. **Click "Send"** - Execute the request
4. **View Response** - See the response data, headers, and status code

### Generate Code Snippets

1. **Open an endpoint** in Scalar
2. **Click "Code"** or similar button
3. **Select language** (C#, JavaScript, etc.)
4. **Copy the code** to use in your application

### Example: Testing WeatherForecast Endpoint

1. Open: `https://localhost:5001/scalar/v1`
2. Find: `GET /weatherforecast`
3. Click: "Send Request"
4. View: JSON response with weather data

## Configuration

The Scalar configuration is in [Program.cs](src/Claude.Test.API/Program.cs):

```csharp
app.MapScalarApiReference(options =>
{
    options.WithTitle("Claude Test API")
           .WithTheme(ScalarTheme.Purple)
           .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
});
```

### Available Themes
- `ScalarTheme.Purple` (default)
- `ScalarTheme.Blue`
- `ScalarTheme.Green`
- `ScalarTheme.Orange`
- `ScalarTheme.Default`

### Available HTTP Clients
- `ScalarClient.HttpClient` (C# HttpClient)
- `ScalarClient.RestSharp`
- `ScalarClient.Axios` (JavaScript)
- `ScalarClient.Fetch` (JavaScript)

## Scalar vs Swagger UI

| Feature | Scalar | Swagger UI |
|---------|--------|------------|
| UI Design | Modern, beautiful | Dated |
| Performance | Fast | Slower |
| Code Generation | Multiple languages | Limited |
| Dark Mode | Built-in | Requires customization |
| Try API | Intuitive | Functional but basic |
| Mobile Support | Excellent | Limited |

## Production Considerations

In production, you might want to:

1. **Disable Scalar** - Only enable in development
2. **Secure the endpoint** - Add authentication
3. **Use separate domain** - Host docs separately

Current setup (development only):
```csharp
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
```

## Additional Resources

- [Scalar Documentation](https://github.com/scalar/scalar)
- [Scalar.AspNetCore NuGet](https://www.nuget.org/packages/Scalar.AspNetCore)
- [OpenAPI Specification](https://swagger.io/specification/)

## Tips

1. **Bookmark the URL** - Save the Scalar URL for quick access
2. **Use code generation** - Copy generated code snippets for client apps
3. **Test as you develop** - Keep Scalar open while building endpoints
4. **Share with team** - Great for API documentation and onboarding
5. **Export OpenAPI spec** - Available at `/openapi/v1.json`

## Keyboard Shortcuts

- `Ctrl/Cmd + K` - Search endpoints
- `Ctrl/Cmd + Enter` - Send request
- `Esc` - Close modal

Enjoy testing your API with Scalar! 🚀
