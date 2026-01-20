using Microsoft.EntityFrameworkCore;
using oop_mvc_inmemory_a_20260120.Models;

namespace oop_mvc_inmemory_a_20260120.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();
}

