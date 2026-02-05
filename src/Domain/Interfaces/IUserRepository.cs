using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<List<User>> GetUsersWithRolesByPathAsync(string path, string? searchTerm, CancellationToken ct);
        Task<List<User>> GetUsersByPathAsync(string path, string? searchTerm, CancellationToken ct);
        Task<List<User>> GetUsersByOrganizationIdsAsync(List<Guid> organizationIds);
        Task<bool> IsEmailUniqueAsync(string email, CancellationToken ct);
        Task<bool> IsEmailAsync(string email, CancellationToken ct);
        Task AddAsync(User user, CancellationToken ct);
    }
}
