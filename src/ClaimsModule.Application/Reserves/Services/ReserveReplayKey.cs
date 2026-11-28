using ClaimsModule.Application.Claims.Services;

namespace ClaimsModule.Application.Reserves.Services;

internal readonly record struct ReserveReplayKey(string? KeyHash, string? RequestHash)
{
    public static ReserveReplayKey Create<T>(string? key, T request) => key is null
        ? default : new(IdempotencyFingerprint.HashKey(key), IdempotencyFingerprint.HashRequest(request));
}
