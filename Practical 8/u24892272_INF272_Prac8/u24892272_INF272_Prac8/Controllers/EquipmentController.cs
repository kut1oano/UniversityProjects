using Microsoft.AspNetCore.Mvc;
using u24892272_INF272_Prac8.Models;
using Microsoft.EntityFrameworkCore;

namespace u24892272_INF272_Prac8.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        //Injecting the database context
        public EquipmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        //Displaying the equipment data
        public IActionResult Index()
        {
            var equipment = _context.Equipments.ToList();
            return View(equipment);
        }

        //Task 3: LINQ Query (Filter and Order)
        public IActionResult MonitoringEquipment()
        {
            //1. Filter using .Where() to get only "Monitoring" equipment
            //2. Order using .OrderBy() to sort alphabetically (ascending) by name
            var monitoringEquipment = _context.Equipments
                .Where(e => e.EquipmentType == "Monitoring")
                .OrderBy(e => e.EquipmentName)
                .ToList();

            return View(monitoringEquipment);
        }

        //Task 4: Eager Loading
        //Eager Loading loads the related data (MaintenanceRecords) immediately along with the main data
        //as part of the initial database query using the .Include() method.
        public IActionResult EagerLoading(int id = 1)
        {
            var equipment = _context.Equipments
                .Include(e => e.MaintenanceRecords) //requesting all the related data immediately using .Include()
                .FirstOrDefault(e => e.EquipmentId == id);

            return View(equipment);
        }

        //Task 5: Explicit Loading
        //Explicit Loading differs from Eager Loading because the related data is NOT loaded in the initial query.
        //Instead, the programmer explicitly requests the related records in a separate, subsequent database call
        //using the .Load() method.
        public IActionResult ExplicitLoading(int id = 2) // Defaulting to ID 2 for variety
        {
            //1. Initial query: Retrieves ONLY the equipment without the collection
            var equipment = _context.Equipments
                .FirstOrDefault(e => e.EquipmentId == id);

            //2. Explicitly load the related maintenance records in a separate call
            if (equipment != null)
            {
                _context.Entry(equipment).Collection(e => e.MaintenanceRecords).Load();
            }

            return View(equipment);
        }

        //Task 6: Lazy Loading
        //Lazy Loading differs from Eager and Explicit loading because the related records are not requested
        //in the initial query or via a separate manual query. Instead, they are loaded automatically on-demand
        //only when the navigation property is accessed by the application (like in the Razor view).
        //This is possible because of the EF Core Proxies and 'virtual' navigation properties.
        public IActionResult LazyLoading(int id = 3) // Defaulting to ID 3
        {
            // Retrieve equipment WITHOUT using .Include() (Eager) or .Load() (Explicit)
            var equipment = _context.Equipments
                .FirstOrDefault(e => e.EquipmentId == id);

            return View(equipment);
        }
    }
}
