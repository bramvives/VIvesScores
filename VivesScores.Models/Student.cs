using System.ComponentModel.DataAnnotations;

namespace VivesScores.Models;

public class Student
{
    [Key] public int Id { get; set; }
    
    [Required] [MaxLength(255)] public string FirstName { get; set; }
    [Required] [MaxLength(255)] public string LastName { get; set; }
    [Required] public DateTime Birthdate { get; set; }
    [Required] [EmailAddress] public string Email { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();                                                                                                                                                                                   

}