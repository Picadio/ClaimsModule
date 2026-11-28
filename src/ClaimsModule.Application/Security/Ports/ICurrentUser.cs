using ClaimsModule.Application.Security.Contracts;
namespace ClaimsModule.Application.Security.Ports;

public interface ICurrentUser
{
    UserIdentity Identity { get; }
}
