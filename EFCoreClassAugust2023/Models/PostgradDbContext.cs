using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreClassAugust2023.Models
{
    internal class PostgradDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Professor> Professors { get; set; }
        public DbSet<Subject> Subjects { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source = DESKTOP-HH0G8JM\\SQLEXPRESS; Initial Catalog = PostgradEF; Integrated Security = true; Trust Server Certificate = true;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seeding
            modelBuilder.Entity<Student>()
                .HasData(new Student() { Id = 1, Name = "Bobby", Dob = DateTime.Now.AddDays(-1) },
                new Student() { Id = 2, Name = "Alice" });

            modelBuilder.Entity<Subject>()
                .HasData(new Subject() { Id = 1, Code = "ABCDE", Title = "Learning to cry in the shower" });

            modelBuilder.Entity<Student>()
               .HasMany(std => std.Subjects)
               .WithMany(sub => sub.Students)
               .UsingEntity<Dictionary<string, object>>(
                   "StudentSubject",
                   l => l.HasOne<Subject>().WithMany().HasForeignKey("SubjectsId"),
                   r => r.HasOne<Student>().WithMany().HasForeignKey("StudentsId"),
                   je =>
                   {
                       je.HasKey("StudentsId", "SubjectsId");
                       je.HasData(
                           new { StudentsId = 1, SubjectsId = 1 }
                           );
                   }
               );
        }
    }
}
