namespace SkillConnect.Practice.Dtos
{
    public class ProjectFilterDto
    {
        public string? Search { get; set; }
        public string? Category { get; set; }
        public string? Skill { get; set; }
        public decimal? MinBudget { get; set; }
        public decimal? MaxBudget { get; set; }
        public bool? isActive { get; set; }

        public string SortBy { get; set; } = "id";
        public bool Descending { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 5;
    }
}
