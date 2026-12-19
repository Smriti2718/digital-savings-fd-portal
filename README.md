# Savings & FD Portal

A digital banking portal for savings accounts and fixed deposits (FDs).

- **Customers** deposit and withdraw money, get FD quotes, open FDs and close them early.
- **Admins** see deposit totals, customers and active FDs, and run the interest job.
- **Interest** is accrued, credited monthly and paid on FD maturity by a background job.

See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for the design and the interest rules.

## Tech stack

| Part | Technology |
| --- | --- |
| Frontend | React 19, TypeScript, Vite |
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

These are sample accounts for local use only.

| Role | Email | Password |
| --- | --- | --- |
| Customer | `asha@example.com` | `Customer@123` |
| Admin | `admin@example.com` | `Admin@123` |

## API endpoints

| Method | Path | Access | Purpose |
| --- | --- | --- | --- |
| POST | `/api/auth/login` | Public | Sign in and get a token |
| GET | `/api/account` | Customer | Balance and recent transactions |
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
| POST | `/api/admin/clock/advance` | Admin | Move the bank date forward (Development only) |

Business errors return HTTP 400 with `{ "error": "..." }`.

## Tests

```bash
dotnet test
```

The tests do not need Docker or a database.

## SQL scripts

- [`db/schema.sql`](db/schema.sql) creates the tables. It is generated from the EF Core migrations and is safe to run again.
- [`db/reports.sql`](db/reports.sql) has read-only reports: an FD maturity check, interest accrued but not yet credited, and deposits per customer.

## Demo script

**Before the demo**

1. Open Docker Desktop and run `docker start savings-sql`.
2. Optional: start with a clean database. Stop the API first. **This permanently deletes all data in the local database.**

   ```bash
   dotnet ef database drop --force --project backend/SavingsPortal.Api
   dotnet ef database update --project backend/SavingsPortal.Api
   ```

3. Start the API and the frontend. Do not restart the API during the demo, because that resets the bank date.

**Demo** (amounts assume a clean database)

1. Sign in as Asha and deposit ₹1,00,000. Then try to withdraw ₹2,00,000: it is refused.
2. Open a 12-month FD of ₹50,000. The quote shows 6.90% and ₹53,540.30 at maturity.
3. Open a 3-month FD of ₹20,000. It matures at ₹20,275.00.
4. Preview closing the 12-month FD early to show the payout and penalty, then cancel.
5. Sign in as the admin. Show the totals, customers and active FDs.
6. Move the date forward 31 days and run interest: savings interest is credited.
7. Run interest again: it adds ₹0, because each day is paid only once.
8. Move the date forward 90 more days and run interest: the 3-month FD matures.
9. Sign in as Asha and show the interest credits and the FD payout in her transactions.
10. Finish with `db/reports.sql` and the architecture note.

If **Run interest now** shows ₹0 after a date change, the hourly job may have run first. Its row appears under **Recent interest runs**, triggered by `scheduler`.
