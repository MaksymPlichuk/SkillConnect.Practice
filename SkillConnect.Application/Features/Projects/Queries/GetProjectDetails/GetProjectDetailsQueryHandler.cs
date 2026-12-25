using MediatR;
using SkillConnect.Application.Interfaces;
using SkillConnect.Practice.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Features.Projects.Queries.GetProjectDetails
{
    public class GetProjectDetailsQueryHandler : IRequestHandler<GetProjectDetailsQuery, List<ProjectDetailsDto>>
    {
        private readonly IProjectQueries _queries;
        public GetProjectDetailsQueryHandler(IProjectQueries queries)
        {
            _queries = queries;
        }
        public async Task<List<ProjectDetailsDto>> Handle(GetProjectDetailsQuery request, CancellationToken cancellationToken)
        {
            return await _queries.GetProjectDetailsAsync(request.Id); //Зайва абстракція Infrastructure Queries
        }
    }
}
