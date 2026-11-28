namespace ClaimsModule.Domain.Security;

public static class UserRoleNames
{
    public static UserRole FromName(string? name) => name switch
    {
        "handler" => UserRole.Handler,
        "supervisor" => UserRole.Supervisor,
        "manager" => UserRole.Manager,
        _ => UserRole.Unknown
    };

    public static string ToName(this UserRole role) => role switch
    {
        UserRole.Handler => "handler",
        UserRole.Supervisor => "supervisor",
        UserRole.Manager => "manager",
        UserRole.Unknown => "unknown",
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, null)
    };
}
