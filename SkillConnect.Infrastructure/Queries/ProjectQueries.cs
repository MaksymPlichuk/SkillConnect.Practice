using Microsoft.EntityFrameworkCore;
using SkillConnect.Application.Interfaces;
using SkillConnect.Infrastructure.Persistance;
using SkillConnect.Practice.Dtos;
using SkillConnect.Practice.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Infrastructure.Queries
{
    public class ProjectQueries : IProjectQueries
    {
        private readonly AppDbContext _context;

        public ProjectQueries(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<ProjectDto>> GetAllAsync(ProjectFilterDto filter)
        {
            IQueryable<Project> query = _context.Projects.AsNoTracking();

            if (!string.IsNullOrEmpty(filter.Search))
            {
                query = query.Where(x => EF.Functions.ILike(x.Title, $"%{filter.Search}%"));
            }
            if (!string.IsNullOrEmpty(filter.Category))
            {
                query = query.Where(x => x.Category.ToLower().Contains(filter.Category.ToLower()));
            }
            if (!string.IsNullOrEmpty(filter.Skill))
            {
                query = query.Where(x => x.Skills.Any(s => s.ToLower().Contains(filter.Skill.ToLower())));
            }

            if (filter.MinBudget != null)
            {
                query = query.Where(x => x.Budget >= filter.MinBudget);
            }
            if (filter.MaxBudget != null)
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
            return new PagedResult<ProjectDto> { Items = await dtos.ToListAsync(), Page = filter.Page, PageSize = filter.PageSize, TotalCount = total, TotalPages = totalPages };
        }

        public Task<List<string>> GetAllSkillsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<ProjectDto?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<ProjectDetailsDto>> GetProjectDetailsAsync(int id)
        {
            var query = _context.Projects.AsNoTracking();
            var members = query.Where(x => x.Id == id).SelectMany(x => x.Members);

            var details = query.Where(x => x.Id == id).Select(x => new ProjectDetailsDto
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

        public async Task<ProjectStatisticsDto> GetStatisticsAsync()
        {
            var query = _context.Projects.AsNoTracking();
            int total = await query.CountAsync();
            int active = await query.CountAsync(x => x.IsActive == true);
            if (!await query.AnyAsync())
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
                AvgBudget = await query.SumAsync(x => x.Budget) / await query.CountAsync(),
                MaxBudget = await query.MaxAsync(x => x.Budget),
                MinBudget = await query.MinAsync(x => x.Budget),
                TotalBudget = await query.SumAsync(x => x.Budget),
                Categories = await query.GroupBy(x => x.Category).Select(g => new CategoryStatisticsDto { Category = g.Key, Count = g.Count(), AverageBudget = g.Average(p => p.Budget) }).ToListAsync(),
            };
        }
    }
}
