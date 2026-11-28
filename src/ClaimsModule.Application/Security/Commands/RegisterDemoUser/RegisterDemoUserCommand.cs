using ClaimsModule.Application.Claims.Services;
using ClaimsModule.Application.Exceptions;
using ClaimsModule.Application.Security.Contracts;
using ClaimsModule.Application.Security.Ports;
using ClaimsModule.Domain.Security;
using MediatR;

namespace ClaimsModule.Application.Security.Commands.RegisterDemoUser;

public sealed record RegisterDemoUserCommand(Guid OrganizationId, RegisterDemoUserRequest Request, string? IdempotencyKey)
    : IRequest<UserReference>;

public sealed record RegisterDemoUserRequest(string Username, string Password, string Role);

internal sealed class RegisterDemoUserHandler(IUserStore users, IUserPasswordHasher passwords, TimeProvider clock)
    : IRequestHandler<RegisterDemoUserCommand, UserReference>
{
    public async Task<UserReference> Handle(RegisterDemoUserCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var username = request.Username.Trim();
        var role = UserRoleNames.FromName(request.Role);
        var key = IdempotencyFingerprint.HashKey(command.IdempotencyKey);
        var existing = await ReadRegistrationAsync(command.OrganizationId, key, cancellationToken);
        if (existing is not null)
        {
            return Replay(existing, username, role, request.Password);
        }

        var user = new NewDemoUser(command.OrganizationId, username, username.ToUpperInvariant(), role,
            passwords.Hash(username, request.Password), key, clock.GetUtcNow());
        if (await users.TryCreateAsync(user, cancellationToken) is { } id)
        {
            return new UserReference(id, username, request.Role);
        }

        existing = await ReadRegistrationAsync(command.OrganizationId, key, cancellationToken);
        return existing is not null ? Replay(existing, username, role, request.Password) : throw new UsernameUnavailableException();
    }

    private Task<StoredUser?> ReadRegistrationAsync(Guid organizationId, string? key, CancellationToken cancellationToken) =>
        key is null ? Task.FromResult<StoredUser?>(null) : users.FindRegistrationAsync(organizationId, key, cancellationToken);

    private UserReference Replay(StoredUser user, string username, UserRole role, string password) =>
        user.UserName == username && user.Role == role &&
        passwords.Verify(user.UserName, user.PasswordHash, password)
            ? new UserReference(user.Id, user.UserName, user.Role.ToName())
            : throw new IdempotencyConflictException();
}
