using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using OnlineLearningApp.Data;
using OnlineLearningApp.Enums;
using OnlineLearningApp.Models;

namespace OnlineLearningApp
{
    class Program
    {
        static void Main(string[] args)
        {
            using var db = new LearningDbContext();

            Console.WriteLine("=== 1. CREATE OPERATIONS ===");
            int newInstructorId = AddInstructor(db, "Eng. Nourhan Sami", "nourhan@platform.com", "Cloud & DevOps Expert");
            int newCourseId = AddCourse(db, "Docker & Kubernetes", "Container orchestration", 200m, CourseLevel.Advanced, newInstructorId, 2);
            AddCourse(db, "Invalid Course", "Test missing FK", 50m, CourseLevel.Beginner, 999, 2);
            var newStudentIds = AddThreeStudents(db);

            
            EnrollStudent(db, newStudentIds[0], 1); 
            EnrollStudent(db, newStudentIds[1], 1); 
            EnrollStudent(db, newStudentIds[0], 3); 
            EnrollStudent(db, 1, 1);                

            Console.WriteLine("\n=== 2. READ OPERATIONS ===");
            FindCourse(db, 1, "EF Core Mastery");
            FindCourse(db, 999, "Non Existent Course");
            FilterCoursesByPrice(db, 70m, 180m);
            PrintCategoryHierarchy(db, 1);
            PrintCourseRoster(db, 1);

            Console.WriteLine("\n=== 3. UPDATE OPERATIONS ===");
            ChangeCoursePrice(db, 2, 95m);
            UpdateEnrollmentProgress(db, newStudentIds[0], 1, 150); 
            UpdateEnrollmentProgress(db, newStudentIds[0], 1, 100); 
            PublishCourse(db, 3);

            Console.WriteLine("\n=== 4. DELETE OPERATIONS ===");
            UnenrollStudent(db, newStudentIds[1], 1);
            DeleteCategoryUnsafeThenSafe(db, 1); 
            DeleteCourseWithEnrollments(db, 1);
        }

        static int AddInstructor(LearningDbContext db, string name, string email, string? bio)
        {
            var instructor = new Instructor
            {
                FullName = name,
                Email = email,
                Bio = bio,
                JoinedDate = DateTime.Now
            };
            db.Instructors.Add(instructor);
            db.SaveChanges();
            Console.WriteLine($"Added Instructor: {instructor.FullName} (Id: {instructor.Id})");
            return instructor.Id;
        }

        static int AddCourse(LearningDbContext db, string title, string? desc, decimal price, CourseLevel level, int instructorId, int categoryId)
        {
            bool instructorExists = db.Instructors.Any(i => i.Id == instructorId);
            bool categoryExists = db.Categories.Any(c => c.Id == categoryId);

            if (!instructorExists || !categoryExists)
            {
                Console.WriteLine($"Cannot add course '{title}': Instructor ({instructorId}) or Category ({categoryId}) does not exist.");
                return -1;
            }

            var course = new Course
            {
                Title = title,
                Description = desc,
                Price = price,
                Level = level,
                IsPublished = false,
                PublishedDate = null,
                InstructorId = instructorId,
                CategoryId = categoryId
            };
            db.Courses.Add(course);
            db.SaveChanges();
            Console.WriteLine($"Added Course: {course.Title} (Id: {course.Id})");
            return course.Id;
        }

        static List<int> AddThreeStudents(LearningDbContext db)
        {
            var students = new List<Student>
            {
                new Student { FullName = "Omar Khaled", Email = "omar@student.com", DateOfBirth = new DateTime(2003, 1, 15) },
                new Student { FullName = "Yara Hassan", Email = "yara@student.com", DateOfBirth = new DateTime(2002, 7, 8) },
                new Student { FullName = "Ziad Tamer", Email = "ziad@student.com", DateOfBirth = new DateTime(2004, 11, 3) }
            };
            db.Students.AddRange(students);
            db.SaveChanges();

            var ids = students.Select(s => s.Id).ToList();
            Console.WriteLine($"Added 3 Students with Ids: {string.Join(", ", ids)}");
            return ids;
        }

        static void EnrollStudent(LearningDbContext db, int studentId, int courseId)
        {
            var student = db.Students.Find(studentId);
            if (student == null)
            {
                Console.WriteLine($"Enrollment refused: Student {studentId} not found.");
                return;
            }

            var course = db.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Enrollment refused: Course {courseId} not found.");
                return;
            }

            if (!course.IsPublished)
            {
                Console.WriteLine($"Enrollment refused: Course '{course.Title}' is not published yet.");
                return;
            }

            var existing = db.Enrollments.Find(studentId, courseId);
            if (existing != null)
            {
                Console.WriteLine($"Enrollment refused: Student {studentId} is already enrolled in Course {courseId}.");
                return;
            }

