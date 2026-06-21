using DualLedger.Application.DTOs;
using DualLedger.Domain.Entities;
using DualLedger.Domain.Enums;
using DualLedger.Domain.Interfaces;

namespace DualLedger.Application.UseCases.Accounts;

public sealed class AccountService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ICompanyRepository _companyRepository;

    public AccountService(IAccountRepository accountRepository, ICompanyRepository companyRepository)
    {
        _accountRepository = accountRepository;
        _companyRepository = companyRepository;
    }

    public async Task<AccountDto> CreateAsync(CreateAccountRequest request, Guid userId, CancellationToken ct = default)
    {
        if (request.CompanyId.HasValue)
        {
            var company = await _companyRepository.GetByIdAsync(request.CompanyId.Value, ct);
            if (company is null || company.UserId != userId)
                throw new InvalidOperationException("Company not found or does not belong to the user.");
        }

        var type = Enum.Parse<AccountType>(request.Type);
        var account = new Account(userId, request.Name, type, request.CompanyId);

        await _accountRepository.AddAsync(account, ct);

        return MapToDto(account);
    }

    public async Task<IReadOnlyList<AccountDto>> GetUserAccountsAsync(Guid userId, CancellationToken ct = default)
    {
        var accounts = await _accountRepository.GetByUserIdAsync(userId, ct);
        return accounts.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<AccountDto>> GetCompanyAccountsAsync(Guid companyId, CancellationToken ct = default)
    {
        var accounts = await _accountRepository.GetByCompanyIdAsync(companyId, ct);
        return accounts.Select(MapToDto).ToList();
    }

    private static AccountDto MapToDto(Account a) => new(a.Id, a.UserId, a.CompanyId, a.Name, a.Type.ToString(), a.Balance);
}
