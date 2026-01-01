# CloudBite Logging Configuration

## Overview

CloudBite uses **Serilog** for comprehensive structured logging with support for multiple outputs (console and file). This guide explains how to configure and use logging.

## Logging Outputs

### 1. Console Output

- **Development**: Debug level with source context
- **Production**: Information level
- Format: `[HH:mm:ss] {Level} {Message}`

### 2. File Output

- **Location**: `logs/` folder (created automatically)
- **Files**:
  - `cloudbite-*.txt` - Production logs (30-day retention)
  - `cloudbite-debug-*.txt` - Development logs (7-day retention)
- **Format**: `{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext} {Message}`

## Log Levels

| Level           | Usage                          | Examples                            |
| --------------- | ------------------------------ | ----------------------------------- |
| **Debug**       | Detailed diagnostic info       | Database queries, method entry/exit |
| **Information** | General information            | API requests, successful operations |
| **Warning**     | Potentially harmful situations | Failed login attempts, missing data |
| **Error**       | Error events                   | Exceptions, API failures            |
| **Fatal**       | Very severe error              | Application shutdown                |

## Configuration Files

### appsettings.json (Production)

```json
"Serilog": {
  "MinimumLevel": {
    "Default": "Information",
    "Override": {
      "Microsoft": "Warning",
      "Microsoft.EntityFrameworkCore": "Debug"
    }
  }
}
```

### appsettings.Development.json (Development)

```json
"Serilog": {
  "MinimumLevel": {
    "Default": "Debug",
    "Override": {
      "Microsoft": "Information",
      "Microsoft.EntityFrameworkCore": "Debug"
    }
  }
}
```

## Using Logging in Your Code

### Inject ILogger in Services/Controllers

```csharp
public class MyService
{
    private readonly ILogger<MyService> _logger;

    public MyService(ILogger<MyService> logger)
    {
        _logger = logger;
    }

    public void DoSomething()
    {
        _logger.LogInformation("Operation completed");
        _logger.LogError(ex, "An error occurred");
    }
}
```

## Log Examples

### API Requests

```
[10:42:15] INF HTTP Request: POST /api/tenants/register - Client: 127.0.0.1
[10:42:16] INF HTTP Response: POST /api/tenants/register - Status: 201
```

### Database Operations

```
[10:42:15] DBG Current tenant ID retrieved: 550e8400-e29b-41d4-a716-446655440000
[10:42:16] DBG Creating tenant schema: tenant_rashik_pizza
```

### Authentication

```
[10:42:17] INF Login attempt for email: admin@example.com
[10:42:18] INF User 550e8400-e29b-41d4-a716-446655440001 (admin@example.com) logged in successfully
```

### Error Handling

```
[10:42:19] ERR API Error: POST /api/tenants | Status: BadRequest | CorrelationId: 0HN7JFHBLH3BM:00000001
         Subdomain already exists: rashik-pizza
```

## Troubleshooting API Failures

When an API request fails, check the logs in this order:

1. **Console Output** - Immediate feedback during development
2. **logs/cloudbite-\*.txt** - Detailed error traces with timestamps
3. **Response Body** - Includes `traceId` that matches log entries

### Example Error Response

```json
{
  "error": "Subdomain already taken",
  "statusCode": 400,
  "timestamp": "2026-01-01T10:42:20Z",
  "path": "/api/tenants/register",
  "traceId": "0HN7JFHBLH3BM:00000001",
  "details": null
}
```

## Launch Settings

### Development Profile

```json
"CloudBite": {
  "commandName": "Project",
  "environmentVariables": {
    "ASPNETCORE_ENVIRONMENT": "Development"
  },
  "applicationUrl": "https://localhost:5001;http://localhost:5000"
}
```

- Uses `appsettings.Development.json`
- Debug-level logging enabled
- Swagger UI available at `http://localhost:5000`

### Production Profile

```json
"CloudBite-Production": {
  "commandName": "Project",
  "environmentVariables": {
    "ASPNETCORE_ENVIRONMENT": "Production"
  },
  "applicationUrl": "http://+:80"
}
```

- Uses `appsettings.json`
- Information-level logging
- No Swagger UI

## Key Endpoints for Testing

```bash
# Health check
curl http://localhost:5000/health

# Register tenant (POST)
curl -X POST http://localhost:5000/api/tenants/register \
  -H "Content-Type: application/json" \
  -d '{
    "name": "My Restaurant",
    "subdomain": "my-restaurant",
    "ownerEmail": "owner@example.com",
    "ownerPassword": "SecurePassword123!"
  }'

# Login user (POST)
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "owner@example.com",
    "password": "SecurePassword123!"
  }'
```

## Best Practices

✅ **DO:**

- Log at appropriate levels (Debug for internal flow, Info for business events)
- Include relevant context (User ID, Tenant ID, Request Path)
- Log exceptions with full details
- Use structured logging properties

❌ **DON'T:**

- Log sensitive data (passwords, credit cards)
- Use generic messages like "Error occurred"
- Ignore exceptions without logging
- Log too frequently in loops

## Viewing Logs

### In Development

Logs appear in the console immediately as your app runs.

### In Production

Check the `logs/` folder:

```bash
# View latest log file
tail -f logs/cloudbite-2026-01-01.txt

# Search for errors
grep "ERR\|Error" logs/cloudbite-2026-01-01.txt

# Count log entries by level
grep -c "\[ERR\]" logs/cloudbite-2026-01-01.txt
grep -c "\[INF\]" logs/cloudbite-2026-01-01.txt
```

## Correlation IDs

Every request gets a unique `TraceIdentifier` that appears in logs and error responses. Use this ID to trace the full request lifecycle across multiple log entries.
