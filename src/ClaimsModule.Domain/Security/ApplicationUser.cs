using ClaimsModule.Domain.Common;

namespace ClaimsModule.Domain.Security;

public sealed class ApplicationUser : OrganizationRecord
{
    public string UserName { get; private set; } = null!;
    public string NormalizedUserName { get; private set; } = null!;
    public string DisplayName { get; private set; } = null!;
    public UserRole Role { get; private set; }
    public string PasswordHash { get; private set; } = null!;
    public string? RegistrationKeyHash { get; private set; }

    private ApplicationUser()
    {
    }

    public ApplicationUser(Guid organizationId, string userName, string normalizedUserName, UserRole role,
        string passwordHash, string? registrationKeyHash, DateTimeOffset createdAt) : base(organizationId, null, createdAt)
    {
        UserName = userName;
        NormalizedUserName = normalizedUserName;
        DisplayName = userName;
        Role = role;
        PasswordHash = passwordHash;
        RegistrationKeyHash = registrationKeyHash;
    }
}
