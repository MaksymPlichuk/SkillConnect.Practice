using MediatR;
using SkillConnect.Practice.Repositories;

namespace SkillConnect.Application.Features.Projects.Commands.UpdateProject
{
    public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand, bool>
    {
        private readonly IProjectRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        public UpdateProjectCommandHandler(IProjectRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);
            if (entity == null) { return false; }

            entity.Title = request.Dto.Title;
            entity.Category = request.Dto.Category;
            entity.ChangeBudget(request.Dto.Budget);
            entity.Description = request.Dto.Description;
            entity.OwnerName = request.Dto.OwnerName;
            entity.Skills = request.Dto.Skills;

            return (await _unitOfWork.SaveChangesAsync() != 0);
        }
    }
}
