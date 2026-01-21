using Microsoft.EntityFrameworkCore;
using VivesScores.Models;

namespace VivesScores.Data;

public class VivesScoresDbContext(DbContextOptions<VivesScoresDbContext> options) : DbContext(options)
{
    public DbSet<Course> Courses { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>().HasMany(c => c.Enrollments).WithOne(e => e.Course).HasForeignKey(e => e.CourseId);
        
        modelBuilder.Entity<Student>().HasMany(s => s.Enrollments).WithOne(e => e.Student).HasForeignKey(e => e.StudentId);
    }

    public void Seed()
    {
        var students = new List<Student>
        {
            new Student { FirstName = "John", LastName = "Doe", Birthdate = new DateTime(2000, 1, 1), Email = "john.doe@gmail.com"},
            new Student { FirstName = "Bob", LastName = "Smith" , Birthdate = new DateTime(2003, 10, 12), Email = "bob.smith@gmail.com"},
            new Student { FirstName = "Jane", LastName = "Miller", Birthdate = new DateTime(1998, 11, 19), Email = "jane.miller@gmail.com" },
        };

        var courses = new List<Course>
        {
            new() { Name = "Web Development 2" },
            new() { Name = "Programming in Python" },
            new() { Name = "Databases" }
        };
        
        Students.AddRange(students);
        Courses.AddRange(courses);
        
        SaveChanges();

        var enrollements = new List<Enrollment>
        {
            new()
            {
                CourseId = Courses.First().Id,
                StudentId = Students.First().Id,
            },
            new()
            {
                CourseId = Courses.Last().Id,
                StudentId = Students.Last().Id,
            }
        };
        
        Enrollments.AddRange(enrollements);
        SaveChanges();
    }
}