using VivesScores.Models;

namespace VivesScores.Data.Repositories;

public class CourseRepository(VivesScoresDbContext dbContext): ICourseRepository
{
    public IEnumerable<Course> All()
    {
        return dbContext.Courses.ToList();
    }
}