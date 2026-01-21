namespace VivesScores.Models;

public interface IStudentRepository
{
    IEnumerable<Student> GetAll();
    
    Student? GetById(int id);
    
}