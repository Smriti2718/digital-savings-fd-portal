-- Reporting queries for the Savings & FD Portal (T-SQL, SQL Server 2022). Read-only.
-- @AsOf is today's date in India. The demo clock lives inside the API, so it does not affect these queries.
SET NOCOUNT ON;

DECLARE @AsOf date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'India Standard Time' AS date);

-- 1. FD maturity value: recompute P * (1 + r/400)^(months/3) and compare with the stored amount.
--    Difference should be 0 (at most 0.01 from rounding).
SELECT
    f.FdNumber,
    f.Principal,
    f.AnnualInterestRate,
    f.TenureMonths,
    f.MaturityDate,
    f.MaturityAmount                         AS StoredMaturityAmount,
    calc.MaturityAmount                      AS ComputedMaturityAmount,
    f.MaturityAmount - calc.MaturityAmount   AS Difference
FROM FixedDeposits AS f
CROSS APPLY (
    -- POWER returns the type of its first argument, so use float to avoid losing decimals.
    SELECT CAST(ROUND(CAST(f.Principal AS float)
        * POWER(1 + CAST(f.AnnualInterestRate AS float) / 400, f.TenureMonths / 3.0), 2) AS decimal(18, 2)) AS MaturityAmount
) AS calc
WHERE f.Status = 'Active'
ORDER BY f.MaturityDate;

-- 2a. Savings interest earned but not yet credited, up to @AsOf:
--     what the job has accrued so far + simple interest for the days since its last run.
SELECT
    a.AccountNumber,
    a.Balance,
    a.AnnualInterestRate,
    a.AccruedInterest,
    a.LastAccrualDate,
    d.PendingDays,
    CAST(a.AccruedInterest
        + a.Balance * a.AnnualInterestRate / 100 * d.PendingDays / 365 AS decimal(18, 4)) AS AccruedNotPosted
FROM SavingsAccounts AS a
CROSS APPLY (
    -- Never negative, even if the demo clock was moved ahead of the real date.
    SELECT CASE WHEN a.LastAccrualDate < @AsOf
        THEN DATEDIFF(day, a.LastAccrualDate, @AsOf) ELSE 0 END AS PendingDays
) AS d
ORDER BY a.AccountNumber;

-- 2b. FD interest accrued to date for active FDs: P * ((1 + r/400)^(4 * days/365) - 1).
--     Days stop at the maturity date and are never negative.
SELECT
    f.FdNumber,
    f.Principal,
    f.AnnualInterestRate,
    f.StartDate,
    d.DaysHeld,
    CAST(CAST(f.Principal AS float)
        * (POWER(1 + CAST(f.AnnualInterestRate AS float) / 400, d.DaysHeld / 365.0 * 4) - 1) AS decimal(18, 2)) AS InterestAccrued
FROM FixedDeposits AS f
CROSS APPLY (
    SELECT CASE
        WHEN @AsOf <= f.StartDate THEN 0
        WHEN @AsOf >= f.MaturityDate THEN DATEDIFF(day, f.StartDate, f.MaturityDate)
        ELSE DATEDIFF(day, f.StartDate, @AsOf) END AS DaysHeld
) AS d
WHERE f.Status = 'Active'
ORDER BY f.StartDate, f.FdNumber;

-- 3. Customer-wise deposit summary: savings balance + active FD principal.
--    Each customer has one savings account, so it is safe to group by its balance.
SELECT
    c.FullName,
    c.Email,
    ISNULL(a.Balance, 0)                               AS SavingsBalance,
    COUNT(f.Id)                                        AS ActiveFdCount,
    ISNULL(SUM(f.Principal), 0)                        AS ActiveFdPrincipal,
    ISNULL(a.Balance, 0) + ISNULL(SUM(f.Principal), 0) AS TotalDeposits
FROM Customers AS c
LEFT JOIN SavingsAccounts AS a ON a.CustomerId = c.Id
LEFT JOIN FixedDeposits AS f ON f.CustomerId = c.Id AND f.Status = 'Active'
WHERE c.Role = 'Customer'
GROUP BY c.Id, c.FullName, c.Email, a.Balance
ORDER BY TotalDeposits DESC;
