namespace SkillConnect.Practice.Dtos
{
    public class CreateProjectWithMemberDto //для тесту UnitOfWork при запису 2 об'єктів
    {
        public CreateProjectDto Project { get; set; } = new();
        public int DeveloperId { get; set; }
        public string Role { get; set; } = "";
    }
}
