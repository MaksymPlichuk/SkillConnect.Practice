using MediatR;
using SkillConnect.Practice.Dtos;
using SkillConnect.Practice.Models;
using SkillConnect.Practice.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Features.Projects.Commands.CreateProjectWithMember
{
    public class CreateProjectWithMemberCommandHandler : IRequestHandler<CreateProjectWithMemberCommand, ProjectDto?>
    {
        private readonly IRepository<ProjectMember> _repository; //зновуж таки репозиторії тут як абстракція зайва можна буде замінити через IAppDbContext
        private readonly IRepository<Developer> _developerRepository;
        private readonly IProjectRepository _projectRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateProjectWithMemberCommandHandler(IRepository<ProjectMember> repository, IUnitOfWork unitOfWork, IProjectRepository projectRepository, IRepository<Developer> developerRepository)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _projectRepository = projectRepository;
            _developerRepository = developerRepository;
        }
        public async Task<ProjectDto?> Handle(CreateProjectWithMemberCommand request, CancellationToken cancellationToken)
        {
            var developer = await _developerRepository.GetByIdAsync(request.Dto.DeveloperId);
            if (developer == null) //додає вже існуюючого Dev до проекту
                return null;

            var projEntity = new Project(title: request.Dto.Project.Title,
                category: request.Dto.Project.Category,
                budget: request.Dto.Project.Budget,
                description: request.Dto.Project.Description,
                ownerName: request.Dto.Project.OwnerName,
                isActive: true,
                skills: request.Dto.Project.Skills
            );

            _projectRepository.Add(projEntity);

            var member = new ProjectMember
            {
                DeveloperId = request.Dto.DeveloperId,
                Role = request.Dto.Role,
                Project = projEntity
            };

            _repository.Add(member);

            await _unitOfWork.SaveChangesAsync();
            return new ProjectDto { Id = projEntity.Id, Title = projEntity.Title, Budget = projEntity.Budget, Category = projEntity.Category, Skills = projEntity.Skills.ToList() };
        }
    }
}
