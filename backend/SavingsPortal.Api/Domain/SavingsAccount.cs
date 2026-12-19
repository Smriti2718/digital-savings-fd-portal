namespace SavingsPortal.Api.Domain;

public class SavingsAccount
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public string AccountNumber { get; set; } = "";
    public decimal Balance { get; set; }
    public DateOnly OpenedOn { get; set; }

    // Savings interest: rate in % per year, interest earned but not yet credited (4 decimals),
    // and the dates the job has processed up to. These dates make the job safe to run twice.
    public decimal AnnualInterestRate { get; set; }
    public decimal AccruedInterest { get; set; }
    public DateOnly LastAccrualDate { get; set; }
    public DateOnly LastInterestCreditDate { get; set; }

    public byte[] RowVersion { get; set; } = [];

    public List<AccountTransaction> Transactions { get; set; } = [];
}
