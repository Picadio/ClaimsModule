using ClaimsModule.Domain.Common;
using ClaimsModule.Domain.Security;
using ClaimsModule.Persistence.Claims;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ClaimsModule.IntegrationTests.Claims;

public sealed class ClaimsModelTests
{
    [Fact]
    public void MappedEntitiesBelongToDomain()
    {
        using var db = CreateContext();

        Assert.All(db.Model.GetEntityTypes(), entity =>
            Assert.Equal(typeof(OrganizationRecord).Assembly, entity.ClrType.Assembly));
    }

    [Fact]
    public void SqlServerModelMatchesMigrationSnapshot()
    {
        using var db = CreateContext();

        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Theory]
    [InlineData(UserRole.Handler, "handler")]
    [InlineData(UserRole.Supervisor, "supervisor")]
    [InlineData(UserRole.Manager, "manager")]
    public void UserRoleUsesExistingSqlValues(UserRole role, string storedValue)
    {
        using var db = CreateContext();
        var property = db.Model.FindEntityType(typeof(ApplicationUser))!.FindProperty(nameof(ApplicationUser.Role))!;
        var converter = property.GetTypeMapping().Converter!;

        Assert.Equal(storedValue, converter.ConvertToProvider(role));
        Assert.Equal(role, converter.ConvertFromProvider(storedValue));
        Assert.Equal(UserRole.Unknown, converter.ConvertFromProvider("invalid"));
    }

    private static ClaimsDbContext CreateContext() => new(new DbContextOptionsBuilder<ClaimsDbContext>()
        .UseSqlServer("Server=localhost;Database=unused;Integrated Security=True")
        .Options);
}
