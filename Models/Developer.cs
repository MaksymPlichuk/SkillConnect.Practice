namespace SkillConnect.Practice.Models
{
    public class Developer
    {
        public int Id { get; set; }
        public string Fullname { get; set; } = string.Empty;
        public ICollection<ProjectMember> ProjectMembers { get; set; } = [];

    }
}
