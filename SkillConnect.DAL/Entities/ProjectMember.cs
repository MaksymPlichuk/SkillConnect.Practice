namespace SkillConnect.Practice.Models
{
    public class ProjectMember
    {
        public int Id { get; set; }
        public string Role { get; set; } = string.Empty;

        public int ProjectId { get; set; }
        public Project? Project { get; set; }
        public int DeveloperId { get; set; }
        public Developer? DeveloperProject { get; set; }
    }
}
