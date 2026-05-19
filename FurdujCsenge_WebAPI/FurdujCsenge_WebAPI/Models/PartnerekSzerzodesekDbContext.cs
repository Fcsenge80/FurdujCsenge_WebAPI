using Microsoft.EntityFrameworkCore;

namespace FurdujCsenge_WebAPI.Models
{
    public class PartnerekSzerzodesekDbContext : DbContext
    {
        public PartnerekSzerzodesekDbContext(DbContextOptions<PartnerekSzerzodesekDbContext> options) : base(options)
        {
        }

        public DbSet<Partner> Partnerek { get; set; } = null!;
        public DbSet<Szerzodes> Szerzodesek { get; set; } = null!;
    }
}
