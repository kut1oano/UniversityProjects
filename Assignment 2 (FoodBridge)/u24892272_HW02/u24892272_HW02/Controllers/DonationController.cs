using Microsoft.AspNetCore.Mvc;
using u24892272_HW02.Models;
using System.Linq;

namespace u24892272_HW02.Controllers
{
    public class DonationController : Controller
    {
        private readonly ApplicationDbContext context;

        public DonationController(ApplicationDbContext context)
        {
            this.context = context;
        }

        //GET action to load the page and the current progress bar status
        [HttpGet]
        public IActionResult Create()
        {
            //I'm using the LINQ .sum() method to easily add up all the amounts in the donations table
            decimal currentTotal = context.Donations.Sum(d => d.Amount);

            var viewModel = new FundViewModel
            {
                Users = context.Users.ToList(),
                TotalRaised = currentTotal
            };

            return View(viewModel);
        }

        //POST action to save the money amounts to the database
        [HttpPost]
        public IActionResult Create(FundViewModel model)
        {
            //I link the donation to the user selected in the dropdown
            model.NewDonation.UserId = model.SelectedUserId;

            //I add it to the database and save
            context.Donations.Add(model.NewDonation);
            context.SaveChanges();

            //I redirect back to the exact same page so the user can immediately see the progress bar move
            return RedirectToAction("Create");
        }
    }
}