using Microsoft.EntityFrameworkCore;
using MvcNetCoreChollometro.Models;

namespace MvcNetCoreChollometro.Data
{
    public class ChollometroContext : DbContext
    {
        public ChollometroContext(DbContextOptions<ChollometroContext> opt) : base(opt)
        {

        }

        public DbSet<Chollo> Chollos { get; set; }
    }
}
