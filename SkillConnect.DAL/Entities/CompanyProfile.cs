namespace SkillConnect.Practice.Models
{
    public class CompanyProfile
    {
        public int Id { get; set; }
        public string Description { get; set; } = "";
        public string Website { get; set; } = "";

        public int CompanyId { get; set; }
        public Company? Company { get; set; }
    }
}
