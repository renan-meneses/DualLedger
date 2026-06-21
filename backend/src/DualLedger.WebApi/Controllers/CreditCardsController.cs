using DualLedger.Application.DTOs;
using DualLedger.Application.UseCases.CreditCards;
using DualLedger.Application.Validators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DualLedger.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CreditCardsController : ControllerBase
{
    private readonly CreditCardService _creditCardService;

    public CreditCardsController(CreditCardService creditCardService)
    {
        _creditCardService = creditCardService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountId,
        [FromQuery] string name,
        [FromQuery] decimal limitTotal,
        [FromQuery] int closingDay,
        [FromQuery] int dueDay,
        CancellationToken ct)
    {
        var card = await _creditCardService.CreateAsync(accountId, name, limitTotal, closingDay, dueDay, ct);
        return CreatedAtAction(nameof(GetByAccount), new { accountId }, card);
    }

    [HttpGet("account/{accountId}")]
    public async Task<IActionResult> GetByAccount(Guid accountId, CancellationToken ct)
    {
        var cards = await _creditCardService.GetByAccountAsync(accountId, ct);
        return Ok(cards);
    }

    [HttpPost("purchase")]
    public async Task<IActionResult> ProcessPurchase([FromBody] CreditCardPurchaseRequest request, CancellationToken ct)
    {
        var validator = new CreditCardPurchaseValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors);

        var invoice = await _creditCardService.ProcessPurchaseAsync(request, ct);
        return Ok(invoice);
    }
}
