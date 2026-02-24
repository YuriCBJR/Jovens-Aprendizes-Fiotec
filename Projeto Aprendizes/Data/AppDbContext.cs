using Microsoft.EntityFrameworkCore;
using Projeto_Aprendizes.Models;

namespace Projeto_Aprendizes.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<JovensAprendizes> JovensAprendizes { get; set; }
       public DbSet<Efetivados> Efetivados { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Fiotec.db");
        }

    }
}
