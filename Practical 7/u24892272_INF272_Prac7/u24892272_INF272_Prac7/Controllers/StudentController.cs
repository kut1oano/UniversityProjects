using Microsoft.AspNetCore.Mvc;
using u24892272_INF272_Prac7.Models;

namespace u24892272_INF272_Prac7.Controllers
{
    public class StudentController : Controller
    {
        StudentRepository repository = new StudentRepository();


        public IActionResult Index()
        {
            var students = repository.GetAllStudents();

            ViewBag.ClassAverage = repository.GetClassAverage();

            return View(students);
        }

        public IActionResult CreateStudent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateStudent(Student student)
        {
            if (ModelState.IsValid)
            {
                repository.InsertStudent(student);

                return RedirectToAction("Index");
            }

            return View(student);
        }

        //Opens the update grade form for a specific student
        public IActionResult UpdateGrade(int id)
        {
            var student = repository.GetStudentById(id);
            return View(student);
        }

        //This method handles the save action
        [HttpPost]
        public IActionResult UpdateGrade(Student student)
        {
            //Check that a grade was provided before saving
            if (student.Grade.HasValue)
            {
                repository.UpdateStudentGrade(student.Student_Id, student.Grade.Value);

                return RedirectToAction("Index");
            }

            //Return to the form if it fails
            return View(student);
        }
    }
}
