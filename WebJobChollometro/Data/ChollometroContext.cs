using Microsoft.EntityFrameworkCore;
using WebJobChollometro.Models;

namespace WebJobChollometro.Data
{
    public class ChollometroContext : DbContext
    {
        public ChollometroContext(DbContextOptions<ChollometroContext> opt) : base(opt)
        {

        }

        public DbSet<Chollo> Chollos { get; set; }
    }
}
