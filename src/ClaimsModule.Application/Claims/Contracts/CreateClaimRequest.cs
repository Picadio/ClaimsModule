using System.Text.Json.Serialization;
using ClaimsModule.Application.Reserves.Contracts;
using ClaimsModule.Domain.Claims;

namespace ClaimsModule.Application.Claims.Contracts;

public sealed record CreateClaimRequest(Guid? PolicyId, string ClaimType, LossDetails LossEvent,
    IReadOnlyList<PartyDetails> Parties, IReadOnlyList<RiskDetails>? RiskObjects = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] InitialReserveRequest? InitialReserve = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] ClaimSeverity? Severity = null);
