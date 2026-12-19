namespace SavingsPortal.Api.Domain;

// Audit record: one row per interest run, so the bank can answer "when did interest run and what did it pay?"
public class InterestRunLog
{
    public int Id { get; set; }
    public DateTime RunAt { get; set; }
    public DateOnly AsOfDate { get; set; }
    public string TriggeredBy { get; set; } = "";
    public int AccountsAccrued { get; set; }
    public decimal InterestAccrued { get; set; }
    public int AccountsCredited { get; set; }
    public decimal InterestCredited { get; set; }
    public int FdsMatured { get; set; }
    public decimal FdPayout { get; set; }
}
