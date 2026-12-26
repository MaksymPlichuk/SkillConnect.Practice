
using FluentValidation;
using SkillConnect.Practice.Dtos;

namespace SkillConnect.Application.Dtos
{
    public class ProjectFilterValidator : AbstractValidator<ProjectFilterDto>
    {
        public ProjectFilterValidator()
        {
            RuleFor(x => x.Page).GreaterThan(0);
            RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

            RuleFor(x => x.MinBudget)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinBudget.HasValue);

            RuleFor(x => x.MaxBudget)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MaxBudget.HasValue);

            RuleFor(x => x.MaxBudget)
                .GreaterThanOrEqualTo(x => x.MinBudget)
                .When(x => x.MinBudget.HasValue &&
                           x.MaxBudget.HasValue);

            RuleFor(x => x.SortBy)
                .NotEmpty()
                .Must(value => new[]
                {
                "id", "budget", "title", "createdAt"
                }.Contains(value, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Invalid sorting field.");
        }
    }
}
