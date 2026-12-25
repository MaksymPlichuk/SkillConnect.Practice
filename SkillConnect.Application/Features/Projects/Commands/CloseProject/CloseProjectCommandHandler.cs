using MediatR;
using SkillConnect.Practice.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Features.Projects.Commands.CloseProject
{
    public class CloseProjectCommandHandler : IRequestHandler<CloseProjectCommand, bool>
    {
        private readonly IProjectRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        public CloseProjectCommandHandler(IProjectRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> Handle(CloseProjectCommand request, CancellationToken cancellationToken)
        {
            var project = await _repository.GetByIdAsync(request.Id);
            if (project == null)
                return false;

            project.Close();
            return await _unitOfWork.SaveChangesAsync() != 0;
        }
    }
}