            db.Enrollments.Add(new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now,
                Progress = 0,
                Status = EnrollmentStatus.Active
            });
            db.SaveChanges();
            Console.WriteLine($"Enrolled Student {studentId} into Course '{course.Title}'.");
        }

        static void FindCourse(LearningDbContext db, int id, string title)
        {
            var byId = db.Courses.Find(id);
            Console.WriteLine(byId != null ? $"Find({id}): {byId.Title}" : $"Find({id}): not found");

            var byTitle = db.Courses.FirstOrDefault(c => c.Title == title);
            Console.WriteLine(byTitle != null ? $"FirstOrDefault('{title}'): Id={byTitle.Id}" : $"FirstOrDefault('{title}'): not found");
        }

        static void FilterCoursesByPrice(LearningDbContext db, decimal minPrice, decimal maxPrice)
        {
            var filtered = db.Courses
                .Where(c => c.Price >= minPrice && c.Price <= maxPrice)
                .OrderByDescending(c => c.Price)
                .Select(c => new { c.Title, c.Level, c.Price })
                .ToList();

            Console.WriteLine($"Courses between {minPrice} and {maxPrice}:");
            foreach (var c in filtered)
            {
                Console.WriteLine($"  {c.Title} | {c.Level} | {c.Price}");
            }
        }

        static void PrintCategoryHierarchy(LearningDbContext db, int parentId)
        {
            var subs = db.Categories.Where(c => c.ParentCategoryId == parentId).ToList();
            Console.WriteLine($"Direct sub-categories of Category {parentId}: {string.Join(", ", subs.Select(s => s.Name))}");

            var topLevel = db.Categories.Where(c => c.ParentCategoryId == null).ToList();
            Console.WriteLine($"Top-level categories: {string.Join(", ", topLevel.Select(t => t.Name))}");
        }

        static void PrintCourseRoster(LearningDbContext db, int courseId)
        {
            var studentIds = db.Enrollments
                .Where(e => e.CourseId == courseId)
                .Select(e => e.StudentId)
                .ToList();

            var studentNames = db.Students
                .Where(s => studentIds.Contains(s.Id))
                .Select(s => s.FullName)
                .ToList();

            Console.WriteLine($"Course {courseId} has {studentNames.Count} enrolled students: {string.Join(", ", studentNames)}");
        }

        static void ChangeCoursePrice(LearningDbContext db, int courseId, decimal newPrice)
        {
            var course = db.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Course {courseId} not found.");
                return;
            }
            course.Price = newPrice;
            db.SaveChanges();
            Console.WriteLine($"Updated '{course.Title}' price to {course.Price}.");
        }

        static void UpdateEnrollmentProgress(LearningDbContext db, int studentId, int courseId, int newProgress)
        {
            if (newProgress < 0 || newProgress > 100)
            {
                Console.WriteLine($"Invalid progress ({newProgress}): Progress must be between 0 and 100.");
                return;
            }

            var enrollment = db.Enrollments.Find(studentId, courseId);
            if (enrollment == null)
            {
                Console.WriteLine($"Enrollment ({studentId}, {courseId}) not found.");
                return;
            }

            enrollment.Progress = newProgress;
            if (newProgress == 100)
            {
                enrollment.Status = EnrollmentStatus.Completed;
            }
            db.SaveChanges();
            Console.WriteLine($"Updated Enrollment ({studentId}, {courseId}): Progress={enrollment.Progress}%, Status={enrollment.Status}");
        }

        static void PublishCourse(LearningDbContext db, int courseId)
        {
            var course = db.Courses.Find(courseId);
            if (course == null)
            {
                Console.WriteLine($"Course {courseId} not found.");
                return;
            }
            course.IsPublished = true;
            course.PublishedDate = DateTime.Now;
            db.SaveChanges();
            Console.WriteLine($"Published '{course.Title}' on {course.PublishedDate}.");
        }

        static void UnenrollStudent(LearningDbContext db, int studentId, int courseId)
        {
            var enrollment = db.Enrollments.Find(studentId, courseId);
            if (enrollment == null)
            {
                Console.WriteLine($"Enrollment ({studentId}, {courseId}) not found.");
                return;
            }
            db.Enrollments.Remove(enrollment);
            db.SaveChanges();
            Console.WriteLine($"Unenrolled Student {studentId} from Course {courseId}.");
        }

        static void DeleteCategoryUnsafeThenSafe(LearningDbContext db, int categoryId)
        {
            using var cleanDb = new LearningDbContext();
            var category = cleanDb.Categories.Find(categoryId);
            if (category == null) return;

            try
            {
                cleanDb.Categories.Remove(category);
                cleanDb.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Caught DbUpdateException when deleting Category {categoryId}: {ex.InnerException?.Message ?? ex.Message}");
                cleanDb.Entry(category).State = EntityState.Unchanged;
            }

            bool hasSubCategories = cleanDb.Categories.Any(c => c.ParentCategoryId == categoryId);
            if (hasSubCategories)
            {
                Console.WriteLine($"Safe check: Cannot delete Category '{category.Name}' because it still has sub-categories.");
            }
            else
            {
                cleanDb.Categories.Remove(category);
                cleanDb.SaveChanges();
                Console.WriteLine($"Deleted Category '{category.Name}'.");
            }
        }
        

        static void DeleteCourseWithEnrollments(LearningDbContext db, int courseId)
        {
            int beforeCount = db.Enrollments.Count(e => e.CourseId == courseId);
            Console.WriteLine($"Enrollments for Course {courseId} BEFORE deleting course: {beforeCount}");

            var course = db.Courses.Find(courseId);
            if (course != null)
            {
                db.Courses.Remove(course);
                db.SaveChanges();
            }

            int afterCount = db.Enrollments.Count(e => e.CourseId == courseId);
            Console.WriteLine($"Enrollments for Course {courseId} AFTER deleting course: {afterCount}");

            
        }
    }
}
