namespace Domain.Entities
{
    public class Organization : Entity
    {
        public string Name { get; private set; }
        public string Path { get; private set; }
        public Guid? ParentId { get; private set; }

        private Organization() { }

        public Organization(string name, Organization? parent = null) : base(Guid.NewGuid())
        {
            Name = name;
            ParentId = parent?.Id;
            
            Path = parent == null ? $"{Id}/" : $"{parent.Path}{Id}/";
        }

        public void UpdateName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName)) 
                throw new ArgumentException("Name is required");

            Name = newName;
        }

        public void UpdateParent(Guid? newParentId, string newParentPath)
        {
            if (newParentId == Id)
                throw new ArgumentException("Organization cannot be its own parent.");

            ParentId = newParentId;

            string updatedPath = string.IsNullOrEmpty(newParentPath)
                ? $"{Id}/"
                : $"{newParentPath}{Id}/";

            Path = updatedPath;
        }

        public void UpdatePathFromNewParent(string oldParentPath, string newParentPath)
        {
            // Change path "Root/OldParent/Child/" to "Root/NewParent/Child/"
            if (!string.IsNullOrEmpty(Path) && Path.StartsWith(oldParentPath))
            {
                Path = Path.Replace(oldParentPath, newParentPath);
            }
        }
    }
}
