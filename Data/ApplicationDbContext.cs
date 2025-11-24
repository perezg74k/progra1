using IMCAppNet8.Models;
using Microsoft.EntityFrameworkCore;

namespace IMCAppNet8.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<HistorialIMC> Historiales { get; set; }
    }
}
