using System.ComponentModel.DataAnnotations;

namespace VivesScores.Models;

public class Course
{
    [Key] public int Id { get; set; }
    
    [Required] [MaxLength(255)] public string Name { get; set; }
    
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();                                                                                                                                                                                   

}
