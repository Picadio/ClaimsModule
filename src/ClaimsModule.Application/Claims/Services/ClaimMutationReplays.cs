using System.Text.Json;
using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Exceptions;

namespace ClaimsModule.Application.Claims.Services;

internal sealed class ClaimMutationReplays(IClaimMutationStore store)
{
    public async Task<T?> ReadAsync<T>(Guid claimId, Guid actorId, ClaimMutationKey key, CancellationToken cancellationToken)
        where T : class
    {
        if (key.KeyHash is null ||
            await store.FindAsync(claimId, actorId, key.KeyHash, cancellationToken) is not { } existing)
        {
            return null;
        }

        if (existing.RequestHash != key.RequestHash)
        {
            throw new IdempotencyConflictException();
        }

        return JsonSerializer.Deserialize<T>(existing.ResponseJson)!;
    }

    public void Record<T>(Guid claimId, Guid actorId, DateTimeOffset utc, ClaimMutationKey key, T result)
    {
        if (key.KeyHash is not null)
        {
            store.Add(new StoredClaimMutation(claimId, actorId, utc, key.KeyHash, key.RequestHash!,
                JsonSerializer.Serialize(result)));
        }
    }
}
