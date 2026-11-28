using ClaimsModule.Domain.Security;

namespace ClaimsModule.Application.Security.Contracts;

public sealed record NewDemoUser(Guid OrganizationId, string UserName, string NormalizedUserName,
    UserRole Role, string PasswordHash, string? RegistrationKeyHash, DateTimeOffset CreatedAt);

public sealed record StoredUser(Guid Id, Guid OrganizationId, string UserName, UserRole Role, string PasswordHash);
