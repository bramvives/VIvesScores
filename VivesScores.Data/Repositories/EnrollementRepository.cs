using VivesScores.Models;

namespace VivesScores.Data.Repositories;

public class EnrollementRepository(VivesScoresDbContext dbContext): IEnrollementRepository
{
    public void Delete(int studentId, int courseId)
    {
        var dbEnrollenment = new Enrollment { CourseId = courseId, StudentId = studentId };

        dbContext.Enrollments.Attach(dbEnrollenment);
        dbContext.Enrollments.Remove(dbEnrollenment);

        dbContext.SaveChanges();
    }

    public void Create(Enrollment enrollment)
    {
        dbContext.Enrollments.Add(enrollment);
        dbContext.SaveChanges();
    }

    public void Edit(Enrollment enrollment)
    {
        dbContext.Enrollments.Update(enrollment);
        dbContext.SaveChanges();
    }
}