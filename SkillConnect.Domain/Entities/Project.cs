namespace SkillConnect.Practice.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
        public string OwnerName { get; set; } = "";
        public decimal Budget { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; set; }
        public List<string> Skills { get; set; } = [];

        public int? CompanyId { get; set; }
        public Company? Company { get; set; }
        public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();

        //Для повного перетворення на Rich Model треба додати конструктор + зробити set private
        public Project() { }

        public Project(string title,
            string category,
            decimal budget,
            string description,
            string ownerName,
            bool isActive = true,
            IEnumerable<string>? skills = null,
            Company? company = null,
            DateTime? createdAt = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.", nameof(title));

            if (string.IsNullOrWhiteSpace(ownerName))
                throw new ArgumentException("Owner name cannot be empty.", nameof(ownerName));

            if (budget < 0)
                throw new ArgumentException("Budget cannot be negative.", nameof(budget));

            Title = title;
            Description = description ?? string.Empty;
            Category = category ?? string.Empty;
            OwnerName = ownerName;
            IsActive = isActive;
            Budget = budget;
            CreatedAt = createdAt ?? DateTime.UtcNow;
            Skills = skills?.ToList() ?? [];
            Company = company;
        }
        public void ChangeBudget(decimal budget)
        {
            if (!IsActive)
                throw new InvalidOperationException("Cannot change budget of a closed project.");

            if (budget < 0)
                throw new ArgumentException("Budget cannot be negative.", nameof(budget));

            Budget = budget;
        }
        public void Close()
        {
            if (!IsActive)
                return;

            IsActive = false;
        }

    }
}
