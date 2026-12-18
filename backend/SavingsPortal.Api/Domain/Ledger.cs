namespace SavingsPortal.Api.Domain;

public static class Ledger
{
        public static bool IsCredit(TransactionType type) =>
        type is TransactionType.Deposit
            or TransactionType.InterestCredit
            or TransactionType.FdMaturity
            or TransactionType.FdPrematureClosure;

    public static AccountTransaction Post(
        SavingsAccount account, TransactionType type, decimal amount, string description, DateTime utcNow)
    {
        if (amount <= 0)
            throw new DomainException("Amount must be greater than zero.");
        if (decimal.Round(amount, 2) != amount)
            throw new DomainException("Amount cannot have more than two decimal places.");

        var newBalance = IsCredit(type) ? account.Balance + amount : account.Balance - amount;
        if (newBalance < 0)
            throw new DomainException($"Insufficient balance. Available: {account.Balance:0.00}");

        account.Balance = newBalance;
        var transaction = new AccountTransaction
        {
            Account = account,
            Type = type,
            Amount = amount,
            BalanceAfter = newBalance,
            Description = description,
            CreatedAt = utcNow
        };
        account.Transactions.Add(transaction);
        return transaction;
    }
}