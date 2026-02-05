using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public OrganizationRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Organization>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.Organizations
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<Organization?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            return await _dbContext.Organizations
               .FirstOrDefaultAsync(o => o.Id == id, ct);
        }

        public async Task<List<Organization>> GetTreeAsync(string? searchTerm, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await _dbContext.Organizations.ToListAsync(ct);
            }

            var matchingPaths = await _dbContext.Organizations
                .Where(o => o.Name.Contains(searchTerm))
                .Select(o => o.Path)
                .ToListAsync(ct);

            // Selecting the elements and all their parent with StartsWith
            return await _dbContext.Organizations
                .Where(o => matchingPaths.Any(path => path.StartsWith(o.Path)))
                .ToListAsync(ct);
        }

        public async Task<List<Organization>> GetDescendantsAsync(string path)
        {
            return await _dbContext.Organizations
                .Where(o => o.Path.StartsWith(path) && o.Path != path)
                .ToListAsync();
        }

        public async Task AddAsync(Organization organization)
        { 
            await _dbContext.Organizations.AddAsync(organization);
        }
      
        public async Task<bool> HasChildrenAsync(Guid parentId)
        {
            return await _dbContext.Organizations.AnyAsync(o => o.ParentId == parentId);
        }

        public void Remove(Organization organization)
        {
            _dbContext.Organizations.Remove(organization);
        }
    }
}
