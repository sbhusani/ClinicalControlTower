# Project Structure & Organization

## Folder Structure

```
├── Controllers/           # API controllers for HTTP endpoints
├── Data/                 # Entity Framework DbContext and data access
├── Hubs/                 # SignalR hubs for real-time communication
├── Models/               # Domain models and data transfer objects
│   └── Domain/           # Core business entities
├── Services/             # Business logic and service implementations
├── bin/                  # Build output (auto-generated)
├── obj/                  # Build artifacts (auto-generated)
└── Program.cs            # Application entry point and configuration
```

## Naming Conventions

### Controllers
- **Pattern**: `{Entity}Controller.cs` (e.g., `SupplyChainController.cs`)
- **Route**: `[Route("api/[controller]")]`
- **Methods**: RESTful naming (Get, Post, Put, Delete) with descriptive suffixes

### Services
- **Interfaces**: `I{Service}Service.cs` (e.g., `ISupplyChainAnalyticsService.cs`)
- **Implementations**: `{Service}Service.cs` (e.g., `SupplyChainAnalyticsService.cs`)
- **Registration**: Constructor injection via built-in DI container

### Models
- **Domain Models**: Located in `Models/Domain/` folder
- **DTOs**: Co-located with domain models or in separate folders as needed
- **Enums**: Defined within the same file as related entities

### Database Context
- **Context**: `ClinicalControlTowerContext.cs` in `Data/` folder
- **DbSets**: Plural entity names (e.g., `ClinicalTrials`, `InventoryItems`)
- **Configuration**: Fluent API in `OnModelCreating` method

## Code Organization Patterns

### Entity Relationships
- **Foreign Keys**: Explicit foreign key properties with navigation properties
- **Cascade Behavior**: Configured via Fluent API (Restrict for critical relationships)
- **Indexes**: Performance indexes on frequently queried fields

### Service Layer
- **Async/Await**: All service methods are asynchronous
- **Error Handling**: Try-catch blocks with structured logging
- **Dependency Injection**: Constructor injection for all dependencies

### API Controllers
- **Action Results**: Typed action results (`ActionResult<T>`)
- **HTTP Status Codes**: Proper status codes (200, 400, 404, 500)
- **Logging**: Structured logging with correlation IDs
- **Exception Handling**: Consistent error responses

## File Naming
- **Pascal Case**: All C# files use PascalCase
- **Descriptive Names**: Clear, business-domain focused naming
- **Suffixes**: Appropriate suffixes (Controller, Service, Context, etc.)