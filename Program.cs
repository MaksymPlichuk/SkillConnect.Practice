using Microsoft.EntityFrameworkCore;
using SkillConnect.Practice.Data;
using SkillConnect.Practice.Repositories;
using SkillConnect.Practice.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IOperationService, OperationService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IProjectMemberService, ProjectMemberService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


var numbers = new List<int> { 1, 2, 3 };
var query = numbers.Where(x => x > 1);  //запит ще не виконався тому при додаванні діє Where
var materialized = query.ToList();  //все вже витягнуто і є окремою колекцією, оновлення numbers не впливає

numbers.Add(4);

Console.WriteLine(string.Join(", ", query));
Console.WriteLine(string.Join(", ", materialized));

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DataSeeder.SeedAsync(context);
}

app.Run();
