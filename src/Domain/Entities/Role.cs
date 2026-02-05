namespace Domain.Entities
{
    public class Role
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public int Rank { get; private set; }

        private readonly HashSet<string> _permissions = new();
        public IReadOnlyCollection<string> Permissions => _permissions;

        private Role() { }

        public Role(Guid id, string name, int rank, IEnumerable<string> permissions)
        {
            if (string.IsNullOrWhiteSpace(name)) 
                throw new ArgumentException("Role name is required");

            Id = id;
            Name = name;
            Rank = rank;

            foreach (var permission in permissions)
            {
                _permissions.Add(permission);
            }
        }

        public void UpdateDetails(string name, int rank, List<string> permissions)
        {
            Name = name;
            Rank = rank;

            UpdatePermissions(permissions); 
        }
        
        public void UpdatePermissions(IEnumerable<string> newPermissions)
        {
            _permissions.Clear();

            foreach (var p in newPermissions) _permissions.Add(p);
        }
    }
}
