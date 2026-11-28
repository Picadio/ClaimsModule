using ClaimsModule.Domain.Claims;

namespace ClaimsModule.Application.Claims.Contracts;

public sealed record ClaimPartyDto(Guid Id, ClaimPartyRole Role, ClaimPartyType PartyType, string? FirstName,
    string? LastName, string? CompanyName, string? Email, string? Phone, string? Notes, bool IsActive);

public sealed record ClaimRiskDto(Guid Id, RiskAssetType AssetType, string AssetDescription, string? DamageDescription,
    string? AssetReference, bool IsPrimary);

public sealed record ClaimWarningDto(string Code, string Field, string Message);
