namespace ClaimsModule.Application.Security.Contracts;

public sealed record UserReference(Guid UserId, string DisplayName, string Role);
