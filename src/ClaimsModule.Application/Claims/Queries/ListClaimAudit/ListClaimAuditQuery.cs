using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Ports;
using MediatR;

namespace ClaimsModule.Application.Claims.Queries.ListClaimAudit;

public sealed record ListClaimAuditQuery : IRequest<ClaimAuditPage?>
{
    public Guid ClaimId { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

public sealed record ClaimAuditPage(IReadOnlyList<ClaimAuditItem> Items, int Page, int PageSize, int TotalCount);

internal sealed class ListClaimAuditHandler(IClaimAuditReader audit) : IRequestHandler<ListClaimAuditQuery, ClaimAuditPage?>
{
    public Task<ClaimAuditPage?> Handle(ListClaimAuditQuery query, CancellationToken cancellationToken) =>
        audit.ReadPageAsync(query.ClaimId, query.Page, query.PageSize, cancellationToken);
}
