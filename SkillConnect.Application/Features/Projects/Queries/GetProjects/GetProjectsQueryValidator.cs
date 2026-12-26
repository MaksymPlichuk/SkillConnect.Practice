using FluentValidation;
using SkillConnect.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Features.Projects.Queries.GetProjects
{
    public class GetProjectsQueryValidator : AbstractValidator<GetProjectsQuery>
    {
        public GetProjectsQueryValidator()
        {
            RuleFor(x => x.Filter).NotNull().SetValidator(new ProjectFilterValidator());
        }
    }
}
