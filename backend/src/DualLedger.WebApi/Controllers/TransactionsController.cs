using DualLedger.Application.DTOs;
using DualLedger.Application.UseCases.Transactions;
using DualLedger.Application.Validators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DualLedger.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly TransactionService _transactionService;

    public TransactionsController(TransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTransactionRequest request, CancellationToken ct)
    {
        var validator = new CreateTransactionValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors);

        var transaction = await _transactionService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetByAccount), new { accountId = request.AccountId }, transaction);
    }

    [HttpPost("bridge")]
    public async Task<IActionResult> ExecuteBridge([FromBody] BridgeOperationRequest request, CancellationToken ct)
    {
        var validator = new BridgeOperationValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors);

        var (outflow, inflow) = await _transactionService.ExecuteBridgeAsync(request, ct);
        return Ok(new { Outflow = outflow, Inflow = inflow });
    }

    [HttpGet("account/{accountId}")]
    public async Task<IActionResult> GetByAccount(Guid accountId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await _transactionService.GetByAccountAsync(accountId, page, pageSize, ct);
        return Ok(result);
    }
}
