using ClaimsModule.Domain.Security;

namespace ClaimsModule.Application.Security.Contracts;

public sealed record UserIdentity(Guid UserId, Guid OrganizationEntityId, UserRole Role);
