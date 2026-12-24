using Microsoft.EntityFrameworkCore;
using SkillConnect.Practice.Data;
using SkillConnect.Practice.Dtos;
using SkillConnect.Practice.Models;
using SkillConnect.Practice.Repositories;

namespace SkillConnect.Practice.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        public ProjectService(IProjectRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<ProjectDto>> GetAllAsync(ProjectFilterDto filter)
        {
            IQueryable<Project> query = _repository.Query();

            if (!string.IsNullOrEmpty(filter.Search))
            {
                query = query.Where(x =>EF.Functions.ILike(x.Title, $"%{filter.Search}%"));
            }
            if (!string.IsNullOrEmpty(filter.Category))
            {
                query = query.Where(x => x.Category.ToLower().Contains(filter.Category.ToLower()));
            }
            if (!string.IsNullOrEmpty(filter.Skill))
            {
                query = query.Where(x => x.Skills.Any(s=>s.ToLower().Contains(filter.Skill.ToLower())));
            }

            if (filter.MinBudget!=null)
            {
                query = query.Where(x => x.Budget >= filter.MinBudget);
            }
            if (filter.MaxBudget!=null)
            {
                query = query.Where(x => x.Budget <= filter.MaxBudget);
            }
            if (filter.isActive.HasValue)
            {
                query = query.Where(x => x.IsActive == filter.isActive);
            }

            if (string.Equals(filter.SortBy, "id", StringComparison.OrdinalIgnoreCase))
            {
                query = filter.Descending ? query.OrderByDescending(x => x.Id) : query.OrderBy(x => x.Id);
            }
            if (string.Equals(filter.SortBy, "budget", StringComparison.OrdinalIgnoreCase))
            {
                query = filter.Descending ? query.OrderByDescending(x => x.Budget) : query.OrderBy(x => x.Budget);
            }
            if (string.Equals(filter.SortBy, "title", StringComparison.OrdinalIgnoreCase))
            {
                query = filter.Descending ? query.OrderByDescending(x => x.Title) : query.OrderBy(x => x.Title);
            }
            if (string.Equals(filter.SortBy, "createdAt", StringComparison.OrdinalIgnoreCase))
            {
                query = filter.Descending ? query.OrderByDescending(x => x.CreatedAt) : query.OrderBy(x => x.CreatedAt);
            }

            int total = await query.CountAsync();
            int totalPages = (int)Math.Ceiling((double)total / filter.PageSize);

            var PaginatedProjects = query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize);

            var dtos = PaginatedProjects.Select(x => new ProjectDto
            {
                Id = x.Id,
                Title = x.Title,
                Category = x.Category,
                Budget = x.Budget,
                Skills = x.Skills,
            });

            //Experiment 1
            Console.WriteLine(dtos.ToQueryString());
            return new PagedResult<ProjectDto> { Items = await dtos.ToListAsync(), Page=filter.Page, PageSize=filter.PageSize, TotalCount = total, TotalPages=totalPages};
        }

        public async Task<List<string>> GetAllSkillsAsync()
        {
            return await _repository.Query().SelectMany(x => x.Skills).Distinct().OrderBy(x=>x).ToListAsync();
        }

        public async Task<ProjectStatisticsDto> GetStatisticsAsync()
        {
            int total = await _repository.Query().CountAsync();
            int active = await _repository.Query().CountAsync(x => x.IsActive == true);
            if (!await _repository.Query().AnyAsync())
            {
                return new ProjectStatisticsDto
                {
                    TotalCount = 0,
                    ActiveCount = 0,
                    InActiveCount = 0,
                    AvgBudget = 0,
                    MaxBudget = 0,
                    MinBudget = 0,
                    TotalBudget = 0,
                    Categories = { }
                };
            }

            return new ProjectStatisticsDto
            {
                TotalCount = total,
                ActiveCount = active,
                InActiveCount = total - active,
                AvgBudget = await _repository.Query().SumAsync(x => x.Budget) / await _repository.Query().CountAsync(),
                MaxBudget = await _repository.Query().MaxAsync(x => x.Budget),
                MinBudget = await _repository.Query().MinAsync(x => x.Budget),
                TotalBudget = await _repository.Query().SumAsync(x=>x.Budget),
                Categories = await _repository.Query().GroupBy(x=>x.Category).Select(g=>new CategoryStatisticsDto { Category=g.Key, Count = g.Count(), AverageBudget= g.Average(p=>p.Budget) }).ToListAsync(),
            };
        }

        public async Task<ProjectDto?> GetByIdAsync(int id)
        {
            var p = await _repository.Query().FirstOrDefaultAsync(x=>x.Id==id);
            if (p==null)
                return null;
            return new ProjectDto { Id = p.Id, Category = p.Category, Budget = p.Budget, Title = p.Title, Skills = p.Skills };
        }

        public async Task<ProjectDto> CreateAsync(CreateProjectDto dto)
        {
            Project entity = new Project { Title = dto.Title, Category = dto.Category,
                Budget = dto.Budget, Description = dto.Description, OwnerName = dto.OwnerName, Skills = dto.Skills, IsActive=true, CreatedAt = DateTime.UtcNow };

            _repository.Add(entity);
            await _unitOfWork.SaveChangesAsync();
            return new ProjectDto { Id=entity.Id, Category = entity.Category, Title = entity.Title, Skills = entity.Skills, Budget=entity.Budget};
        }

        public async Task<bool> UpdateAsync(int id, UpdateProjectDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) { return false; }

            entity.Title = dto.Title;
            entity.Category = dto.Category;
            entity.Budget = dto.Budget;
            entity.Description = dto.Description;
            entity.OwnerName = dto.OwnerName;
            entity.Skills = dto.Skills;

            return (await _unitOfWork.SaveChangesAsync() != 0);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _repository.Query().FirstOrDefaultAsync(x => x.Id == id);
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

        public async Task<List<ProjectDetailsDto>> GetProjectDetailsAsync(int id)
        {

            var members = _repository.Query().Where(x => x.Id == id).SelectMany(x => x.Members);

            var details = _repository.Query().Where(x => x.Id == id).Select(x => new ProjectDetailsDto
            {
                Id = x.Id,
                Title = x.Title,
                CompanyName = x.Company != null ? x.Company.Name : "",
                CompanyWebSite = x.Company != null ? (x.Company.Profile != null ? x.Company.Profile.Website : "") : "",
                Members = members.Select(m => new ProjectMemberDto 
                { 
                    FullName = m.DeveloperProject != null ? m.DeveloperProject.Fullname : "",
                    DeveloperId = m.DeveloperId, 
                    Role = m.Role 
                }).ToList()
            });
            return await details.ToListAsync();
        }
    }
}
