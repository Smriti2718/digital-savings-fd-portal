using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SavingsPortal.Api.Domain;
using SavingsPortal.Api.Services;

namespace SavingsPortal.Api.Controllers;

public record OpenFdRequest(decimal Amount, int TenureMonths);

[ApiController]
[Route("api/fixed-deposits")]
[Authorize(Roles = "Customer")]
public class FixedDepositsController(FixedDepositService fds) : ControllerBase
{
    private int CustomerId => int.Parse(User.FindFirstValue("sub")!);

    [HttpGet("product")]
    public FdProductDto GetProduct() => fds.GetProduct();

    [HttpGet("quote")]
    public FdQuoteDto Quote(decimal amount, int tenureMonths) => fds.Quote(amount, tenureMonths);

    [HttpGet]
    public Task<List<FixedDepositDto>> List() => fds.ListAsync(CustomerId);

    [HttpPost]
    public Task<FixedDepositDto> Open(OpenFdRequest request) =>
        fds.OpenAsync(CustomerId, request.Amount, request.TenureMonths);

    [HttpGet("{id:int}/closure-quote")]
    public Task<PrematureClosureResult> ClosureQuote(int id) => fds.PreviewClosureAsync(CustomerId, id);

    [HttpPost("{id:int}/close")]
    public Task<FixedDepositDto> Close(int id) => fds.CloseEarlyAsync(CustomerId, id);
}