using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public UserRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct) {
            return await _dbContext.Users
              .FirstOrDefaultAsync(o => o.Id == id, ct);
        }

        public async Task<List<User>> GetUsersWithRolesByPathAsync(string path, string? searchTerm, CancellationToken ct)
        {
            var query = _dbContext.Users
                .Include(u => u.Organization)
                .Where(u => u.Organization.Path.StartsWith(path));

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.ToLower();
                query = query.Where(u => u.FullName.ToLower().Contains(search) || u.Email.ToLower().Contains(search));
            }

            return await query.ToListAsync(ct);
        }

        public async Task<List<User>> GetUsersByPathAsync(string path, string? searchTerm, CancellationToken ct)
        {
            var query = _dbContext.Users
                .Include(u => u.Organization)
                .AsQueryable();

            query = query.Where(u => u.Organization.Path.StartsWith(path));

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.ToLower();
                query = query.Where(u => u.FullName.ToLower().Contains(search) ||
                                     u.Email.ToLower().Contains(search));
            }

            return await query.ToListAsync(ct);
        }


        public async Task<List<User>> GetUsersByOrganizationIdsAsync(List<Guid> organizationIds)
        {
            return await _dbContext.Users
                .AsNoTracking()
                .Where(u => organizationIds.Contains(u.OrganizationId))
                .ToListAsync();
        }

        public async Task<bool> IsEmailUniqueAsync(string email, CancellationToken ct)
        {
            var normalizedEmail = email.ToLower();
            return !await _dbContext.Users
                .AnyAsync(u => u.Email == normalizedEmail, ct);
        }
        public async Task<bool> IsEmailAsync(string email, CancellationToken ct)
        {
            var normalizedEmail = email.ToLower();
            return await _dbContext.Users
                .AnyAsync(u => u.Email == normalizedEmail, ct);
        }

        public async Task AddAsync(User user, CancellationToken ct) {
            await _dbContext.Users.AddAsync(user, ct);
        }
    }
}
