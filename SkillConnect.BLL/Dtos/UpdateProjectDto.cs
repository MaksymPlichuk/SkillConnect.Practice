namespace SkillConnect.Practice.Dtos
{
    public class UpdateProjectDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
        public string OwnerName { get; set; } = "";
        public decimal Budget { get; set; }
        public List<string> Skills { get; set; } = [];
    }
}
