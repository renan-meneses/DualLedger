using System.Security.Claims;
using DualLedger.Application.DTOs;
using DualLedger.Application.UseCases.Accounts;
using DualLedger.Application.Validators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DualLedger.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly AccountService _accountService;

    public AccountsController(AccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountRequest request, CancellationToken ct)
    {
        var validator = new CreateAccountValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return BadRequest(validation.Errors);

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var account = await _accountService.CreateAsync(request, userId, ct);
        return CreatedAtAction(nameof(GetMyAccounts), null, account);
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyAccounts(CancellationToken ct)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var accounts = await _accountService.GetUserAccountsAsync(userId, ct);
        return Ok(accounts);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(Guid userId, CancellationToken ct)
    {
        var accounts = await _accountService.GetUserAccountsAsync(userId, ct);
        return Ok(accounts);
    }

    [HttpGet("company/{companyId}")]
    public async Task<IActionResult> GetByCompany(Guid companyId, CancellationToken ct)
    {
        var accounts = await _accountService.GetCompanyAccountsAsync(companyId, ct);
        return Ok(accounts);
    }
}
