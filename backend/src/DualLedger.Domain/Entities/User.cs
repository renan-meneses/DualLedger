using DualLedger.Domain.Enums;

namespace DualLedger.Domain.Entities;

public sealed class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public ThemePreference ThemePreference { get; private set; }

    private User() { }

    public User(string name, string email, string passwordHash)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        ThemePreference = ThemePreference.Light;
    }

    public void SetThemePreference(ThemePreference preference)
    {
        ThemePreference = preference;
    }
}
