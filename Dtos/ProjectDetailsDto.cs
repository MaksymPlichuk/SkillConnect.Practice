namespace SkillConnect.Practice.Dtos
{
    public class ProjectDetailsDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string CompanyWebSite { get; set; } = string.Empty;
        public List<ProjectMemberDto> Members { get; set; } = [];
    }
}
