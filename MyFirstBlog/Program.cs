using MyFirstBlog.Helpers;
using MyFirstBlog.Services;

var  MyAllowLocalhostOrigins = "_myAllowLocalhostOrigins";

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
var env = builder.Environment;

// Add services to the container.

services.AddDbContext<DataContext>();

services.AddCors(policyBuilder => {
    policyBuilder.AddPolicy( MyAllowLocalhostOrigins,
        policy => {
            policy.WithOrigins("http://localhost:3000").AllowAnyHeader().AllowAnyMethod();
        });
});

services.AddControllers();
services.AddOpenApi();

services.AddScoped<IPostService, PostService>();

var app = builder.Build();

var scope = app.Services.CreateScope();
await DatabaseHelper.ManageMigrationsAsync(scope.ServiceProvider);

// Configure the HTTP request pipeline.
if (env.IsDevelopment())
{
    app.MapOpenApi();

    app.UseCors(MyAllowLocalhostOrigins);
}

if (env.IsProduction())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
