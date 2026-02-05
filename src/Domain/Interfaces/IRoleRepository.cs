using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IRoleRepository
    {
        Task<List<Role>> GetRolesByPathsAsync(List<string> paths, CancellationToken ct);
        Task<Role?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<List<Role>> GetManyByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct);
        Task<int> GetRankByRoleIdsAsync(IEnumerable<Guid> ids, CancellationToken ct);
        Task<List<Role>> GetUserRoleByRankAsync(int rank, CancellationToken ct);
        Task<Dictionary<Guid, string>> GetRoleNamesLookupAsync(List<Guid> roleIds, CancellationToken ct);
    }
}
