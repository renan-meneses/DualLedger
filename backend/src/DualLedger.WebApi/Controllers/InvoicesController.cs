using DualLedger.Application.UseCases.Invoices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DualLedger.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly InvoiceService _invoiceService;

    public InvoicesController(InvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpGet("credit-card/{creditCardId}")]
    public async Task<IActionResult> GetByCreditCard(Guid creditCardId, CancellationToken ct)
    {
        var invoices = await _invoiceService.GetByCreditCardAsync(creditCardId, ct);
        return Ok(invoices);
    }

    [HttpGet("{invoiceId}/transactions")]
    public async Task<IActionResult> GetTransactions(Guid invoiceId, CancellationToken ct)
    {
        var transactions = await _invoiceService.GetInvoiceTransactionsAsync(invoiceId, ct);
        return Ok(transactions);
    }
}
