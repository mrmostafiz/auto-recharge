# Auto Recharge System 4.0 — Professional Edition

Windows Desktop Mobile Recharge Business Management Software for Bangladesh (C# / .NET 8 WPF + ASP.NET Core Web API + PostgreSQL).

## Phase 1 Implemented Modules
- Visual Studio Solution (`AutoRechargeSystem4.sln`) with Clean Modular Architecture (`Domain`, `Application`, `Infrastructure`, `Api`, `Desktop`, `UnitTests`)
- Normalized PostgreSQL schema (`database/schema.sql`) with BDT `NUMERIC(18,2)` precision
- Secure JWT Authentication + Refresh Token Rotation + PBKDF2-SHA256 Password Hashing + Account Lockout
- Role-Based Access Control (`Admin`, `Manager`, `Employee`) enforced server-side
- Admin User Management & System/Provider Settings (backend-encrypted credentials via DataProtection)
- Classic Auto Recharge 3.0-inspired WPF Desktop UI with live **English & Bangla** switching
