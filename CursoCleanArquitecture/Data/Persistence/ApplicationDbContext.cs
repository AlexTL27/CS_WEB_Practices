using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Data.Persistence
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
        {    
        }


        public DbSet<PersonEntity> Persons { get; set; }
        public DbSet<VisitEntity> Visits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PersonEntity>(entity =>
            {
                entity.ToTable("Persons");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .IsRequired()   
                    .ValueGeneratedOnAdd();


                entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(20);

                entity.HasIndex(e => e.Code)
                    .IsUnique();


                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.LastName)
                   .IsRequired()
                   .HasMaxLength(50);

                entity.Property(e => e.Email)
                  .IsRequired()
                  .HasMaxLength(100);

                entity.Property(e => e.PhoneNumber)
                  .IsRequired()
                  .HasMaxLength(15);

                entity.Ignore(e => e.FullName);

                entity.Property<DateTime>("CreateAt")
                    .IsRequired()
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property<DateTime>("UpdatedAt")
                     .IsRequired()
                     .HasDefaultValueSql("GETUTCDATE()");

            });

            modelBuilder.Entity<VisitEntity>(entity =>
            {
                entity.ToTable("Visits");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .IsRequired()
                    .ValueGeneratedOnAdd();
                entity.Property(e => e.PersonGuid)
                    .IsRequired();

                entity.Property(e => e.EntryTime)
                    .IsRequired();
                entity.Property(e => e.ExitTime)
                    .IsRequired(false);

                entity.Ignore(e => e.isActive); 
                entity.Ignore(e => e.Duration);

                entity.HasOne(e => e.Person)
                    .WithMany()
                    .HasForeignKey(e => e.PersonGuid)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => e.PersonGuid);
                entity.HasIndex(e => e.EntryTime);
                entity.HasIndex(e => new {e.PersonGuid, e.ExitTime});

                entity.Property<DateTime>("CreateAt")
                    .IsRequired()
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property<DateTime>("UpdatedAt")
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()");



            });

        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellation = default)
        {
            //Aquí pueden ir extras, como actualizar la fecha

            UpdateTimestamps();
            ////////////////
            ////////////////


            return base.SaveChangesAsync(cancellation);
        }


        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Modified);

            foreach (var entry in entries) 
            {
                //if (entry.Metadata.FindProperty("UpdatedAt") != null){
                    entry.Property("UpdatedAt").CurrentValue = DateTime.UtcNow;

                //}
            }
        }


    }
}
