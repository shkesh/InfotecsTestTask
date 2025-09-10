using Microsoft.EntityFrameworkCore;
using InfotecsTestTask.Models;

namespace InfotecsTestTask.Database;

public class DatabaseContext : DbContext
{
    private readonly string? _connectionString;
    
    public DatabaseContext()
    {
        _connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING");
    }
    
    public DbSet<Value> Values { get; set; }
    public DbSet<Result> Results { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(_connectionString);
    }
}