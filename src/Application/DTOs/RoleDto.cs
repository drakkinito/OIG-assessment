namespace Application.DTOs
{
    public class RoleDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Rank { get; set; }

        public List<string> Permissions { get; set; } = new();

    }
}
