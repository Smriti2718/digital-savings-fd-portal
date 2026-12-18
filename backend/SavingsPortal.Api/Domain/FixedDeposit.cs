namespace SavingsPortal.Api.Domain;

public enum FdStatus { Active, Matured, ClosedPremature }

public class FixedDeposit
{
    public int Id { get; set; }
    public string FdNumber { get; set; } = "";

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public int SavingsAccountId { get; set; }
    public SavingsAccount Account { get; set; } = null!;

    public decimal Principal { get; set; }
    public decimal AnnualInterestRate { get; set; }
    public int TenureMonths { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly MaturityDate { get; set; }
    public decimal MaturityAmount { get; set; }

    public FdStatus Status { get; set; } = FdStatus.Active;
    public DateOnly? ClosedOn { get; set; }
    public decimal? PayoutAmount { get; set; }
    public decimal? PenaltyAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}