using Microsoft.AspNetCore.Mvc;
using SavingsPortal.Api.Domain;
using SavingsPortal.Api.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace SavingsPortal.Api.Controllers;

public record AmountRequest(decimal Amount);

[Authorize(Roles = "Customer")]
[ApiController]
[Route("api/account")]
public class AccountController(AccountService accounts) : ControllerBase
{
    // The customer id comes ONLY from the signed token, never from the request.
    private int CustomerId => int.Parse(User.FindFirstValue("sub")!);

    [HttpGet]
    public async Task<ActionResult<AccountSummaryDto>> GetSummary()
    {
        try
        {
            return await accounts.GetSummaryAsync(CustomerId);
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
            return await accounts.DepositAsync(CustomerId, request.Amount);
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
            return await accounts.WithdrawAsync(CustomerId, request.Amount);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}