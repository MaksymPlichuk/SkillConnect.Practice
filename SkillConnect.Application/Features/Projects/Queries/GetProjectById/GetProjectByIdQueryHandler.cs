using MediatR;
using SkillConnect.Practice.Dtos;
using SkillConnect.Practice.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Features.Projects.Queries.GetProjectById
{
    public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ProjectDto?>
    {
        private IProjectRepository _repository;
        public GetProjectByIdQueryHandler(IProjectRepository repository)
        {
            _repository = repository;
        }
        public Task<ProjectDto?> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
        {
            var p = _repository.Query().FirstOrDefault(x => x.Id == request.Id);
            if (p == null)
                return Task.FromResult<ProjectDto?>(null);

            var dto = new ProjectDto { Id = p.Id, Category = p.Category, Budget = p.Budget, Title = p.Title, Skills = p.Skills };
            return Task.FromResult<ProjectDto?>(dto);
        }
    }
}   
