namespace Application.DTOs
{
    public class UserDetailsDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public Guid OrganizationId { get; set; }
        public List<Guid> RoleIds { get; set; }
        public List<string> RoleNames { get; set; }
    }
}
