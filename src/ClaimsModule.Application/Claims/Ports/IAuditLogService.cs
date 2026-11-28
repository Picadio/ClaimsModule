using ClaimsModule.Application.Claims.Contracts;

namespace ClaimsModule.Application.Claims.Ports;

public interface IAuditLogService
{
    void Append(ClaimAuditEvent entry);
}
