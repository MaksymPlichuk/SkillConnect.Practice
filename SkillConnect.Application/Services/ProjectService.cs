using SkillConnect.Application.Interfaces;
using SkillConnect.Practice.Dtos;
using SkillConnect.Practice.Models;
using SkillConnect.Practice.Repositories;

namespace SkillConnect.Practice.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProjectQueries _queries;
        public ProjectService(IProjectRepository repository, IUnitOfWork unitOfWork, IProjectQueries queries)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _queries = queries;
        }

        //public async Task<PagedResult<ProjectDto>> GetAllAsync(ProjectFilterDto filter)
        //{
        //    //Experiment 1
        //    //Console.WriteLine(dtos.ToQueryString());
        //    return await _queries.GetAllAsync(filter);
        //}

        public async Task<List<string>> GetAllSkillsAsync()
        {
            //Далі змінювати аналогічно виносити у Query або Repository
            return _repository.Query().SelectMany(x => x.Skills).Distinct().OrderBy(x=>x).ToList();
        }

        public async Task<ProjectStatisticsDto> GetStatisticsAsync()
        {
            return await _queries.GetStatisticsAsync();
        }

        //public async Task<ProjectDto?> GetByIdAsync(int id)
        //{
        //    var p = _repository.Query().FirstOrDefault(x=>x.Id==id);
        //    if (p==null)
        //        return null;
        //    return new ProjectDto { Id = p.Id, Category = p.Category, Budget = p.Budget, Title = p.Title, Skills = p.Skills };
        //}

        public async Task<ProjectDto> CreateAsync(CreateProjectDto dto)
        {
            Project entity = new Project ( title: dto.Title, category: dto.Category,
                budget: dto.Budget, description: dto.Description, ownerName: dto.OwnerName, skills: dto.Skills, isActive: true, createdAt: DateTime.UtcNow );

            _repository.Add(entity);
            await _unitOfWork.SaveChangesAsync();
            return new ProjectDto { Id=entity.Id, Category = entity.Category, Title = entity.Title, Skills = entity.Skills, Budget=entity.Budget};
        }

        //public async Task<bool> UpdateAsync(int id, UpdateProjectDto dto)
        //{
        //    var entity = await _repository.GetByIdAsync(id);
        //    if (entity == null) { return false; }

        //    entity.Title = dto.Title;
        //    entity.Category = dto.Category;
        //    entity.ChangeBudget(dto.Budget);
        //    entity.Description = dto.Description;
        //    entity.OwnerName = dto.OwnerName;
        //    entity.Skills = dto.Skills;

        //    return (await _unitOfWork.SaveChangesAsync() != 0);
        //}

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = _repository.Query().FirstOrDefault(x => x.Id == id);
            if (entity == null) { return false; }

            _repository.Remove(entity);
            return (await _unitOfWork.SaveChangesAsync() != 0);
        }

        //public async Task TestTracking(int id)
        //{
        //    var entity = await _context.Projects.FirstOrDefaultAsync(x => x.Id == id);
        //    if (entity == null)
        //        return;
        //    Console.WriteLine(_context.Entry(entity).State);
        //    entity.Budget = 1;
        //    _context.Entry(entity).DetectChanges();
        //    Console.WriteLine(_context.Entry(entity).State);
        //    await _context.SaveChangesAsync();
        //    Console.WriteLine(_context.Entry(entity).State);

        //    Console.WriteLine("WITH AS NOTRACKING");
        //    entity = await _context.Projects.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        //    Console.WriteLine(_context.Entry(entity).State);
        //    entity.Budget = 1;
        //    _context.Entry(entity).DetectChanges();
        //    Console.WriteLine(_context.Entry(entity).State);
        //    await _context.SaveChangesAsync();
        //    Console.WriteLine(_context.Entry(entity).State);
        //}

        //public async Task<List<ProjectDetailsDto>> GetProjectDetailsAsync(int id)
        //{

        //    return await _queries.GetProjectDetailsAsync(id);
        //}
    }
}
