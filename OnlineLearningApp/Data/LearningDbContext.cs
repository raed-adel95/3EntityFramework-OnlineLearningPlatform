using System;
using Microsoft.EntityFrameworkCore;
using OnlineLearningApp.Enums;
using OnlineLearningApp.Models;

namespace OnlineLearningApp.Data
{
    public class LearningDbContext : DbContext
    {
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=OnlineLearningDb;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LearningDbContext).Assembly);

            modelBuilder.Entity<Instructor>().HasData(
                new Instructor { Id = 1, FullName = "Dr. Tarek Nabil", Email = "tarek@platform.com", Bio = "Senior Backend Architect", JoinedDate = new DateTime(2024, 1, 10) }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Programming", Description = "All software development", ParentCategoryId = null },
                new Category { Id = 2, Name = "Backend", Description = "Server-side development", ParentCategoryId = 1 },
                new Category { Id = 3, Name = "ASP.NET", Description = "Microsoft web framework", ParentCategoryId = 2 },
                new Category { Id = 4, Name = "Data Science", Description = "AI and Machine Learning", ParentCategoryId = null }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "EF Core Mastery", Description = "Complete guide", Price = 150m, Level = CourseLevel.Intermediate, IsPublished = true, PublishedDate = new DateTime(2025, 5, 1), InstructorId = 1, CategoryId = 3 },
                new Course { Id = 2, Title = "C# Basics", Description = "Start from zero", Price = 80m, Level = CourseLevel.Beginner, IsPublished = true, PublishedDate = new DateTime(2025, 3, 15), InstructorId = 1, CategoryId = 1 },
                new Course { Id = 3, Title = "Microservices Draft", Description = "Coming soon", Price = 250m, Level = CourseLevel.Advanced, IsPublished = false, PublishedDate = null, InstructorId = 1, CategoryId = 2 }
            );

            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, FullName = "Ali Mohamed", Email = "ali@student.com", DateOfBirth = new DateTime(2002, 4, 12) },
                new Student { Id = 2, FullName = "Mona Adel", Email = "mona@student.com", DateOfBirth = new DateTime(2001, 9, 20) }
            );

            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment { StudentId = 1, CourseId = 1, EnrollmentDate = new DateTime(2025, 6, 1), Progress = 40, Status = EnrollmentStatus.Active, FinalGrade = null },
                new Enrollment { StudentId = 2, CourseId = 1, EnrollmentDate = new DateTime(2025, 6, 2), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 95.5m }
            );
        }
    }
}