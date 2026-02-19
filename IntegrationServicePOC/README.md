# Integration Service POC

A complete ASP.NET Core Web API project that implements an Integration Service acting as an adapter between an Application Layer and an IICS layer using event-driven communication with an in-memory message bus.

## Architecture Overview

```
Application → Integration Service → Message Bus → Integration Handler → IICS API → Publish Response Event
```

## Features

- **Event-Driven Architecture**: Uses an in-memory message bus for asynchronous communication
- **Background Processing**: BackgroundService handles integration events asynchronously  
- **Retry Logic**: Automatic retry with exponential backoff (up to 3 attempts)
- **Idempotency**: Prevents duplicate processing of the same correlation ID
- **Status Tracking**: Real-time status updates (Pending → Processing → Completed/Failed)
- **IICS Simulation**: Uses JSONPlaceholder API to simulate IICS integration
- **Comprehensive Logging**: Detailed logging throughout the integration flow

## Project Structure

```
├── Controllers/
│   └── IntegrationController.cs    # API endpoints for integration and status
├── Events/
│   └── IntegrationEvents.cs        # Event definitions (MemberCreatedEvent, MemberSyncedEvent)
├── Handlers/
│   └── MemberIntegrationHandler.cs # Background service for event processing
├── Messaging/
│   └── InMemoryMessageBus.cs       # Message bus implementation
├── Models/
│   └── MemberRequest.cs            # Request/Response models and enums
├── Services/
│   ├── IicsClient.cs               # IICS integration service
│   └── IntegrationStatusService.cs # Status management service
└── Program.cs                      # Application startup and DI configuration
```

## API Endpoints

### 1. Trigger Integration
```http
POST /api/integration/member
Content-Type: application/json

{
    "memberId": "M123",
    "firstName": "John",
    "lastName": "Doe"
}
```

**Response:**
```json
{
    "correlationId": "guid",
    "status": "Pending"
}
```

### 2. Get Integration Status
```http
GET /api/integration/status/{correlationId}
```

**Response:**
```json
{
    "correlationId": "guid",
    "status": "Completed",
    "message": "Successfully synced with IICS"
}
```

**Possible Statuses:**
- `Pending`: Initial state
- `Processing`: Background handler is processing
- `Completed`: Successfully integrated with IICS
- `Failed`: Failed after retry attempts

### 3. Health Check
```http
GET /api/health
```

**Response:**
```json
{
    "status": "OK",
    "timestamp": "2026-02-12T10:30:00Z"
}
```

## How to Run

### Prerequisites
- .NET 8 SDK or later
- Visual Studio Code or Visual Studio

### Steps

1. **Navigate to the project directory:**
   ```bash
   cd IntegrationServicePOC
   ```

2. **Restore packages:**
   ```bash
   dotnet restore
   ```

3. **Build the project:**
   ```bash
   dotnet build
   ```

4. **Run the application:**
   ```bash
   dotnet run
   ```

5. **Access the application:**
   - Swagger UI: `https://localhost:7100/swagger`
   - API Base: `https://localhost:7100/api`

## Testing the Integration Flow

### Success Flow
1. **Trigger Integration:**
   ```bash
   curl -X POST "https://localhost:7100/api/integration/member" \
        -H "Content-Type: application/json" \
        -d '{"memberId": "M123", "firstName": "John", "lastName": "Doe"}'
   ```

2. **Check Status (use correlationId from previous response):**
   ```bash
   curl -X GET "https://localhost:7100/api/integration/status/{correlationId}"
   ```

3. **Monitor logs** to see the complete flow:
   - Event published
   - Background handler processing
   - IICS call
   - Status updates
   - Completion event

### Failure Flow (for testing retry logic)
Use `memberId: "FAIL"` to simulate IICS failures and test the retry mechanism.

## Key Implementation Details

### Message Bus
- **Interface**: `IMessageBus` with `PublishAsync<T>` and `Subscribe<T>` methods
- **Implementation**: Thread-safe in-memory bus using `ConcurrentDictionary`
- **Features**: Support for multiple subscribers per event type

### Event Processing
- **Asynchronous**: Background service processes events without blocking API calls
- **Retry Logic**: Exponential backoff with configurable retry attempts
- **Idempotency**: Tracks processed correlation IDs to prevent duplicates

### IICS Integration
- **Simulation**: Uses JSONPlaceholder API for realistic HTTP calls
- **Testing**: Use `memberId: "FAIL"` to simulate failures
- **Timeout**: 30-second HTTP client timeout

### Status Management
- **Thread-Safe**: Uses `ConcurrentDictionary` for status storage
- **Real-Time**: Status updates are immediately available via API

## Development Notes

- **No Database**: Everything is stored in memory for simplicity
- **No External Dependencies**: Self-contained except for the test IICS endpoint
- **Production Ready Structure**: Follows clean architecture principles
- **Comprehensive Logging**: Full visibility into the integration process
- **Error Handling**: Robust exception handling with detailed error messages

## Monitoring and Logs

The application provides detailed logging for:
- API requests and responses
- Event publishing and consumption
- IICS integration calls
- Retry attempts and failures
- Status changes

Monitor the console output when running to see the complete integration flow in action.