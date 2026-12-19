# Architecture

The Savings & FD Portal is a small banking application. Customers use a savings account and open fixed deposits (FDs); bank staff see totals and run interest. This note explains how it is built and why.

## Overview

```mermaid
flowchart LR
    UI["React app<br/>(Vite, TypeScript)"] -->|"JSON over HTTP + JWT"| API["ASP.NET Core API"]
    API --> SVC["Services<br/>(business use cases)"]
    JOB["InterestJob<br/>(background service)"] --> SVC
    SVC --> DOM["Domain rules<br/>(Ledger, InterestCalculator)"]
    SVC --> EF["EF Core"]
    EF --> DB[("SQL Server")]
```

Controllers are thin: they read the request and the signed-in user, then call a service. Services load data, apply the domain rules and save. `Ledger` and `InterestCalculator` contain no database code, so they are easy to test.

## Project layout

| Path | Contents |
| --- | --- |
| `backend/SavingsPortal.Api/Controllers` | HTTP endpoints |
| `backend/SavingsPortal.Api/Services` | Use cases: accounts, FDs, interest, admin reports, login |
| `backend/SavingsPortal.Api/Domain` | Entities, `Ledger`, `InterestCalculator` |
| `backend/SavingsPortal.Api/Data` | EF Core `BankDbContext` and demo seed data |
| `backend/SavingsPortal.Api/Infrastructure` | Demo clock and error handler |
| `backend/SavingsPortal.Tests` | Unit and service tests |
| `frontend/src` | React pages and the typed API client (`api.ts`) |
| `db` | Generated schema script and reporting queries |

## Data model

```mermaid
erDiagram
    Customer ||--o| SavingsAccount : has
    Customer ||--o{ FixedDeposit : owns
    SavingsAccount ||--o{ AccountTransaction : records
    SavingsAccount ||--o{ FixedDeposit : "funds and receives payout"
```

- **Customer**: login details and role (`Customer` or `Admin`).
- **SavingsAccount**: balance, interest rate, interest accrued but not yet credited, and the dates interest has been processed up to.
- **AccountTransaction**: one row per balance change, including the balance after it.
- **FixedDeposit**: principal, rate, tenure, maturity amount and status (`Active`, `Matured`, `ClosedPremature`). The rate is fixed when the FD is opened.
- **InterestRunLog**: an audit row for interest runs. It stands alone, with no foreign keys.

## Key design rules

1. **One way to change a balance.** Every balance change goes through `Ledger.Post`, which checks the amount, prevents overdrafts and records the transaction. The database also has a check constraint that the balance cannot be negative.
2. **All or nothing.** Each use case calls `SaveChanges` once, so its changes are one database transaction. Opening an FD can never take the money without creating the FD.
3. **No lost updates.** `SavingsAccount` has a SQL Server `rowversion`. If two requests change the same account at once, the second fails with a "please try again" message.
4. **Exact money.** Amounts are `decimal(18,2)` and accrued interest is `decimal(18,4)`. Only the compounding power uses floating point, and its result is rounded back to paise.

## Interest rules

**Savings:** 3.50% a year, simple interest on actual days / 365. The run accrues interest for the days since the last run, using the current balance. The first run in a new month credits whole paise and carries the remainder forward.

**Fixed deposits:** the rate comes from the tenure slabs in `appsettings.json`, compounded quarterly:

```text
A = P × (1 + r / 400) ^ (months / 3)
```

Example: ₹50,000 at 6.90% for 12 months matures at ₹53,540.30.

| Tenure (months) | Rate |
| --- | --- |
| 3–5 | 5.50% |
| 6–11 | 6.25% |
| 12–23 | 6.90% |
| 24–35 | 7.10% |
| 36–60 | 7.25% |

**Premature closure:** the rate is the lower of the booked rate and the card rate for the period held, minus 1%. An FD closed within 7 days earns no interest. The customer sees the payout and penalty before confirming.

## Interest job

`InterestService.RunAsync` is the only code that accrues interest, credits it and pays matured FDs. The background job calls it at startup and every 60 minutes; the admin's **Run interest now** button calls the same method.

It is safe to run any number of times (idempotent):

- `LastAccrualDate` ensures each day is accrued once.
- `LastInterestCreditDate` ensures interest is credited at most once a month.
- A paid FD becomes `Matured`, so it is not picked up again.

Admin runs are always logged. Scheduled runs are logged only when they change something.

## Dates and the demo clock

Services get the time from .NET's `TimeProvider`, never directly from the system clock. Business dates use India time (`Asia/Kolkata`); timestamps are stored in UTC.

`DemoClock` is a `TimeProvider` with an offset that an admin can move forward, so month-end interest and FD maturity can be shown without waiting. It works in Development, or when `Demo:AllowClockAdvance` is turned on for a live demo. The offset is held in memory and resets when the API restarts, but processed dates stay in the database. After a restart, interest does not accrue again until the bank date passes the last processed date.

## Security

- Passwords are stored as salted hashes, using ASP.NET Core's `PasswordHasher`.
- Login returns a signed JWT that carries the user's role. Customer and admin endpoints each require their own role.
- The customer ID always comes from the token, never from the request, so one customer cannot reach another's data.
- The connection string and JWT key are kept in .NET user-secrets, not in the repository.
- CORS allows only the origins listed in `Cors:Origins`.

## Deployment options

- **Separate origins (current setup):** the React app and API have different addresses, and the API allows the React origin through CORS.
- **Same origin:** a reverse proxy serves the React build and forwards `/api` to the API. The browser sees one address, so CORS is not needed. Build the frontend with an empty `VITE_API_URL`.

For production, I would also add:

- HTTPS everywhere, and secrets in a managed key vault
- Migrations applied by the deployment pipeline, with no demo seed data
- A dedicated scheduler such as Hangfire, or a distributed lock, so that only one API instance runs interest
- Rate limiting on login, plus monitoring and alerts for failed interest runs

## Testing

- **Pure rules:** `InterestCalculator` and `Ledger` are tested directly with known amounts.
- **Services:** FD and interest services run against EF Core's in-memory database and a fake clock. Each call uses a new `DbContext`, so tests check what was actually saved.
- **SQL cross-check:** `db/reports.sql` recalculates FD maturity amounts and compares them with the stored values.

The in-memory database does not enforce SQL Server's check constraints, `rowversion` conflicts or transactions, so the automated tests do not cover those.

## Known limitations

- Interest uses the balance at the time of the run, not each day's closing balance. If the API is off for several days, the whole gap uses the latest balance.
- An interest run loads all savings accounts into one transaction. A real bank would process them in batches.
- If an account changes during a run, the whole run fails and is retried at the next hourly run, or by the admin.
- There is no customer registration, FD renewal, nominee or tax deduction (TDS).
- The JWT is kept in the browser's session storage and has no refresh token.
