namespace SavingsPortal.Api.Domain;

public enum UserRole { Customer, Admin }

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Customer;
    public DateTime CreatedAt { get; set; }
    public SavingsAccount? Account { get; set; }
    public List<FixedDeposit> FixedDeposits { get; set; } = [];
}