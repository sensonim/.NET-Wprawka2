using Microsoft.EntityFrameworkCore;
using Wprawka1.Models;

namespace Wprawka1.Data
{
    public class KontekstBazy : DbContext
    {
        public KontekstBazy(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Pracownik> Pracownik { get; set; }

        public DbSet<Departament> Departament { get; set; }

        public DbSet<Projekt> Projekt { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pracownik>()
                .HasMany(p => p.Projekty)
                .WithMany(p => p.Pracownicy);

        }
    }
}
