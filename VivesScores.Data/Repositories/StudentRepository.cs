using Microsoft.EntityFrameworkCore;
using VivesScores.Models;

namespace VivesScores.Data.Repositories;

public class StudentRepository(VivesScoresDbContext dbContext) : IStudentRepository
{
    public IEnumerable<Student> GetAll()
    {
        return dbContext.Students
            .Include(s => s.Enrollments)
            .ThenInclude(e => e.Course)
            .ToList();
    }

    public Student? GetById(int id)
    {
        return dbContext.Students
            .Include(s => s.Enrollments)
            .ThenInclude(e => e.Course)
            .FirstOrDefault(s => s.Id == id);
    }
}