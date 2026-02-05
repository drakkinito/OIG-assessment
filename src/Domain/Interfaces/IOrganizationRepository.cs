using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IOrganizationRepository
    {
        Task<List<Organization>> GetAllAsync(CancellationToken ct);
        Task<Organization?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<List<Organization>> GetTreeAsync(string? searchTerm, CancellationToken ct);
        Task AddAsync(Organization organization);
        Task<List<Organization>> GetDescendantsAsync(string path);
        Task<bool> HasChildrenAsync(Guid parentId);
        void Remove(Organization organization);
    }
}
