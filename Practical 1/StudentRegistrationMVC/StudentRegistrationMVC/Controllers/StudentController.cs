using Microsoft.AspNetCore.Mvc;
using StudentRegistrationMVC.Models;

namespace StudentRegistrationMVC.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> students = new List<Student>
        {
            new Student {Id = 1, Name = "Kutloano", Email = "kutloanototi085@gmail.com"},
            new Student {Id = 2, Name = "Andani", Email = "andanimafhara182@gmail.com"},
            new Student {Id = 3, Name = "Joy", Email = "joyokwonkwo365@gmail.com"}
        };

        public IActionResult Index()
        {
            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            students.Add(student);
            return RedirectToAction("Index");
        }
    }
}
