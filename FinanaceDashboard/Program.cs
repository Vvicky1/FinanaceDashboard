using FinanaceDashboard.Data;
using FinanaceDashboard.Middleware;
using FinanaceDashboard.Data;
using FinanaceDashboard.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => {
c.SwaggerDoc("v1", new() { Title = "Finance Dashboard API", Version = "v1" });
c.AddSecurityDefinition("UserId", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
{
    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
    Name = "X-User-Id",
    Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
    Description = "Enter User ID: 1=Admin, 2=Analyst, 3=Viewer"
});
c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement {{
        new Microsoft.OpenApi.Models.OpenApiSecurityScheme {
            Reference = new Microsoft.OpenApi.Models.OpenApiReference {
                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                Id = "UserId"
            }
        }, Array.Empty<string>()
    }});
});

// SQL Server connection (must be BEFORE builder.Build())
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<RoleMiddleware>();
app.MapControllers();
app.Run();