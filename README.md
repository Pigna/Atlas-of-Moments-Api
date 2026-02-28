# Atlas of Moments API

A RESTful API for managing personal timelines, moments, media, and location-based memories. The Atlas of Moments application allows users to create, organize, and share life moments with rich media, actors, tags, and geographic context.

## 📋 Project Overview

Atlas of Moments is a comprehensive timeline and moment management system that enables users to:
- Create and manage personal timelines
- Document moments with rich details (title, description, location, date/time)
- Attach media (images/videos) to moments with tagged actors
- Organize moments on custom maps with components
- Tag moments with actors and custom tags
- Control privacy settings for timelines and moments
- Share and preserve memories in a structured, searchable format

## 🏗️ Architecture

The project follows **Clean Architecture** principles with a clear separation of concerns:

```
Atlas-of-Moments-Api/
├── AtlasOfMoments.Api/          # API Layer - Controllers and HTTP handling
├── AtlasOfMoments.Core/         # Core Layer - Business logic and handlers
├── AtlasOfMoments.Database/     # Database Layer - EF Core models and DbContext
└── ResultWrapper/               # Shared - Result wrapper for operation outcomes
```

### Design Patterns

- **CQRS (Command Query Responsibility Segregation)** via Mediator pattern
- **Repository Pattern** via Entity Framework Core DbContext
- **Clean Architecture** with dependency inversion
- **Result Pattern** using `WrappedResult<TSuccess, TError>`

## 🛠️ Technologies & Frameworks

### Core Framework
- **.NET 10.0** - Latest .NET platform
- **ASP.NET Core 10.0** - Web API framework
- **C# 14** - Programming language with latest features

### Database & ORM
- **PostgreSQL** - Primary database
- **Entity Framework Core 10.0** - ORM with code-first approach
- **Npgsql** - PostgreSQL provider for EF Core

### Libraries & Packages
- **Mediator** (v3.0.1) - CQRS implementation with source generators
- **FluentValidation** (v11.9.0/12.1.1) - Request validation
- **Serilog** (v4.2.0) - Structured logging
- **Scalar.AspNetCore** (v2.12.40) - API documentation UI
- **Refit** (v9.0.2) - Type-safe HTTP client

### Development Tools
- **Roslyn Analyzers** - Code quality and style enforcement
- **Docker** - Containerization support

## 🚀 Getting Started

### Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL 17](https://www.postgresql.org/download/) (or use Docker)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (optional, for containerized setup)

### Option 1: Running with Docker Compose (Recommended)

The easiest way to run the entire stack:

```bash
# Start all services (API + PostgreSQL + Seq logging)
docker-compose up -d

# View logs
docker-compose logs -f api

# Stop services
docker-compose down
```

**Services will be available at:**
- API: http://localhost:5000
- API Documentation: http://localhost:5000/scalar/v1
- Seq Logging: http://localhost:5341
- PostgreSQL: localhost:5432

### Option 2: Running Locally

#### 1. Set Up User Secrets

The application uses .NET User Secrets for sensitive configuration:

```bash
# Navigate to the API project
cd AtlasOfMoments.Api

# Initialize user secrets (already configured with ID: atlas-of-moments-api)
dotnet user-secrets init

# Set the database connection string
dotnet user-secrets set "ConnectionStrings:MomentDbContext" "Host=localhost;Port=5432;Database=AtlasOfMoments;Username=your_username;Password=your_password"

# Optional: Set Seq logging URL
dotnet user-secrets set "Serilog:WriteTo:0:Args:serverUrl" "http://localhost:5341"
```

#### 2. Set Up PostgreSQL Database

**Option A: Using Docker**
```bash
docker run -d \
  --name atlas-postgres \
  -e POSTGRES_DB=AtlasOfMoments \
  -e POSTGRES_USER=atlas \
  -e POSTGRES_PASSWORD=your_password \
  -p 5432:5432 \
  postgres:17-alpine
```

**Option B: Using Local PostgreSQL**
- Ensure PostgreSQL is running
- No need to manually create the database - it will be created automatically

#### 3. Run the Application

**The application automatically runs migrations on startup** - no manual migration steps needed!

```bash
# From the API project directory
dotnet run

# Or from the solution root
dotnet run --project AtlasOfMoments.Api
```

The application will:
1. Create the database if it doesn't exist
2. Apply all pending migrations automatically
3. Start the API server

#### 4. Verify Everything is Running

The API will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger/Scalar: http://localhost:5000/scalar/v1

Check the console output to confirm:
- Database connection successful
- Migrations applied
- Server listening on configured ports

## 📚 API Documentation

### Interactive Documentation
Once the application is running, access the interactive API documentation:
- **Scalar UI**: http://localhost:5000/scalar/v1

### Endpoints Overview

- **`/users`** - User management (CRUD)
- **`/timelines`** - Timeline management (CRUD)
- **`/moments`** - Moment management (CRUD) with media and actors
- **`/moments/timeline/{timelineId}`** - Get moments for a specific timeline
- **`/moments/{momentId}/media/upload`** - Upload media for a moment
- **`/media/upload`** - Upload standalone media
- **`/mapcomponents`** - Map component management (CRUD)

For detailed API usage, see [API_USAGE_GUIDE.md](./API_USAGE_GUIDE.md)

## 🗃️ Database Schema

The database includes the following main entities:

