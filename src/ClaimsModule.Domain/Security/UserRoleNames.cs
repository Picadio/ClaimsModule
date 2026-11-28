namespace ClaimsModule.Domain.Security;

public static class UserRoleNames
{
    private const string Handler = "handler";
    private const string Supervisor = "supervisor";
    private const string Manager = "manager";
    private const string Unknown = "unknown";
    
    public static UserRole FromName(string? name) => name switch
    {
        Handler => UserRole.Handler,
        Supervisor => UserRole.Supervisor,
        Manager => UserRole.Manager,
        _ => UserRole.Unknown
    };

    public static string ToName(this UserRole role) => role switch
    {
        UserRole.Handler => Handler,
        UserRole.Supervisor => Supervisor,
        UserRole.Manager => Manager,
        UserRole.Unknown => Unknown,
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, null)
    };
}
