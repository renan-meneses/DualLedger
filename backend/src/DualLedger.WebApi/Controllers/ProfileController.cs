using System.Security.Claims;
using DualLedger.Application.DTOs;
using DualLedger.Application.Validators;
using DualLedger.Application.UseCases.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DualLedger.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProfileController : ControllerBase
{
    private readonly ProfileService _profileService;

    public ProfileController(ProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile(CancellationToken ct)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var profile = await _profileService.GetProfileAsync(userId, ct);
        return Ok(profile);
    }

    [HttpPatch("theme")]
    public async Task<IActionResult> UpdateTheme([FromBody] UpdateThemeDto dto, CancellationToken ct)
    {
        var validator = new UpdateThemeValidator();
        var result = await validator.ValidateAsync(dto, ct);
        if (!result.IsValid)
            return BadRequest(result.Errors);

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _profileService.UpdateThemeAsync(userId, dto.Theme, ct);
        return NoContent();
    }
}
