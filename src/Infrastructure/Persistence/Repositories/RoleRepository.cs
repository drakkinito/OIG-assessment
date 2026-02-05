using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public RoleRepository(ApplicationDbContext dbContext) {
            _dbContext = dbContext;
        }

        public async Task<List<Role>> GetRolesByPathsAsync(List<string> paths, CancellationToken ct)
        {
            return await _dbContext.Roles
                .ToListAsync(ct);
        }
        public async Task<Role?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            return await _dbContext.Roles.FirstOrDefaultAsync(r => r.Id == id, ct);
        }
        public async Task<List<Role>> GetManyByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct)
        {
            if (ids == null || !ids.Any())
                return new List<Role>();

            return await _dbContext.Roles
                .Where(role => ids.Contains(role.Id))
                .ToListAsync(ct);
        }

        public async Task<int> GetRankByRoleIdsAsync(IEnumerable<Guid> ids, CancellationToken ct)
        {
            var roles = await GetManyByIdsAsync(ids, ct);
            return roles.Min(r => r.Rank);
        }

        public async Task<List<Role>> GetUserRoleByRankAsync(int rank, CancellationToken ct)
        {
            return await _dbContext.Roles
               .Where(r => r.Rank >= rank)
               .ToListAsync(ct);
        }

        public async Task<Dictionary<Guid, string>> GetRoleNamesLookupAsync(List<Guid> roleIds, CancellationToken ct)
        {
            return await _dbContext.Roles
                .Where(r => roleIds.Contains(r.Id))
                .ToDictionaryAsync(r => r.Id, r => r.Name, ct);
        }
    }
}
