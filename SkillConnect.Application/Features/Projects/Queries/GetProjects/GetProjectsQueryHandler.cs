using MediatR;
using SkillConnect.Application.Interfaces;
using SkillConnect.Practice.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Features.Projects.Queries.GetProjects
{
    public class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery,PagedResult<ProjectDto>>
    {
        private readonly IProjectQueries _queries;
        public GetProjectsQueryHandler(IProjectQueries queries)
        {
            _queries = queries;
        }

        public async Task<PagedResult<ProjectDto>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
        {
            return await _queries.GetAllAsync(request.Filter);
        }
    }
}
