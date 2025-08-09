using Microsoft.EntityFrameworkCore;
using MyFirstBlog.Helpers;
using MyFirstBlog.Services;

var MyAllowLocalhostOrigins = "_myAllowLocalhostOrigins";

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
var env = builder.Environment;


// Use InMemory DB in Development; Postgres (via OnConfiguring) otherwise
if (env.IsDevelopment())
{
    services.AddDbContext<DataContext>(opt =>
        opt.UseInMemoryDatabase("MyFirstBlogDev"));
}
else
{
    services.AddDbContext<DataContext>(); // falls back to Npgsql via DataContext.OnConfiguring
}

services.AddCors(policyBuilder =>
{
    policyBuilder.AddPolicy(MyAllowLocalhostOrigins, policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

services.AddControllers();
services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

if (env.IsDevelopment())
{
    services.AddSingleton<IPostService, InMemoryPostService>();
}
else
{
    services.AddScoped<IPostService, PostService>();
}
var app = builder.Build();

// ---- Pipeline ----

// ✅ Only run EF migrations in Production (avoid local Postgres errors)
if (env.IsProduction())
{
    var scope = app.Services.CreateScope();
    await DatabaseHelper.ManageMigrationsAsync(scope.ServiceProvider);
}


if (env.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors(MyAllowLocalhostOrigins);
}
else
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();

app.Run();

// 👇 makes WebApplicationFactory<Program> work if you add integration tests later
public partial class Program {}
