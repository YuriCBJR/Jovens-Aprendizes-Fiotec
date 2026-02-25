using Microsoft.EntityFrameworkCore;
using Projeto_Aprendizes.Models;
using System.Reflection.Emit;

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
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<JovensAprendizes>().HasData(
                new JovensAprendizes
                {
                    Id = 1,
                    Nome = "Yuri",
                    Setor = "TI",
                    Disponibilidade = true,
                });

            modelBuilder.Entity<Efetivados>().HasData(
                new JovensAprendizes
                {
                    Id = 1,
                    Nome = "Davi",
                    Setor = "TI"
                });
        }

    }
}
