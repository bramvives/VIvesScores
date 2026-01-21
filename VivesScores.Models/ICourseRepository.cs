namespace VivesScores.Models;

public interface ICourseRepository
{
    IEnumerable<Course> All();
}