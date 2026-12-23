namespace SkillConnect.Practice.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
        public string OwnerName { get; set; } = "";
        public decimal Budget { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<string> Skills { get; set; } = [];

        public int? CompanyId { get; set; }
        public Company? Company { get; set; }
        public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();
    }
}
