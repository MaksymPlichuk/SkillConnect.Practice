namespace SkillConnect.Practice.Dtos
{
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Budget { get; set; }
        public List<string> Skills { get; set; } = [];
    }
}
