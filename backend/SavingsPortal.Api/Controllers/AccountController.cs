using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SavingsPortal.Api.Services;

namespace SavingsPortal.Api.Controllers;

public record AmountRequest(decimal Amount);

[ApiController]
[Route("api/account")]
[Authorize(Roles = "Customer")]
public class AccountController(AccountService accounts) : ControllerBase
{
    private int CustomerId => int.Parse(User.FindFirstValue("sub")!);

    [HttpGet]
    public Task<AccountSummaryDto> GetSummary() => accounts.GetSummaryAsync(CustomerId);

    [HttpGet("balance-history")]
    public Task<List<BalancePointDto>> BalanceHistory() => accounts.BalanceHistoryAsync(CustomerId);

    [HttpPost("deposit")]
    public Task<TransactionDto> Deposit(AmountRequest request) => accounts.DepositAsync(CustomerId, request.Amount);

    [HttpPost("withdraw")]
    public Task<TransactionDto> Withdraw(AmountRequest request) => accounts.WithdrawAsync(CustomerId, request.Amount);
}