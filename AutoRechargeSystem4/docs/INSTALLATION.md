# Windows Installation & Execution Guide (Phase 1)

## Prerequisites on Windows 10/11 (x64)
1. **.NET 8 SDK** (`https://dotnet.microsoft.com/download/dotnet/8.0`)
2. **Visual Studio 2022** (with **.NET Desktop Development** and **ASP.NET and web development** workloads) OR `dotnet` CLI
3. **PostgreSQL 15/16** running locally or on your server

## Step 1: Configure Secrets (Never commit real passwords)
In `src/AutoRecharge.Api`, configure your database password and JWT signing key using .NET User Secrets or environment variables:

```powershell
cd src/AutoRecharge.Api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:PostgreSql" "Host=localhost;Port=5432;Database=autorecharge_db;Username=postgres;Password=YOUR_POSTGRES_PASSWORD"
dotnet user-secrets set "Jwt:SigningKey" "YOUR_SECURE_RANDOM_KEY_AT_LEAST_32_CHARS_LONG"
```

## Step 2: Initialize PostgreSQL Schema
```powershell
psql -U postgres -d autorecharge_db -f database/schema.sql
```

## Step 3: Build & Test Solution
```powershell
dotnet restore AutoRechargeSystem4.sln
dotnet build AutoRechargeSystem4.sln
dotnet test AutoRechargeSystem4.sln
```

## Step 4: Run Backend API & WPF Desktop App
Terminal 1 (Backend API):
```powershell
dotnet run --project src/AutoRecharge.Api --urls "http://localhost:5080"
```

Terminal 2 (WPF Desktop Software):
```powershell
dotnet run --project src/AutoRecharge.Desktop
```

## Step 5: First-Time Master Admin Creation
When no user exists in PostgreSQL, the Desktop Login window automatically switches to **First-Time Master Admin Setup**. Create your Master Admin username and password directly through the app.
