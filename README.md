# Pharmacy E-Commerce ASP.NET Core MVC Application

A full-featured pharmacy e-commerce website built with ASP.NET Core 8 MVC, following Clean Architecture principles.

## Architecture

The solution follows Clean Architecture with the following layers:

- **Pharmacy.Domain**: Entities and domain interfaces
- **Pharmacy.Application**: Application services, DTOs, and application interfaces
- **Pharmacy.Infrastructure**: Data access, repositories, external services (Redis, Serilog)
- **Pharmacy.Presentation**: MVC controllers, views, and web configuration

## Features

- ✅ Clean Architecture
- ✅ ASP.NET Core 8
- ✅ MVC with Razor Views
- ✅ JWT Authentication
- ✅ Role-based Authorization (Admin, User)
- ✅ MySQL with EF Core
- ✅ Redis Caching
- ✅ Serilog Logging

## Pages

- Home
- Login
- Register
- Admin Dashboard
- Users CRUD (Create, Read, Update, Delete)
- Roles CRUD (Create, Read, Update, Delete)

## Prerequisites

- .NET 8 SDK
- MySQL Server
- Redis Server (optional, for caching)

## Setup Instructions

1. **Update Connection Strings**

   Edit `src/Pharmacy.Presentation/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=PharmacyDb;User=root;Password=yourpassword;Port=3306;",
       "Redis": "localhost:6379"
     }
   }
   ```

2. **Update JWT Configuration**

   Edit `src/Pharmacy.Presentation/appsettings.json`:
   ```json
   {
     "Jwt": {
       "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
       "Issuer": "PharmacyApp",
       "Audience": "PharmacyAppUsers"
     }
   }
   ```

3. **Restore Packages**

   ```bash
   dotnet restore
   ```

4. **Restore Client-Side Libraries**

   ```bash
   cd src/Pharmacy.Presentation
   dotnet tool install -g Microsoft.Web.LibraryManager.Cli
   libman restore
   ```

   Or use Visual Studio's "Restore Client-Side Libraries" option.

5. **Run Database Migrations** (if using migrations)

   ```bash
   cd src/Pharmacy.Presentation
   dotnet ef migrations add InitialCreate --project ../Pharmacy.Infrastructure
   dotnet ef database update
   ```

   Note: The application uses `EnsureCreated()` in `Program.cs` which will create the database automatically on first run.

6. **Run the Application**

   ```bash
   cd src/Pharmacy.Presentation
   dotnet run
   ```

   Or use Visual Studio/VS Code to run the project.

## Default Roles

The application seeds two default roles on startup:
- **Admin**: Full access to all features
- **User**: Regular user access

## Project Structure

```
pharmacy/
├── src/
│   ├── Pharmacy.Domain/
│   │   ├── Entities/
│   │   └── Interfaces/
│   ├── Pharmacy.Application/
│   │   ├── DTOs/
│   │   ├── Interfaces/
│   │   └── Services/
│   ├── Pharmacy.Infrastructure/
│   │   ├── Data/
│   │   ├── Repositories/
│   │   └── Services/
│   └── Pharmacy.Presentation/
│       ├── Controllers/
│       ├── Views/
│       └── wwwroot/
└── Pharmacy.sln
```

## Notes

- The application uses BCrypt for password hashing
- JWT tokens are stored in session for authentication
- Redis caching is optional - the application will work without it
- Serilog logs are written to both console and file (`logs/pharmacy-*.txt`)

## License

This project is provided as-is for educational purposes.
