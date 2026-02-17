# Rental App

A .NET 8 Web API for managing car rentals with SQL Server database.

## Quick Start

### 1. Start SQL Server

```bash
docker-compose up -d sqlserver
```

### 2. Apply Database Migrations

```bash
cd RentalApp.API
dotnet ef database update
```

### 3. Run the Application

```bash
dotnet run
```

API will be available at `http://localhost:5000/swagger`

### 4. Run Tests

```bash
cd ../RentalApp.Tests
dotnet test
```

## Docker Commands

**Stop SQL Server:**

```bash
docker-compose down
```

**View SQL Server logs:**

```bash
docker-compose logs sqlserver
```

**Clean restart (removes data):**

```bash
docker-compose down -v
docker-compose up -d sqlserver
```
