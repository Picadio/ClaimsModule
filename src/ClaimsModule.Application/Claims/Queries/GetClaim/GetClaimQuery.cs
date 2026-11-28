using AutoMapper;
using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Documents.Contracts;
using ClaimsModule.Application.Documents.Ports;
using ClaimsModule.Application.Documents.Services;
using ClaimsModule.Application.Reserves.Contracts;
using ClaimsModule.Application.Reserves.Ports;
using ClaimsModule.Domain.Claims;
using MediatR;

namespace ClaimsModule.Application.Claims.Queries.GetClaim;

public sealed record GetClaimQuery(Guid Id) : IRequest<ClaimDetail?>;

public sealed record ClaimDetail(Guid Id, string ClaimNumber, ClaimStatus Status, string ClaimType, Guid? PolicyId,
    string? PolicyNumber, string? ClientName, DateTimeOffset ReportedAt, LossDetails LossEvent,
    IReadOnlyList<ClaimPartyDto> Parties, IReadOnlyList<ClaimRiskDto> RiskObjects, IReadOnlyList<ClaimWarningDto> Warnings)
{
    public Guid? AssignedHandlerId { get; init; }
    public DateTimeOffset? ClosedAt { get; init; }
    public string? ClosureReason { get; init; }
    public ClaimSeverity Severity { get; init; }
    public string? Notes { get; init; }
    public bool IsSlaBreached { get; init; }
    public DateTimeOffset? LastSlaBreachAt { get; init; }
    public IReadOnlyList<ClaimAuditItem> RecentAuditEntries { get; init; } = [];
    public IReadOnlyList<ClaimDocumentDto> Documents { get; init; } = [];
    public IReadOnlyList<ReserveBalance> ReserveBalances { get; init; } = [];
}

internal sealed class GetClaimHandler(IClaimStore store, IClaimAuditReader audit, IReserveStore reserves, IMapper mapper,
    IClaimDocumentStore documents, DocumentLinks links, TimeProvider clock)
    : IRequestHandler<GetClaimQuery, ClaimDetail?>
{
    public async Task<ClaimDetail?> Handle(GetClaimQuery request, CancellationToken cancellationToken)
    {
        var claim = await store.FindAsync(request.Id, cancellationToken);
        if (claim is null)
        {
            return null;
        }

        var recent = await audit.ReadPageAsync(claim.Id, page: 1, pageSize: 10, cancellationToken);
        if (recent is null)
        {
            return null;
        }

        var balances = await reserves.ReadBalancesAsync(claim.Id, cancellationToken);
        var attachments = await documents.ListAsync(claim.Id, cancellationToken);
        return mapper.Map<ClaimDetail>(claim) with
        {
            RecentAuditEntries = recent.Items,
            ReserveBalances = balances,
            Documents = attachments?.Select(links.Create).ToArray() ?? [],
            IsSlaBreached = claim.IsSlaBreached(clock.GetUtcNow())
        };
    }
}
