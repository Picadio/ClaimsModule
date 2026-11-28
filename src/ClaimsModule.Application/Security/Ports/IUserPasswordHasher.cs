namespace ClaimsModule.Application.Security.Ports;

public interface IUserPasswordHasher
{
    string Hash(string username, string password);
    bool Verify(string username, string passwordHash, string password);
}
