namespace SavingsPortal.Api.Domain;

public enum TransactionType { Deposit, Withdrawal, InterestCredit }

public class AccountTransaction
{
    public long Id { get; set; }

    public int SavingsAccountId { get; set; }
    public SavingsAccount Account { get; set; } = null!;

    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceAfter { get; set; }
    public string Description { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}