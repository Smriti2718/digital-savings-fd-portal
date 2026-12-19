# FixWise

**Digital Savings & Fixed Deposit Portal**

A full-stack banking portal where customers manage savings and fixed deposits (FDs), and bank staff run interest and track deposits.

[![CI](https://github.com/Smriti2718/digital-savings-fd-portal/actions/workflows/ci.yml/badge.svg)](https://github.com/Smriti2718/digital-savings-fd-portal/actions/workflows/ci.yml)
![.NET 11](https://img.shields.io/badge/.NET-11-512BD4)
![React 19](https://img.shields.io/badge/React-19-087EA4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2025-A4262C)

**Live demo:** <http://fixwise.doasp.net>. Sign in with a [demo login](#demo-logins). The first visit can take about 30 seconds while the free site wakes up. It has no HTTPS yet, so don't enter real passwords or personal details.

<!-- Demo video: paste your link below, then delete this line and the closing arrow line.
**Demo video:** [Watch the demo](PASTE_YOUR_VIDEO_LINK_HERE)
-->

## Screenshots

Sample data only.

| Customer dashboard | Fixed deposit quote |
| --- | --- |
| ![Savings balance, balance over time and the split between savings and FDs](docs/screenshots/dashboard.png) | ![FD rates, a quote and a graph of how the FD grows](docs/screenshots/fixed-deposits.png) |
| **Admin panel** | **Sign in** |
| ![Deposit totals, deposits by customer, FD maturities and interest credited](docs/screenshots/admin.png) | ![Sign-in page](docs/screenshots/login.png) |

## Features

- **Savings account:** deposit, withdraw, recent transactions and a graph of the balance over time
- **Fixed deposits:** rates by tenure, quotes with a growth graph, and early closure with the penalty shown first
- **Interest job:** accrues savings interest, credits it monthly and pays out matured FDs
- **Admin panel:** deposit totals, customers, active FDs, interest runs and graphs
- **SQL reports:** FD maturity check, interest accrued but not yet credited, and deposits per customer
- **Tests:** 31 automated tests, run by GitHub Actions on every push to `main`

## Highlights for reviewers

| What | Where |
| --- | --- |
| Every balance change goes through one function, which blocks overdrafts and records a transaction | [`Ledger.cs`](backend/SavingsPortal.Api/Domain/Ledger.cs) |
| Interest can run any number of times without paying twice | [`InterestService.cs`](backend/SavingsPortal.Api/Services/InterestService.cs) |
| Opening an FD and debiting savings are saved together, or not at all | [`FixedDepositService.cs`](backend/SavingsPortal.Api/Services/FixedDepositService.cs) |
| A `rowversion` column stops two simultaneous requests from overwriting each other | [`BankDbContext.cs`](backend/SavingsPortal.Api/Data/BankDbContext.cs) |
| Customer and admin roles are enforced by the API, and the customer ID comes only from the signed token | [`AccountController.cs`](backend/SavingsPortal.Api/Controllers/AccountController.cs) |
| A movable demo clock shows FD maturity without waiting months | [`DemoClock.cs`](backend/SavingsPortal.Api/Infrastructure/DemoClock.cs) |

See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for the design, the interest rules and known limitations.

## Tech stack

| Part | Technology |
| --- | --- |
| Frontend | React 19, TypeScript, Vite, Recharts |
| Backend | ASP.NET Core (.NET 11), EF Core 11, JWT authentication |
| Database | SQL Server, in Docker |
| Tests | xUnit, EF Core InMemory, `FakeTimeProvider` |

## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org) 22.12 or later
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- The EF Core command-line tool: `dotnet tool install --global dotnet-ef`

## Setup

Run these from the repository root. Replace `<YOUR_PASSWORD>` with your own strong password and `<YOUR_JWT_KEY>` with a random string of at least 32 characters.

1. Start SQL Server:

   ```bash
   docker run -d --name savings-sql -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<YOUR_PASSWORD>" -p 1433:1433 mcr.microsoft.com/mssql/server:2025-latest
   ```

2. Save the secrets outside the repository:

   ```bash
   dotnet user-secrets set "ConnectionStrings:BankDb" "Server=localhost,1433;Database=SavingsPortal;User Id=sa;Password=<YOUR_PASSWORD>;TrustServerCertificate=True" --project backend/SavingsPortal.Api
   dotnet user-secrets set "Jwt:Key" "<YOUR_JWT_KEY>" --project backend/SavingsPortal.Api
   ```

3. Create the database:

   ```bash
   dotnet ef database update --project backend/SavingsPortal.Api
   ```

4. Install the frontend packages:

   ```bash
   cd frontend && npm install
   ```

## Run

Start the API on http://localhost:5130. In Development, it adds the demo users when the database is empty.

```bash
dotnet run --project backend/SavingsPortal.Api
```

In a second terminal, start the frontend on http://localhost:5173:

```bash
cd frontend && npm run dev
```

### Demo logins

These are shared sample accounts, for your local copy and the live demo.

| Role | Email | Password |
| --- | --- | --- |
| Customer | `asha@example.com` | `Customer@123` |
| Admin | `admin@example.com` | `Admin@123` |

## API endpoints

| Method | Path | Access | Purpose |
| --- | --- | --- | --- |
| POST | `/api/auth/login` | Public | Sign in and get a token |
| GET | `/api/account` | Customer | Balance and recent transactions |
| GET | `/api/account/balance-history` | Customer | End-of-day balances for the graph |
| POST | `/api/account/deposit` | Customer | Deposit money |
| POST | `/api/account/withdraw` | Customer | Withdraw money |
| GET | `/api/fixed-deposits/product` | Customer | FD limits and rate slabs |
| GET | `/api/fixed-deposits/quote` | Customer | Maturity quote for an amount and tenure |
| GET | `/api/fixed-deposits` | Customer | The customer's own FDs |
| POST | `/api/fixed-deposits` | Customer | Open an FD |
| GET | `/api/fixed-deposits/{id}/closure-quote` | Customer | Payout and penalty for closing early |
| POST | `/api/fixed-deposits/{id}/close` | Customer | Close an FD early |
| GET | `/api/admin/customers` | Admin | Customers and their deposits |
| GET | `/api/admin/fixed-deposits/active` | Admin | Active FDs by maturity date |
| GET | `/api/admin/reports/deposits` | Admin | Deposit totals |
| POST | `/api/admin/interest/run` | Admin | Run interest now |
| GET | `/api/admin/interest/runs` | Admin | Recent interest runs |
| GET | `/api/admin/clock` | Admin | Current bank date |
| POST | `/api/admin/clock/advance` | Admin | Move the bank date forward (Development, or `Demo:AllowClockAdvance`) |

Business errors return HTTP 400 with `{ "error": "..." }`.

## Tests

```bash
dotnet test
```

The tests do not need Docker or a database.

## SQL scripts

- [`db/schema.sql`](db/schema.sql) creates the tables. It is generated from the EF Core migrations and is safe to run again.
- [`db/reports.sql`](db/reports.sql) has read-only reports: an FD maturity check, interest accrued but not yet credited, and deposits per customer.