- **Users** - Application users
- **Timelines** - User timelines with privacy settings
- **Moments** - Timeline moments with date, location, and media
- **MapComponents** - Geographic map components
- **Actors** - People/entities associated with moments
- **Tags** - Custom tags for categorization
- **MomentTypes** - Predefined moment categories
- **MomentImages** - Media files attached to moments
- **Relations** - Many-to-many relationships (TimelineMoment, MomentActor, etc.)

### Key Features
- **Enums stored as strings** for readability
- **Automatic timestamps** (CreatedAt, UpdatedAt)
- **Privacy settings** (Private/Public) on timelines and moments
- **Cascade deletes** for maintaining referential integrity

## 🔧 Development

### Project Structure

```
AtlasOfMoments.Api/          # API controllers and startup
AtlasOfMoments.Core/         # Business logic, handlers, and validators
  ├── Moments/               # Moment-related operations
  ├── Timelines/             # Timeline-related operations
  ├── Users/                 # User-related operations
  ├── Media/                 # Media upload operations
  ├── MapComponents/         # Map component operations
  └── Services/              # Shared services (ActorService, TagService)
AtlasOfMoments.Database/     # EF Core models and configurations
  ├── Models/                # Database entity models
  ├── Context/               # DbContext
  └── Enums/                 # Database enums
ResultWrapper/               # Custom result wrapper library
```

### Creating New Endpoints

Follow the standardized pattern documented in [CREATE_ENDPOINT_SKILL.md](./CREATE_ENDPOINT_SKILL.md)

Key steps:
1. Create database model with internal EF configuration
2. Add DbSet to DbContext
3. Create ViewModel, Request, Response, Error objects
4. Create Handler with business logic
5. Create Controller with HTTP endpoints
6. Add validators as internal classes in Request files

### Code Style

- Use `ConfigureAwait(false)` in handlers (Core layer)
- Never use `ConfigureAwait` in controllers
- Use `record` types for DTOs
- Use `required` keyword for required properties
- Use `internal sealed` for validators and configurations
- All async methods use `CancellationToken`

### Creating Migrations (Development Only)

Migrations are **automatically applied on application startup**. You only need to create new migrations when modifying database models during development.

```bash
# Install EF Core tools (one-time setup)
dotnet tool install --global dotnet-ef

# Add a new migration after model changes
dotnet ef migrations add MigrationName --project AtlasOfMoments.Database --startup-project AtlasOfMoments.Api

# Remove last migration (if not yet applied)
dotnet ef migrations remove --project AtlasOfMoments.Database --startup-project AtlasOfMoments.Api

# Generate SQL script for review
dotnet ef migrations script --project AtlasOfMoments.Database --startup-project AtlasOfMoments.Api

# Manual database update (usually not needed - happens on startup)
dotnet ef database update --project AtlasOfMoments.Database --startup-project AtlasOfMoments.Api
```

**Note**: The application calls `Database.Migrate()` on startup via `app.MigrateDatabase()` in the startup pipeline, so manual updates are typically unnecessary.

## 🔐 Authentication

Authentication using **Auth0** is planned but not yet implemented.

Current behavior:
- All endpoints accept a `UserId` GUID parameter
- Look for `TODO` comments indicating where Auth0 integration is needed:
  ```csharp
  // TODO: Replace with authenticated user ID from Auth0 when authentication is implemented
  ```

## 🐛 Debugging

### Using Seq for Logs

Seq provides structured log viewing:

```bash
# Run Seq in Docker
docker run -d --name seq -e ACCEPT_EULA=Y -p 5341:80 datalust/seq:latest

# Logs are automatically sent to Seq when running
```

### Common Issues

**CA2007 Warning**: "Consider calling ConfigureAwait on the awaited task"
- This is expected and correct:
  - Use `ConfigureAwait(false)` in Core/Database layers
  - Do NOT use `ConfigureAwait` in API controllers

**Database Connection Errors**:
- Verify PostgreSQL is running
- Check connection string in user secrets
- Ensure database exists

**Migration Errors**:
- Ensure you're running commands from the correct directory
- Verify both `--project` and `--startup-project` are specified

## 📦 Building for Production

### Build the application

```bash
dotnet build -c Release
```

### Publish the application

```bash
dotnet publish -c Release -o ./publish
```

### Docker Build

```bash
# Build Docker image
docker build -t atlas-of-moments-api:latest .

# Run with Docker Compose
docker-compose up -d
```

## 🧪 Testing

Run tests:

```bash
dotnet test
```

## 📄 Additional Documentation

- [API Usage Guide](./API_USAGE_GUIDE.md) - Detailed API endpoint documentation
- [Docker Setup](./DOCKER.md) - Docker deployment guide
- [Entity Framework Guide](./entityframework.md) - Database management
- [Endpoint Creation Skill](./CREATE_ENDPOINT_SKILL.md) - Pattern for creating new endpoints
- [Implementation Summary](./Ai.Summary/IMPLEMENTATION_SUMMARY.md) - Project implementation details

## 🤝 Contributing

When contributing, ensure:
- Follow the established code patterns (see CREATE_ENDPOINT_SKILL.md)
- Use FluentValidation for request validation
- Add XML documentation to controller methods
- Use transactions for write operations
- Test all CRUD operations
- Update API_USAGE_GUIDE.md for new endpoints

## 📝 License

See [LICENSE](./LICENSE) file for details.

## 👤 Contact

**Myron Antonissen**

---

**Note**: This project uses Central Package Management (CPM) with `Directory.Packages.props` for managing NuGet package versions.

