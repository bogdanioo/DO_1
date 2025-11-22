using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    
    private readonly string _connectionString = "server=MySQL-8.2;user=root;password=;database=my_api_db";

  

    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
       
        optionsBuilder.UseMySql(_connectionString, ServerVersion.AutoDetect(_connectionString));
    }
}