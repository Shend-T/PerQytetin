using Microsoft.EntityFrameworkCore;

namespace PerQytetin.Api.Data.Shared;

// Nuk po e qes si DTO file per momentin
public record UserWithRoles(ApplicationUser User, IReadOnlyList<string> Roles);

public class UserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(IReadOnlyList<UserWithRoles> Items, int TotalCount)> GetPageAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Users.AsNoTracking().OrderBy(u => u.Id);

        var totalCount = await query.CountAsync(cancellationToken);
        var users = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (await AttachRolesAsync(users, cancellationToken), totalCount);
    }

    public async Task<UserWithRoles?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        return user is null ? null : (await AttachRolesAsync([user], cancellationToken))[0];
    }

    public async Task<UserWithRoles?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToUpperInvariant();

        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken);

        return user is null ? null : (await AttachRolesAsync([user], cancellationToken))[0];
    }

    private async Task<IReadOnlyList<UserWithRoles>> AttachRolesAsync(
        List<ApplicationUser> users,
        CancellationToken cancellationToken)
    {
        var userIds = users.Select(u => u.Id).ToList();

        var userRoles = await (
            from ur in _db.UserRoles
            join r in _db.Roles on ur.RoleId equals r.Id
            where userIds.Contains(ur.UserId)
            select new { ur.UserId, RoleName = r.Name }
        ).ToListAsync(cancellationToken);

        var rolesByUser = userRoles.ToLookup(x => x.UserId, x => x.RoleName ?? string.Empty);

        return users
            .Select(u => new UserWithRoles(u, rolesByUser[u.Id].ToList()))
            .ToList();
    }
}