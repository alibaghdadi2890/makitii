# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Makitii is a classified ads platform built with .NET 9 using Clean Architecture principles. The system consists of two main APIs (Admin and User) with Keycloak-based authentication and PostgreSQL database with DbUp migrations.

## Architecture

### Clean Architecture Structure
```
src/
├── Core/                           # Application core (no dependencies on external layers)
│   ├── Makitii.Domain/            # Domain entities, enums, events, common types
│   └── Makitii.Application/       # Application services, DTOs, interfaces, validators
├── Infrastructure/                # External dependencies implementation
│   ├── Makitii.Infrastructure/    # EF Core, repositories, middleware
│   └── Makitii.Database.Migrations/ # DbUp migration schema files
├── Presentation/                  # API endpoints and external interfaces
│   ├── Makitii.Admin.API/         # Admin API (Carter-based minimal APIs)
│   └── Makitii.User.API/          # User API (Carter-based minimal APIs)
└── Services/
    └── Makitii.Migrations.Console/ # Database migration runner
```

### Key Architectural Patterns

#### Result Pattern
The codebase uses a comprehensive Result pattern (`src/Core/Makitii.Domain/Common/Result.cs`) for error handling instead of exceptions for business logic failures. All service methods return `Result<T>` or `Result`.

#### Domain Events
Domain events are implemented with:
- Event definitions in `src/Core/Makitii.Domain/Events/`
- Event handlers in `src/Core/Makitii.Application/Features/*/EventHandlers/`
- EF Core interceptor for automatic event dispatching (`DomainEventInterceptor`)

#### CQRS-like Structure
Features are organized by domain with separate DTOs, services, validators, and mappers:
```
Features/Categories/
├── DTOs/           # Data transfer objects
├── Services/       # Business logic services
├── Validators/     # FluentValidation validators
├── Mapping/        # Manual DTO mapping extensions
└── EventHandlers/  # Domain event handlers
```

#### Authentication & Authorization
- Keycloak integration with JWT Bearer tokens
- Policy-based authorization with custom requirements
- Role-based access control (user, moderator, admin, super-admin)
- Separate clients for Admin API and User API

## Common Development Commands

### .NET Backend
```bash
# Build entire solution
dotnet build

# Build specific project
dotnet build "src/Presentation/Makitii.Admin.API/Makitii.Admin.API.csproj"

# Run Admin API (localhost:7107 HTTPS, localhost:5267 HTTP)
dotnet run --project "src/Presentation/Makitii.Admin.API/Makitii.Admin.API.csproj"

# Run User API (localhost:7222 HTTPS, localhost:5018 HTTP)  
dotnet run --project "src/Presentation/Makitii.User.API/Makitii.User.API.csproj"

# Run database migrations
dotnet run --project "src/Services/Makitii.Migrations.Console/Makitii.Migrations.Console.csproj"
```

### Frontend (Next.js)
```bash
# Navigate to frontend directory
cd frontend

# Install dependencies
npm install

# Run development server (localhost:3000)
npm run dev

# Build production version
npm run build

# Run production server
npm start

# Lint code
npm run lint

# Format code
npm run format

# Check formatting
npm run format:check
```

### Full-Stack Development
```bash
# Start complete development environment
# Terminal 1: Admin API
dotnet run --project "src/Presentation/Makitii.Admin.API/Makitii.Admin.API.csproj"

# Terminal 2: User API
dotnet run --project "src/Presentation/Makitii.User.API/Makitii.User.API.csproj"

# Terminal 3: Frontend
cd frontend && npm run dev
```

### API Documentation
Both APIs have Swagger UI enabled in development:
- Admin API: https://localhost:7107/swagger
- User API: https://localhost:7222/swagger
- Frontend: http://localhost:3000

### Database Operations

#### Migration System
The project uses DbUp (NOT Entity Framework migrations) for database schema management:
- Schema scripts: `src/Infrastructure/Makitii.Database.Migrations/Schema/`
- Data scripts: `src/Infrastructure/Makitii.Database.Migrations/Data/`
- Migration runner: `src/Services/Makitii.Migrations.Console/`

