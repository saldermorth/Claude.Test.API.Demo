# Troubleshooting Guide

## Scalar Not Loading

If Scalar shows "Document 'v1' could not be loaded", try these solutions:

### Solution 1: Access Correct URLs

Make sure you're using the correct URLs when the app is running:

- **Scalar:** `https://localhost:{port}/scalar/v1`
- **Swagger UI:** `https://localhost:{port}/swagger`
- **OpenAPI JSON:** `https://localhost:{port}/swagger/v1/swagger.json`

Replace `{port}` with your actual port (usually 5001 for HTTPS or 5000 for HTTP).

### Solution 2: Check the App is Running

1. Start the API:
   ```bash
   dotnet run --project src/Claude.Test.API
   ```

2. Look for output like:
   ```
   Now listening on: https://localhost:5001
   Now listening on: http://localhost:5000
   ```

3. Use the port shown in the output.

### Solution 3: Use HTTP Instead

If HTTPS has certificate issues, try HTTP:
- `http://localhost:5000/scalar/v1`

### Solution 4: Check OpenAPI Document Directly

1. Navigate to: `https://localhost:{port}/swagger/v1/swagger.json`
2. You should see JSON output with your API definition
3. If this doesn't load, FastEndpoints may not be configured correctly

### Solution 5: Clear Browser Cache

Sometimes browsers cache the OpenAPI document:
1. Open Developer Tools (F12)
2. Right-click refresh button
3. Select "Empty Cache and Hard Reload"

## Port Already in Use

If you see: `Failed to bind to address http://127.0.0.1:5165: address already in use`

### Solution:
1. Kill any running instances:
   ```bash
   # On Windows
   netstat -ano | findstr :5165
   taskkill /PID {process_id} /F

   # On macOS/Linux
   lsof -ti:5165 | xargs kill -9
   ```

2. Or change the port in `Properties/launchSettings.json`

## Tests Failing

If tests fail, check:

1. **Build errors first:**
   ```bash
   dotnet build
   ```

2. **Run tests with verbose output:**
   ```bash
   dotnet test --verbosity detailed
   ```

3. **Check test-specific errors** in the output

## SSL Certificate Errors

If you see SSL/HTTPS certificate errors:

### Windows:
```bash
dotnet dev-certs https --trust
```

### macOS:
```bash
dotnet dev-certs https --trust
```

### Linux:
Certificate trust varies by distribution. Consider using HTTP for development:
- Change `launchSettings.json` to use HTTP only
- Access via `http://localhost:5000`

## Package Restore Issues

If packages won't restore:

```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Restore packages
dotnet restore

# Rebuild
dotnet build
```

## FastEndpoints Not Finding Endpoints

If endpoints don't appear in Scalar/Swagger:

1. **Check endpoint location** - Must be in assembly with `AddFastEndpoints()`
2. **Verify Configure() is called:**
   ```csharp
   public override void Configure()
   {
       Get("/your-endpoint");
       AllowAnonymous();
   }
   ```

3. **Check for build errors** in the Features folder

## Project Structure Issues

If you get namespace errors:

1. **Verify project references:**
   ```bash
   dotnet sln list
   ```

2. **Check all projects are in solution:**
   - Claude.Test.API
   - Claude.Test.API.Application
   - Claude.Test.API.Domain
   - Claude.Test.API.Infrastructure
   - Claude.Test.API.Contracts
   - Claude.Test.API.Tests

3. **Restore and rebuild:**
   ```bash
   dotnet clean
   dotnet restore
   dotnet build
   ```

## Still Having Issues?

1. **Check the logs** - Look at console output when running the app
2. **Verify versions** - Ensure all projects target .NET 10
3. **Review configurations** - Check [Program.cs](src/Claude.Test.API/Program.cs)
4. **Start fresh** - Clone the repository again if needed

## Useful Commands

```bash
# Full clean and rebuild
dotnet clean && dotnet restore && dotnet build

# Run with verbose logging
dotnet run --project src/Claude.Test.API --verbosity detailed

# Test specific project
dotnet test tests/Claude.Test.API.Tests

# List all packages
dotnet list package

# Update packages
dotnet restore --force
```

## Getting Help

If problems persist:

1. Check the documentation:
   - [README.md](README.md)
   - [GETTING_STARTED.md](GETTING_STARTED.md)
   - [SCALAR_GUIDE.md](SCALAR_GUIDE.md)

2. Review the example code in WeatherForecast feature

3. Ensure all prerequisites are installed:
   - .NET 10 SDK
   - Your IDE of choice
