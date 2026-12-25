using MediatR;
using SkillConnect.Practice.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Features.Projects.Queries.GetProjectDetails
{
    public record class GetProjectDetailsQuery(int Id) : IRequest<List<ProjectDetailsDto>>
    {
    }
}
