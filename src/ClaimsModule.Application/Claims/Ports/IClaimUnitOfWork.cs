namespace ClaimsModule.Application.Claims.Ports;

public interface IClaimUnitOfWork
{
    Task<T> ExecuteClaimReadAsync<T>(Guid claimId, Func<CancellationToken, Task<T>> read,
        CancellationToken cancellationToken);
    Task<T> ExecuteIntakeAsync<T>(Func<CancellationToken, Task<T>> work, CancellationToken cancellationToken);
    Task<T> ExecuteClaimWriteAsync<T>(Guid claimId, Func<CancellationToken, Task<T>> work,
        CancellationToken cancellationToken);
    Task<T> ExecuteClaimJobAsync<T>(Guid claimId, Func<CancellationToken, Task<T>> work,
        CancellationToken cancellationToken);
    Task SaveAsync(CancellationToken cancellationToken);
}
