using GymApi.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Database context for the GymApi application.
/// </summary>

namespace GymApi.Data
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students => Set<Student>();

        public DbSet<Trainer> Trainers => Set<Trainer>();
    }
}