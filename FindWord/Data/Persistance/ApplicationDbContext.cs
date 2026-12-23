using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Persistance
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }


        public DbSet<PalabraEntity> Palabra { get; set; }

        public DbSet<UsuarioEntity> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<PalabraEntity>(
                entity =>
                {
                    entity.ToTable("Palabras");
                    entity.HasKey(e => e.Id);
                    entity.Property(e => e.Id)
                    .IsRequired()
                    .ValueGeneratedOnAdd();

                    entity.Property(e => e.Valor)
                        .IsRequired()
                        .HasMaxLength(100) 
                        .IsUnicode(true);

                    entity.HasIndex(e => e.Valor)
                        .IsUnique();

                    entity.HasOne(p => p.ClaimedByUser)
                    .WithMany(u => u.PalabrasReclamadas)
                    .HasForeignKey(e => e.EncontradaPor)
                    .OnDelete(DeleteBehavior.SetNull);
                });
{
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<UsuarioEntity>(
                entity =>
                {
                    entity.ToTable("Usuarios");
                    entity.HasKey(e => e.Id);
                    entity.Property(e => e.Id)
                    .IsRequired()
                    .ValueGeneratedOnAdd();

                    entity.Property(e => e.AccessCode)
                        .IsRequired()
                        .HasMaxLength(10)
                        .IsUnicode(true);

                    entity.HasIndex(e => e.AccessCode)
                        .IsUnique();
                });
        }
    }

    }
}
