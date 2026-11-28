namespace ClaimsModule.Application.Claims.Services;

internal readonly record struct ClaimMutationKey(string? KeyHash, string? RequestHash)
{
    public static ClaimMutationKey Create<T>(string? key, T request) => key is null
        ? default : new(IdempotencyFingerprint.HashKey(key), IdempotencyFingerprint.HashRequest(request));
}
