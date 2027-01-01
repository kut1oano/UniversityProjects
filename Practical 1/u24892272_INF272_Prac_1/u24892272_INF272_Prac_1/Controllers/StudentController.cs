using Microsoft.AspNetCore.Mvc;
using u24892272_INF272_Prac_1.Models;

namespace u24892272_INF272_Prac_1.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Alice Mokoena", Email = "alice.mokoena@example.com" },
            new Student { Id = 2, Name = "Thabo Ndlovu", Email = "thabo.ndlovu@example.com" },
            new Student { Id = 3, Name = "Sarah van der Merwe", Email = "sarah.vdm@example.com" }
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
