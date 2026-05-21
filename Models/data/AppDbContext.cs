using Microsoft.EntityFrameworkCore;
using FilmArsiv.Models;

namespace FilmArsiv.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Film> Filmler { get; set; }
    }
}