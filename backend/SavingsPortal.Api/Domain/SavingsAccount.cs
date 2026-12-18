namespace SavingsPortal.Api.Domain;

public class SavingsAccount
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public string AccountNumber { get; set; } = "";
    public decimal Balance { get; set; }
    public DateOnly OpenedOn { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public List<AccountTransaction> Transactions { get; set; } = [];
}