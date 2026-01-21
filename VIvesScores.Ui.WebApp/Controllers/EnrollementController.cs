using Microsoft.AspNetCore.Mvc;
using VivesScores.Models;
using VIvesScores.Ui.WebApp.Models;

namespace VIvesScores.Ui.WebApp.Controllers;

public class EnrollementController(
    IStudentRepository studentRepository,
    IEnrollementRepository enrollementRepository,
    ICourseRepository courseRepository) : Controller
{
    [HttpGet("Enrollement/{studentId:int}")]
    public IActionResult Index(int studentId)
    {
        var student = studentRepository.GetById(studentId);
        if (student == null)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new EnrollementViewModel { Student = student, EditScore = new EditScoreModel() });
    }

    [HttpGet("Enrollement/{studentId:int}/Enroll")]
    public IActionResult Enroll(int studentId)
    {
        var student = studentRepository.GetById(studentId);
        if (student == null)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["StudentId"] = studentId;
        ViewData["Courses"] = courseRepository.All();

        return View();
    }


    [HttpPost("Enrollement/{studentId:int}/Enroll")]
    public IActionResult Enroll(Enrollment enrollment)
    {
        if (!ModelState.IsValid)
        {
            ViewData["StudentId"] = enrollment.StudentId;
            ViewData["Courses"] = courseRepository.All();
            return View(enrollment);
        }

        var student = studentRepository.GetById(enrollment.StudentId);

        if (student != null && student.Enrollments.Any(e => e.CourseId == enrollment.CourseId))
        {
            ViewData["StudentId"] = enrollment.StudentId;
            ViewData["Courses"] = courseRepository.All();
            ModelState.AddModelError("CourseId",
                $"This student is already enrolled in {student.Enrollments.First(e => e.CourseId == enrollment.CourseId).Course?.Name}");
            return View(enrollment);
        }

        enrollementRepository.Create(enrollment);

        return RedirectToAction("Index", "Enrollement", new { studentId = enrollment.StudentId });
    }

    public IActionResult Delete([FromForm] int courseId, [FromForm] int studentId)
    {
        enrollementRepository.Delete(studentId, courseId);
        return RedirectToAction("Index", "Enrollement", new { studentId });
    }

    [HttpPost]
    public IActionResult EditScore(EditScoreModel editScoreModel)
    {
        if (editScoreModel.CourseId == null || editScoreModel.StudentId == null || editScoreModel.Score is < 0 or > 20)
        {
            return RedirectToAction("Index", "Home");
        }


        enrollementRepository.Edit(new Enrollment
        {
            CourseId = (int)editScoreModel.CourseId, StudentId = (int)editScoreModel.StudentId,
            Score = editScoreModel.Score
        });
        return RedirectToAction("Index", "Enrollement", new { studentId = editScoreModel.StudentId });
    }
}