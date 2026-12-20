namespace SkillConnect.Practice.Dtos
{
    public class ProjectStatisticsDto
    {
        public int TotalCount { get; set; }
        public int ActiveCount { get; set; }
        public int InActiveCount { get; set; }
        public decimal AvgBudget { get; set; }
        public decimal MaxBudget { get; set; }
        public decimal MinBudget { get; set; }
        public decimal TotalBudget { get; set; }
        public List<CategoryStatisticsDto> Categories { get; set; } = [];
    }
}
