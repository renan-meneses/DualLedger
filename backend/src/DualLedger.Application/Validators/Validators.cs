using FluentValidation;
using DualLedger.Application.DTOs;

namespace DualLedger.Application.Validators;

public sealed class CreateTransactionValidator : AbstractValidator<CreateTransactionRequest>
{
    public CreateTransactionValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Amount must be greater than zero.");
        RuleFor(x => x.Type).Must(t => t is "Credit" or "Debit").WithMessage("Type must be 'Credit' or 'Debit'.");
        RuleFor(x => x.CompetenceDate).NotEmpty();
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        RuleFor(x => x.TotalInstallments).InclusiveBetween(1, 48);
    }
}

public sealed class CreditCardPurchaseValidator : AbstractValidator<CreditCardPurchaseRequest>
{
    public CreditCardPurchaseValidator()
    {
        RuleFor(x => x.CreditCardId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        RuleFor(x => x.PurchaseDate).NotEmpty();
        RuleFor(x => x.TotalInstallments).InclusiveBetween(1, 48);
    }
}

public sealed class BridgeOperationValidator : AbstractValidator<BridgeOperationRequest>
{
    public BridgeOperationValidator()
    {
        RuleFor(x => x.SourceAccountId).NotEmpty();
        RuleFor(x => x.TargetAccountId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        RuleFor(x => x.OperationType)
            .Must(t => t is "ProLabore" or "Dividend" or "CapitalInjection")
            .WithMessage("OperationType must be 'ProLabore', 'Dividend', or 'CapitalInjection'.");
    }
}

public sealed class CreateAccountValidator : AbstractValidator<CreateAccountRequest>
{
    public CreateAccountValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Type).Must(t => t is "Checking" or "Savings").WithMessage("Type must be 'Checking' or 'Savings'.");
    }
}

public sealed class UpdateThemeValidator : AbstractValidator<UpdateThemeDto>
{
    public UpdateThemeValidator()
    {
        RuleFor(x => x.Theme).Must(t => t is "light" or "dark").WithMessage("Theme must be 'light' or 'dark'.");
    }
}

public sealed class RegisterValidator : AbstractValidator<RegisterRequest>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(300);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).MaximumLength(100);
    }
}

public sealed class LoginValidator : AbstractValidator<LoginRequest>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}