#### Connection Configuration
PostgreSQL connection string in appsettings.json:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=makitii;Username=postgres;Password=postgres"
  }
}
```

### Keycloak Authentication

#### Configuration
Keycloak settings are in `appsettings.json` and `appsettings.Development.json`. The development environment has relaxed validation for easier testing.

#### Test Endpoints
Both APIs have test endpoints:
- `/admin/health` - Admin API health check
- `/admin/keycloak-test` - Tests Keycloak connectivity
- `/api/health` - User API health check

#### Troubleshooting
Comprehensive authentication troubleshooting guide available in `docs/AUTHENTICATION_TROUBLESHOOTING.md` and complete Keycloak setup guide in `docs/KEYCLOAK_CONFIGURATION.md`.

## Key Technologies and Patterns

### Entity Framework Core
- **Connection pooling** enabled with DbContextPool (128 connections)
- **Performance optimizations**: NoTracking by default, retry on failure
- **Domain events** handled via EF interceptors
- **Soft delete** implemented with global query filters

### Carter Framework
Both APIs use Carter for minimal API endpoints with:
- Module-based route organization (`ICarterModule`)
- OpenAPI/Swagger integration
- Automatic model binding and validation

### FluentValidation
- Validators for all DTOs in `Features/*/Validators/`
- Automatic registration in DI container
- Cross-field validation for complex business rules

### Category Properties System
Categories support dynamic properties with multiple types:
- Property types: Text, Number, Boolean, Date, Dropdown, MultiSelect, Currency, Email, Phone, URL, Range, Checkbox, Radio, File
- Type-specific validation and configuration
- Properties are managed within category endpoints (not separate services)

### Image Upload System
The platform implements a sophisticated two-phase image upload system:

#### Phase 1: Temporary Upload
- **Endpoint**: `POST /api/images/upload`
- **Process**: Images uploaded to temporary storage with GUID-based naming (`{guid}_filename`)
- **Features**: Automatic thumbnail generation, metadata extraction, expiration tracking
- **Response**: Returns `ImageMetadataDto` with temporary URLs and metadata

#### Phase 2: Permanent Storage
- **Integration**: During ad creation/update, image metadata is validated and moved to permanent storage
- **Validation**: Ensures temporary images exist and haven't expired before moving
- **Security**: Prevents orphaned files and ensures data consistency
- **Configuration**: Configurable paths, expiration times, and file size limits

#### Image Upload Configuration
```json
{
  "ImageUpload": {
    "TempPath": "wwwroot/uploads/temp",
    "PermanentPath": "wwwroot/uploads/images", 
    "ThumbnailPath": "wwwroot/uploads/thumbnails",
    "ThumbnailWidth": 300,
    "ThumbnailHeight": 300,
    "TempFileExpiryHours": 24,
    "MaxFileSizeBytes": 5242880,
    "AllowedContentTypes": ["image/jpeg", "image/jpg", "image/png", "image/webp"]
  }
}
```

### User Management System
Implements dual storage architecture for user data:

#### Keycloak Integration
- **Primary Identity**: Keycloak handles authentication and user credentials
- **Admin API**: Direct integration with Keycloak Admin API for user management
- **Token Management**: JWT Bearer tokens with role-based claims

#### Local User Storage
- **Business Data**: User profiles and business-specific data stored in PostgreSQL
- **Synchronization**: Automatic sync between Keycloak and local database during operations
- **Performance**: Local queries for business operations, Keycloak for authentication

### Ad Management System
Comprehensive classified ads system with dynamic properties:

#### Ad Creation Flow
1. **Category Selection**: Choose category with associated dynamic properties
2. **Property Validation**: Dynamic validation based on category property definitions
3. **Image Upload**: Two-phase upload process (temp → permanent)
4. **Content Validation**: Business rules validation including contact information requirements
5. **Status Management**: Draft → Pending → Approved workflow

#### Dynamic Properties
- **Type Validation**: Property values validated against category property definitions
- **Complex Rules**: Range validation, dropdown options, required field enforcement
- **Flexible Schema**: Categories can define custom property sets without schema changes

## Frontend Architecture

### Next.js Application Structure
The frontend is a Next.js 15 application using the App Router with React 19:

```
frontend/
├── src/
│   ├── app/                    # App Router pages
│   │   ├── admin/              # Admin interface pages
│   │   ├── ads/                # Ad browsing and details
│   │   ├── auth/               # Authentication pages
│   │   ├── categories/         # Category browsing
│   │   └── dashboard/          # User dashboard
│   ├── components/             # Reusable components
│   │   ├── admin/              # Admin-specific components
│   │   ├── ads/                # Ad display components
│   │   ├── auth/               # Authentication components
│   │   ├── forms/              # Form components
│   │   ├── layout/             # Layout components
│   │   ├── messages/           # Messaging system
│   │   ├── reviews/            # Review system
│   │   └── ui/                 # Basic UI components
│   ├── config/                 # Configuration files
│   ├── hooks/                  # Custom React hooks
│   ├── lib/                    # Utilities and API client
│   ├── stores/                 # Zustand state management
│   └── types/                  # TypeScript definitions
├── public/                     # Static assets
└── package.json                # Dependencies and scripts
```

### Key Frontend Technologies

#### Core Stack
- **Next.js 15**: React framework with App Router
- **React 19**: UI library with latest features
- **TypeScript**: Type safety and developer experience
- **Tailwind CSS**: Utility-first CSS framework

#### State Management & Data Fetching
- **Zustand**: Lightweight state management for auth and global state
- **TanStack Query**: Server state management and data fetching
- **React Hook Form**: Form handling with validation
- **Zod**: Schema validation

#### API Integration
- **Axios**: HTTP client for API communication
- **Custom API Client**: Centralized API interactions with error handling
- **Token Management**: Automatic token handling and refresh

## Development Guidelines

### Entity Framework Usage
- Always use repositories, never access DbContext directly from services
- Use `Result<T>` pattern for all repository and service methods
- Eager loading should be explicit in repository methods when needed
- Connection pooling is configured - avoid custom DbContext constructors

### Service Implementation
- All business logic in Application layer services
- Services should return `Result<T>` or `Result`
- Use dependency injection for all service dependencies
- Implement proper error handling without throwing exceptions for business logic

### API Development
- Use Carter modules for organizing related endpoints
- Apply appropriate authorization (`RequireAuthorization()` for authenticated endpoints)
- Use `ToHttpResult()` extension for consistent HTTP responses
- Include OpenAPI metadata (WithSummary, WithDescription, WithTags)
- Follow RESTful conventions with proper HTTP methods and status codes

### Image Upload Development
- **Temporary Upload**: Use `IImageUploadService.UploadToTempAsync()` for initial upload
- **Metadata Validation**: Always validate temp images before moving to permanent storage
- **Error Handling**: Handle expired images gracefully with appropriate cleanup
- **File Naming**: System automatically generates GUID-based names to prevent conflicts
- **Configuration**: Image settings are registered in DI via `ImageUploadSettings`

### User System Development
- **Authentication**: Users authenticate via Keycloak JWT tokens
- **Registration**: `POST /api/auth/register` creates both Keycloak and local database entries
- **User Context**: Use `ICurrentUserService` to get authenticated user information
- **Data Sync**: UserService handles synchronization between Keycloak and local database

### Database Schema Changes
- **NEVER use EF migrations** - use DbUp instead
- Add new schema files to `Schema/` with sequential numbering
- Test migrations against clean database before committing
- Connection string is in `src/Services/Makitii.Migrations.Console/Program.cs`

### Frontend Development Guidelines

#### Component Architecture
- **Atomic Design**: Components organized by complexity (ui → forms → features)
- **Server Components**: Use RSC for data fetching when possible
- **Client Components**: Mark with "use client" for interactivity
- **TypeScript**: All components must be typed with proper interfaces

#### State Management
- **Server State**: Use TanStack Query for API data
- **Client State**: Use useState for local component state
- **Global State**: Use Zustand for authentication and global UI state
- **Form State**: Use React Hook Form with Zod validation

#### API Integration
- **Centralized Client**: All API calls go through `lib/api-client.ts`
- **Error Handling**: Consistent error handling with proper user feedback
- **Loading States**: Handle loading states for all async operations
- **Authentication**: Automatic token injection and refresh

#### Styling Guidelines
- **Tailwind CSS**: Use utility classes for styling
- **Component Variants**: Use `clsx`/`cn` utility for conditional classes
- **Responsive Design**: Mobile-first approach with Tailwind breakpoints
- **Design System**: Follow consistent spacing, colors, and typography

### Adding New Features

#### Backend (API) Features
1. Create domain entities in `Domain/Entities/`
2. Add any domain events in `Domain/Events/`
3. Create DTOs and validators in `Application/Features/[FeatureName]/`
4. Implement services following existing patterns with `Result<T>` return types
5. Create repository interfaces and implementations
6. Add Carter modules for API endpoints with proper authorization
7. Update database schema with DbUp scripts
8. Register new services and configurations in DI containers

#### Frontend Features
1. **API Types**: Add TypeScript types to `src/types/api.ts`
2. **API Client**: Add API methods to `src/lib/api-client.ts`
3. **Hooks**: Create custom hooks in `src/hooks/` for data fetching
4. **Components**: Build UI components following atomic design principles
5. **Pages**: Add pages to appropriate `src/app/` directories
6. **Validation**: Create Zod schemas in `src/lib/validations/`
7. **State**: Add Zustand stores if global state is needed

### Key API Endpoints

#### Authentication Endpoints (User API)
- `POST /api/auth/register` - User registration (Keycloak + local database)
- `POST /api/auth/login` - User login (returns user info, Keycloak handles token)

#### Image Upload Endpoints (User API)
- `POST /api/images/upload` - Upload image to temporary storage
- `DELETE /api/images/temp/{tempId}` - Delete temporary image
- `DELETE /api/images/permanent/{fileName}` - Delete permanent image

#### Ad Management Endpoints (User API)
- `GET /api/ads/{id}` - Get ad by ID (public)
- `GET /api/ads/slug/{slug}` - Get ad by slug (public)
- `POST /api/ads/user/` - Create new ad (authenticated)
- `GET /api/ads/user/` - Get user's ads (authenticated)
- `PUT /api/ads/user/{id}` - Update ad (authenticated)
- `DELETE /api/ads/user/{id}` - Delete ad (authenticated)

#### Health Endpoints
- `GET /api/health` - User API health check
- `GET /admin/health` - Admin API health check

## Security Considerations

### Authentication Flow
- JWT Bearer tokens from Keycloak
- Separate client configurations for Admin and User APIs
- Role-based authorization with composite roles
- Token validation with configurable security levels

### Development vs Production
- Development has relaxed Keycloak validation settings
- Production should enable all token validation (`ValidateIssuer`, `ValidateAudience`, etc.)
- HTTPS required in production (`RequireHttpsMetadata: true`)

## Performance Considerations

### Entity Framework
- Connection pooling configured for high concurrency (128 connections)
- NoTracking queries by default for read operations
- Query optimization with selective eager loading
- Retry policies for transient failures

### Domain Events
- Processed within the same transaction as entity changes
- Singleton interceptor with scoped service resolution
- Automatic event cleanup after processing

### Image Upload Performance
- **Two-Phase Design**: Reduces ad creation latency by pre-uploading images
- **Thumbnail Generation**: Automatic thumbnail creation during upload
- **GUID Naming**: Prevents file system conflicts and enables parallel processing
- **Configurable Cleanup**: Automatic cleanup of expired temporary files
- **Static File Serving**: Images served directly by web server for optimal performance

## Important Implementation Notes

### Image Upload Flow
The system uses a **two-phase upload process**:
1. **Upload Phase**: `POST /api/images/upload` uploads to temporary storage and returns metadata
2. **Assignment Phase**: During ad creation, temp images are validated and moved to permanent storage

This design prevents orphaned files and ensures data consistency.

### User Registration Process
User registration creates accounts in **both systems**:
1. **Keycloak**: For authentication and role management
2. **Local Database**: For business data and application-specific information

### Dynamic Property Validation
Ad properties are validated dynamically based on category definitions:
- **Runtime Validation**: Property types and constraints determined at runtime
- **Extensible**: New property types can be added without code changes
- **Type Safety**: Strong validation for each property type (dates, numbers, emails, etc.)

### Authorization Pattern
- **Public Endpoints**: No authentication required (health checks, ad viewing)
- **Authenticated Endpoints**: Use `RequireAuthorization()` for any authenticated user
- **Role-Based**: Keycloak roles are available in JWT claims for fine-grained access control