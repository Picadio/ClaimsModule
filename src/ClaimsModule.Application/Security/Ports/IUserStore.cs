using ClaimsModule.Application.Security.Contracts;
namespace ClaimsModule.Application.Security.Ports;

public interface IUserStore
{
    Task<StoredUser?> FindForLoginAsync(Guid organizationId, string normalizedUserName, CancellationToken cancellationToken);
    Task<IReadOnlyList<UserReference>> ListAsync(Guid organizationId, CancellationToken cancellationToken);
    Task<StoredUser?> FindRegistrationAsync(Guid organizationId, string keyHash, CancellationToken cancellationToken);
    Task<Guid?> TryCreateAsync(NewDemoUser user, CancellationToken cancellationToken);
    Task<IReadOnlyDictionary<Guid, string>> FindDisplayNamesAsync(Guid organizationId, Guid[] userIds,
        CancellationToken cancellationToken);
}
