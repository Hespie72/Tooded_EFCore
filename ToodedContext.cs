using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore
{

    public class ToodedContext : DbContext
    {
        public DbSet<Toode> Toodetabel { get; set; }
        public DbSet<Kategooria> Kategooriatabel { get; set; }
        public DbSet<Kasutaja> Kasutajad { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured)
                return;
            optionsBuilder.UseSqlServer(
               @"Server=(localdb)\MSSQLLocalDB;Database=ToodeAB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Kategooria>().ToTable("Kategooriatabel");
            modelBuilder.Entity<Toode>().ToTable("Toodetabel");
            modelBuilder.Entity<Kasutaja>().HasIndex(k => k.Email).IsUnique();
            modelBuilder.Entity<Kategooria>().HasData(
                new Kategooria
                {
                    Id = 1,
                    Kategooria_nimetus = "Joogid",
                    Kirjeldus = "Joogid"
                },
                new Kategooria
                {
                    Id = 2,
                    Kategooria_nimetus = "Pagaritooted",
                    Kirjeldus = "Pagaritooted"
                },
                new Kategooria
                {
                    Id = 3,
                    Kategooria_nimetus = "Piimatooted",
                    Kirjeldus = "Piimatooted"
                });
        }
        public ToodedContext()
        {
        }

        public ToodedContext(DbContextOptions<ToodedContext> options)
            : base(options)
        {
        }

    }

}
