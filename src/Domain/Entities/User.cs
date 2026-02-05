namespace Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string FullName { get; private set; }
        public string Email { get; private set; }
        public bool IsDeleted { get; private set; }
        public Guid OrganizationId { get; private set; }
        public Organization Organization { get; private set; }

        private List<Guid> _roleIds = new();
        public IReadOnlyCollection<Guid> RoleIds => _roleIds.AsReadOnly();

        private User() { }

        public User(string fullName, string email, Guid organizationId, List<Guid> roleIds) 
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Name cannot be empty");

            if (!email.Contains("@"))
                throw new ArgumentException("Invalid email format");

            Id = Guid.NewGuid();
            FullName = fullName;
            Email = email.ToLowerInvariant();
            OrganizationId = organizationId;
            _roleIds = roleIds;
        }

        public void UpdateDetails(string name, string email)
        {
            FullName = name;
            Email = email.ToLowerInvariant();
        }

        public void Update(string fullName, string email, List<Guid> roleIds)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Name cannot be empty");
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("Invalid email format");

            FullName = fullName;
            Email = email.ToLowerInvariant();
            _roleIds = roleIds; 
        }

        public void Delete()
        {
            IsDeleted = true;
        }
        
        public void AssignRole(Role newRole, Role editorRole)
        {
            if (editorRole.Rank >= newRole.Rank)
            {
                throw new Exception("Ви не можете призначити роль вищу або рівну вашій.");
            }

            if (!_roleIds.Contains(newRole.Id))
            {
                _roleIds.Add(newRole.Id);
            }
        }
    }
}
