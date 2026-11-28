using ClaimsModule.Domain.Reserves;

namespace ClaimsModule.Application.Reserves.Contracts;

public sealed record InitialReserveRequest(ReserveComponentType? Component, decimal Amount);
