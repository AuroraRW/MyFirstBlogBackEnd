namespace MyFirstBlog.Helpers;

using Microsoft.EntityFrameworkCore;
using MyFirstBlog.Entities;


public class DataContext : DbContext
{
    protected readonly IConfiguration Configuration;

    public DataContext(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
// Only configure Npgsql if options were not configured by DI
        if (!options.IsConfigured)
        {
            options.UseNpgsql(ConnectionHelper.GetConnectionString(Configuration));
        }    
    }

    public DbSet<Post> Posts { get; set; }
}