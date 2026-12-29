using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;
using u24892272_HW02.Models;

namespace u24892272_HW02.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext context;

        //Inject the database context
        public HomeController(ApplicationDbContext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            //LINQ query to get only the food items that have been claimed
            var claimedItems = context.FoodItems
                .Where(f => f.ItemStatus == "Claimed")
                .ToList();

            //Pass the list to the View
            return View(claimedItems);
        }
    }
}