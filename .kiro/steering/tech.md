# Technology Stack & Build System

## Framework & Runtime
- **.NET 8.0**: Latest LTS version with web API capabilities
- **ASP.NET Core**: Web API framework with built-in dependency injection
- **Entity Framework Core 8.0**: ORM with SQL Server provider
- **SignalR**: Real-time communication for live updates and notifications

## Key Libraries & Packages
- **Microsoft.ML 3.0.1**: Machine learning capabilities for predictive analytics
- **AutoMapper 12.0.1**: Object-to-object mapping
- **FluentValidation 11.3.0**: Input validation with fluent syntax
- **Serilog**: Structured logging framework
- **Swashbuckle (Swagger)**: API documentation and testing interface

## Database
- **SQL Server**: Primary data store with Entity Framework Core migrations
- **Precision Configuration**: Decimal fields configured for temperature/humidity (5,2) and rates (5,4)
- **Performance Indexes**: Optimized queries on ProductCode, BatchNumber, TrackingNumber, etc.

## Architecture Patterns
- **Repository Pattern**: Implemented via Entity Framework DbContext
- **Service Layer**: Business logic separated into dedicated service classes
- **Interface Segregation**: All services implement specific interfaces (ISupplyChainAnalyticsService, IRealTimeTrackingService)
- **Dependency Injection**: Constructor injection throughout the application

## Common Commands

### Build & Run
```bash
dotnet build
dotnet run
```

### Database Operations
```bash
dotnet ef migrations add <MigrationName>
dotnet ef database update
```

### Testing
```bash
dotnet test
```

## Configuration Notes
- **Nullable Reference Types**: Enabled project-wide
- **Implicit Usings**: Enabled for cleaner code
- **Root Namespace**: ClinicalControlTower
- **Assembly Name**: ClinicalControlTower