using MyFirstBlog.Helpers;
using MyFirstBlog.Services;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var env = builder.Environment;

// --------------------
// DB + Services
// --------------------
services.AddDbContext<DataContext>();
services.AddScoped<IPostService, PostService>();

// --------------------
// CORS (FIXED - SINGLE SOURCE OF TRUTH)
// --------------------
services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// --------------------
// Controllers + Swagger
// --------------------
services.AddControllers();
services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

var app = builder.Build();

// --------------------
// DB MIGRATION
// --------------------
using (var scope = app.Services.CreateScope())
{
    await DatabaseHelper.ManageMigrationsAsync(scope.ServiceProvider);
}

// --------------------
// PIPELINE ORDER (IMPORTANT)
// --------------------
if (env.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ⚠️ CORS MUST BE HERE (before auth/controllers)
app.UseCors("AllowFrontend");

if (env.IsProduction())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();