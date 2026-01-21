using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VivesScores.Models;
using VIvesScores.Ui.WebApp.Models;

namespace VIvesScores.Ui.WebApp.Controllers;

public class HomeController(IStudentRepository studentRepository) : Controller
{
    public IActionResult Index()
    {
        var students = studentRepository.GetAll();
        
        return View(students);
    }

}