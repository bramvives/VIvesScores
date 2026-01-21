namespace VivesScores.Models;

public interface IEnrollementRepository
{
    void Delete(int studentId, int courseId);
    
    void Create(Enrollment enrollment);
    
    void Edit(Enrollment enrollment);
}