using System.ComponentModel.DataAnnotations;

namespace VIvesScores.Ui.WebApp.Models;

public class EditScoreModel
{
    [Required] public int? CourseId { get; set; }

    [Required] public int? StudentId { get; set; }

    [Range(0, 20)] public int? Score { get; set; }
}