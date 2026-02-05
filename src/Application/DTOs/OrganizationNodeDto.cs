
namespace Application.DTOs
{
    public class OrganizationNodeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid? ParentId { get; set; }
        public string Path { get; set; } = string.Empty;
        public List<OrganizationNodeDto> Children { get; set; } = new();
    }
}
