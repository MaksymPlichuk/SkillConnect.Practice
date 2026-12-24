namespace SkillConnect.Practice.Models
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public ICollection<Project> Projects { get; set; } = new List<Project>();
        //У One to One має бути тільки 1 !!! FK        тому це лишнє public int ProfileId { get; set; }
        public CompanyProfile? Profile { get; set; }
    }
}
