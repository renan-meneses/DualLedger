using DualLedger.Application.DTOs;
using DualLedger.Domain.Interfaces;

namespace DualLedger.Application.UseCases.Profile;

public sealed class ProfileService
{
    private readonly IUserRepository _userRepository;
    private readonly ICompanyRepository _companyRepository;

    public ProfileService(IUserRepository userRepository, ICompanyRepository companyRepository)
    {
        _userRepository = userRepository;
        _companyRepository = companyRepository;
    }

    public async Task<ProfileInfo> GetProfileAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct)
            ?? throw new InvalidOperationException("User not found.");

        var companies = await _companyRepository.GetByUserIdAsync(userId, ct);
        var companyDtos = companies.Select(c => new CompanyDto(c.Id, c.UserId, c.RegisteredName, c.TaxId)).ToList();

        return new ProfileInfo(user.Id, user.Name, user.Email, companyDtos, IsPersonalActive: true);
    }

    public async Task UpdateThemeAsync(Guid userId, string theme, CancellationToken ct = default)
    {
        if (theme is not "light" and not "dark")
            throw new ArgumentException("Theme must be 'light' or 'dark'.");

        await _userRepository.UpdateThemeAsync(userId, theme, ct);
    }
}
