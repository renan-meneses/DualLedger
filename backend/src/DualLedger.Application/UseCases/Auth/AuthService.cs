using DualLedger.Domain.Entities;
using DualLedger.Domain.Interfaces;

namespace DualLedger.Application.UseCases.Auth;

public sealed class AuthService
{
    private readonly IUserRepository _userRepo;

    public AuthService(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    public async Task<User> RegisterAsync(string name, string email, string password, CancellationToken ct)
    {
        var existing = await _userRepo.GetByEmailAsync(email, ct);
        if (existing is not null)
            throw new InvalidOperationException("Email already registered.");

        var hash = BCrypt.Net.BCrypt.HashPassword(password);
        var user = new User(name, email, hash);
        await _userRepo.AddAsync(user, ct);
        return user;
    }

    public async Task<User> LoginAsync(string email, string password, CancellationToken ct)
    {
        var user = await _userRepo.GetByEmailAsync(email, ct);
        if (user is null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        return user;
    }
}
