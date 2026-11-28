using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Security.Contracts;
using ClaimsModule.Application.Security.Ports;
using ClaimsModule.Domain.Security;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ClaimsModule.Persistence.Claims.Stores;

internal sealed class SqlUserStore(ClaimsDbContext db) : IUserStore, IClaimHandlerDirectory
{
    public Task<StoredUser?> FindForLoginAsync(Guid organizationId, string normalizedUserName, CancellationToken cancellationToken) =>
        ActiveUsers(organizationId).Where(user => user.NormalizedUserName == normalizedUserName)
            .Select(user => new StoredUser(user.Id, user.OrganizationEntityId, user.UserName, user.Role, user.PasswordHash))
            .SingleOrDefaultAsync(cancellationToken);

    public Task<StoredUser?> FindRegistrationAsync(Guid organizationId, string keyHash, CancellationToken cancellationToken) =>
        ActiveUsers(organizationId).Where(user => user.RegistrationKeyHash == keyHash)
            .Select(user => new StoredUser(user.Id, user.OrganizationEntityId, user.UserName, user.Role, user.PasswordHash))
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<Guid?> TryCreateAsync(NewDemoUser user, CancellationToken cancellationToken)
    {
        var entry = db.Add(new ApplicationUser(user.OrganizationId, user.UserName, user.NormalizedUserName,
            user.Role, user.PasswordHash, user.RegistrationKeyHash, user.CreatedAt));
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return entry.Entity.Id;
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            entry.State = EntityState.Detached;
            return null;
        }
    }

    public async Task<IReadOnlyDictionary<Guid, string>> FindDisplayNamesAsync(Guid organizationId, Guid[] userIds,
        CancellationToken cancellationToken) =>
        await db.Set<ApplicationUser>().IgnoreQueryFilters().AsNoTracking()
            .Where(user => user.OrganizationEntityId == organizationId && userIds.Contains(user.Id))
            .ToDictionaryAsync(user => user.Id, user => user.DisplayName, cancellationToken);

    public async Task<IReadOnlyList<UserReference>> ListAsync(Guid organizationId, CancellationToken cancellationToken) =>
        await db.Set<ApplicationUser>().AsNoTracking()
            .Where(user => user.OrganizationEntityId == organizationId)
            .OrderBy(user => user.DisplayName).ThenBy(user => user.Id)
            .Select(user => new UserReference(user.Id, user.DisplayName, user.Role.ToName()))
            .ToListAsync(cancellationToken);

    public Task<bool> IsHandlerAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken) =>
        db.Set<ApplicationUser>().AnyAsync(user => user.OrganizationEntityId == organizationId && user.Id == userId &&
            user.Role == UserRole.Handler, cancellationToken);

    public async Task<IReadOnlyList<Guid>> FindByNameAsync(Guid organizationId, string name, CancellationToken cancellationToken) =>
        await db.Set<ApplicationUser>().Where(user => user.OrganizationEntityId == organizationId &&
                user.Role == UserRole.Handler && user.DisplayName.ToUpper().Contains(name.ToUpper()))
            .Select(user => user.Id).ToListAsync(cancellationToken);

    private IQueryable<ApplicationUser> ActiveUsers(Guid organizationId) =>
        db.Set<ApplicationUser>().IgnoreQueryFilters().AsNoTracking()
            .Where(user => user.OrganizationEntityId == organizationId && !user.IsDeleted);
}
