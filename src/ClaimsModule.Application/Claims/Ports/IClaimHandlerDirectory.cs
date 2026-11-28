namespace ClaimsModule.Application.Claims.Ports;

public interface IClaimHandlerDirectory
{
    Task<bool> IsHandlerAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Guid>> FindByNameAsync(Guid organizationId, string name, CancellationToken cancellationToken);
}
