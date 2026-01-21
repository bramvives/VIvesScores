using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace VivesScores.Models;

[PrimaryKey(nameof(StudentId), nameof(CourseId))]
public class Enrollment
{
    [Required] public int StudentId { get; set; }
    public Student? Student { get; set; }

    [Required] public int CourseId { get; set; }
    public Course? Course { get; set; }

    public float? Score { get; set; }
}