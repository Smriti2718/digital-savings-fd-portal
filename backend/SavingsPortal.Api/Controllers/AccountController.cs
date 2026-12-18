using Microsoft.AspNetCore.Mvc;
using SavingsPortal.Api.Domain;
using SavingsPortal.Api.Services;

namespace SavingsPortal.Api.Controllers;

public record AmountRequest(decimal Amount);

[ApiController]
[Route("api/account")]
public class AccountController(AccountService accounts) : ControllerBase
{
    // TEMPORARY until login in Step 4: every request acts as customer 1.
    private const int DemoCustomerId = 1;

    [HttpGet]
    public async Task<ActionResult<AccountSummaryDto>> GetSummary()
    {
        try
        {
            return await accounts.GetSummaryAsync(DemoCustomerId);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("deposit")]
    public async Task<ActionResult<TransactionDto>> Deposit(AmountRequest request)
    {
        try
        {
            return await accounts.DepositAsync(DemoCustomerId, request.Amount);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("withdraw")]
    public async Task<ActionResult<TransactionDto>> Withdraw(AmountRequest request)
    {
        try
        {
            return await accounts.WithdrawAsync(DemoCustomerId, request.Amount);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}