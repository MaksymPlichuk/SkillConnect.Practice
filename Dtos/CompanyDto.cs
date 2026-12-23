using SkillConnect.Practice.Models;

namespace SkillConnect.Practice.Dtos
{
    public class CompanyDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public ICollection<ProjectDto> Projects { get; set; } = new List<ProjectDto>();
        public CompanyProfileDto? Profile { get; set; }
    }
}
