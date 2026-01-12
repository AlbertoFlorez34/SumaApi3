using Microsoft.EntityFrameworkCore;
using SumaApi3.Models;

namespace SumaApi3.Data
{
    public class SumaDbContext : DbContext
    {
        public SumaDbContext(DbContextOptions<SumaDbContext> options) : base(options) { }

        public DbSet<Suma> Sumas { get; set; }
    }
}
