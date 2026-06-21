namespace DualLedger.Application.DTOs;

public record UserDto(Guid Id, string Name, string Email, string ThemePreference);

public record UpdateThemeDto(string Theme);

public record CompanyDto(Guid Id, Guid UserId, string RegisteredName, string TaxId);

public record AccountDto(Guid Id, Guid UserId, Guid? CompanyId, string Name, string Type, decimal Balance);

public record CreditCardDto(Guid Id, Guid AccountId, string Name, decimal LimitTotal, decimal LimitAvailable, int ClosingDay, int DueDay);

public record InvoiceDto(Guid Id, Guid CreditCardId, int MonthReference, int YearReference, DateOnly DueDate, string Status, decimal TotalAmount);

public record TransactionDto(
    Guid Id, Guid AccountId, Guid? InvoiceId, Guid? CategoryId,
    decimal Amount, string Type, DateTime CompetenceDate,
    DateTime? PaymentDate, string Status, int CurrentInstallment,
    int TotalInstallments, string Description);

public record CreateTransactionRequest(
    Guid AccountId, decimal Amount, string Type, DateTime CompetenceDate,
    string Description, Guid? CategoryId, int TotalInstallments = 1);

public record CreditCardPurchaseRequest(
    Guid CreditCardId, decimal Amount, string Description,
    DateTime PurchaseDate, Guid? CategoryId, int TotalInstallments = 1);

public record BridgeOperationRequest(
    Guid SourceAccountId, Guid TargetAccountId, decimal Amount,
    string Description, DateTime CompetenceDate, string OperationType);

public record PaginatedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize);

public record ProfileInfo(Guid UserId, string UserName, string Email, List<CompanyDto> Companies, bool IsPersonalActive);

public record CreateAccountRequest(string Name, string Type, Guid? CompanyId = null);

public record RegisterRequest(string Name, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(Guid UserId, string Name, string Email, string Token);
