
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using SkillConnect.API.Middleware;
using SkillConnect.API.Services;
using SkillConnect.Application.Interfaces;
using SkillConnect.BLL;
using SkillConnect.DAL;
using SkillConnect.Infrastructure.Identity;
using SkillConnect.Infrastructure.Persistance;
using SkillConnect.Infrastructure.Persistance.Seeder;
using SkillConnect.Practice.Repositories;
using SkillConnect.Practice.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();




builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("DefaultConnection")!);
builder.Services.AddApplication();

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()?? throw new InvalidOperationException( "JWT configuration is missing.");

var keyBytes = Convert.FromBase64String(jwtOptions.Key);
if (keyBytes.Length < 32 ||
    string.IsNullOrWhiteSpace(jwtOptions.Issuer) ||
    string.IsNullOrWhiteSpace(jwtOptions.Audience) ||
    jwtOptions.AccessTokenMinutes <= 0 ||
    jwtOptions.RefreshTokenDays <= 0)
{
    throw new InvalidOperationException("Invalid JWT configuration.");
}

builder.Services.AddSingleton(jwtOptions);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtOptions.Issuer,

                ValidateAudience = true,
                ValidAudience = jwtOptions.Audience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

                ValidAlgorithms = new[]
                {
                    SecurityAlgorithms.HmacSha256
                },

                NameClaimType = "sub",
                RoleClaimType = "role",

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
});
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ICurrentUserService,CurrentUserService>();


builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>(); //middleware щоб при помилках не було 500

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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DataSeeder.SeedAsync(context);
}

app.Run();
