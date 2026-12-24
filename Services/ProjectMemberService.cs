using Microsoft.EntityFrameworkCore;
using SkillConnect.Practice.Dtos;
using SkillConnect.Practice.Models;
using SkillConnect.Practice.Repositories;

namespace SkillConnect.Practice.Services
{
    public class ProjectMemberService : IProjectMemberService
    {
        private readonly IRepository<ProjectMember> _repository;
        private readonly IRepository<Developer> _developerRepository;
        private readonly IProjectRepository _projectRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProjectMemberService(IRepository<ProjectMember> repository, IUnitOfWork unitOfWork, IProjectRepository projectRepository, IRepository<Developer> developerRepository)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _projectRepository = projectRepository;
            _developerRepository = developerRepository;
        }

        public async Task<bool> AddMemberAsync(int projectId, int developerId, string role)
        {
            if (!await _projectRepository.ExistsAsync(projectId))
                return false;

            var member = await _repository.GetByIdAsync(projectId, developerId);
            if (member != null)
                return false;


            _repository.Add(new ProjectMember { Role = role, DeveloperId=developerId, ProjectId=projectId});

            await _unitOfWork.SaveChangesAsync();
            return true;
        }
        public async Task<bool> RemoveMemberAsync(int projectId, int developerId)
        {
            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null)
                return false;

            var member = project.Members.FirstOrDefault(x => x.DeveloperId == developerId);
            if (member==null)
                return false;

            _repository.Remove(member);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<ProjectDto?> CreateProjectWithMemberAsync(CreateProjectWithMemberDto dto)
        {
            if (!await _developerRepository.Query().AnyAsync(x => x.Id == dto.DeveloperId)) //додає вже існуюючого Dev до проекту
                return null;

            var projEntity = new Project { Budget = dto.Project.Budget, Description = dto.Project.Description, Category = dto.Project.Category, OwnerName = dto.Project.OwnerName, Skills = dto.Project.Skills, CreatedAt = DateTime.UtcNow, IsActive = true, Title=dto.Project.Title };
            _projectRepository.Add(projEntity);

            var dev = new ProjectMember { DeveloperId = dto.DeveloperId, Role = dto.Role, Project = projEntity };
            _repository.Add(dev);

            await _unitOfWork.SaveChangesAsync();
            return new ProjectDto { Id=projEntity.Id,    Title = projEntity.Title, Budget = projEntity.Budget, Category = projEntity.Category, Skills = projEntity.Skills };
            
        }

    }
}
