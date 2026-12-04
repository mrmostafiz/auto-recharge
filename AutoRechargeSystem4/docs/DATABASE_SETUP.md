# Database Setup Guide (PostgreSQL)

## 1. Install PostgreSQL
Install PostgreSQL 15 or 16 on Windows x64 (`https://www.postgresql.org/download/windows/`).

## 2. Create Database
Open `psql` or pgAdmin and run:
```sql
CREATE DATABASE autorecharge_db;
```

## 3. Apply Phase 1 Schema & Seed Data
Run:
```bash
psql -U postgres -d autorecharge_db -f database/schema.sql
```

This creates all normalized tables (`users`, `roles`, `retailers`, `operators`, `transactions`, `wallet_accounts`, `wallet_ledger`, `payments`, `audit_logs`, etc.) and seeds the 3 system roles (`Admin`, `Manager`, `Employee`), 5 Bangladesh operators (`GP`, `ROBI`, `BL`, `AIRTEL`, `TT`), business ledger accounts, and default settings.
