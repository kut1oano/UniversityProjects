using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using u24892272_HW02.Models;
using System.IO;
using System;

namespace u24892272_HW02.Controllers
{
    public class FoodItemController : Controller
    {
        private readonly ApplicationDbContext context;

        //I'm injecting my database context so I can query my SQL tables
        public FoodItemController(ApplicationDbContext context)
        {
            this.context = context;
        }

        //I'm passing nullable integers here. If the user clicks "Search", the selected dropdown IDs will be passed in.
        //If they click "Clear" or visit the page for the first time, these will be null.
        public IActionResult Index(int? categoryId, int? itemTypeId, int? suburbId)
        {
            //1) I start by getting all the food items as an IQueryable so I can build onto the query before hitting the database.
            var query = context.FoodItems.AsQueryable();

            //2) If the user selected a category, I filter the query using LINQ.
            if (categoryId.HasValue)
            {
                query = query.Where(fooditem => fooditem.CategoryId == categoryId.Value);
            }

            //3) If the user selected an item type, I filter the query.
            if (itemTypeId.HasValue)
            {
                query = query.Where(fooditem => fooditem.ItemTypeId == itemTypeId.Value);
            }

            //4) If the user selected a Suburb, I filter the query.
            if (suburbId.HasValue)
            {
                query = query.Where(fooditem => fooditem.SuburbId == suburbId.Value);
            }

            //5) I package everything up into my ViewModel to send to the view.
            var viewModel = new ListingsViewModel
            {
                FoodItems = query.ToList(), //This executes the SQL and fetches my filtered list
                Categories = context.Categories.ToList(), //Getting all categories for the dropdown
                Suburbs = context.Suburbs.ToList(), //Getting all suburbs for the dropdown
                AllItemTypes = context.ItemTypes.ToList(), //Getting all types to send to the DOM
                SelectedCategoryId = categoryId,
                SelectedItemTypeId = itemTypeId,
                SelectedSuburbId = suburbId
            };

            return View(viewModel);
        }

        //This is the GET action to load the Claim page
        [HttpGet]
        public IActionResult Claim(int id)
        {
            //I'm using LINQ to fetch the exact food item the user clicked on based on the ID passed from the URL
            var itemToClaim = context.FoodItems.FirstOrDefault(f => f.FoodItemId == id);

            //If someone tries to manually type a bad ID into the URL, I'll just send them back to the listings
            if (itemToClaim == null || itemToClaim.ItemStatus == "Claimed")
            {
                return RedirectToAction("Index");
            }

            //I package the item and the list of all users into my ViewModel to send to the view
            var viewModel = new ClaimViewModel
            {
                SelectedItem = itemToClaim,
                Users = context.Users.ToList()
            };

            return View(viewModel);
        }

        //POST action to actually save the claim to the database
        [HttpPost]
        public IActionResult Claim(int id, int selectedUserId)
        {
            //I fetch the item from the database again so I can update it
            var item = context.FoodItems.FirstOrDefault(f => f.FoodItemId == id);

            if (item != null && item.ItemStatus == "Available")
            {
                //I update the status and link the item to the user who claimed it
                item.ItemStatus = "Claimed";
                item.ClaimedByUserId = selectedUserId;

                //I save the changes to the SQL database
                context.SaveChanges();
            }

            //Once the transaction is complete, I redirect the user back to the Home page to see the updated stats
            return RedirectToAction("Index", "Home");
        }

        //GET action to load the Post Surplus form
        [HttpGet]
        public IActionResult Create()
        {
            //I'm querying my database for all the lookup data so the dropdowns have options when the page loads
            var viewModel = new PostSurplusViewModel
            {
                Users = context.Users.ToList(),
                Categories = context.Categories.ToList(),
                AllItemTypes = context.ItemTypes.ToList(),
                Suburbs = context.Suburbs.ToList()
            };

            return View(viewModel);
        }

        //POST action to save the new item to the database
        [HttpPost]
        public IActionResult Create(PostSurplusViewModel model)
        {
            //First, I check if the user actually uploaded an image file
            if (model.ImageUpload != null && model.ImageUpload.Length > 0)
            {
                //I convert the uploaded IFormFile into a byte array, and then into a Base64 string
                using (var memoryStream = new MemoryStream())
                {
                    model.ImageUpload.CopyTo(memoryStream);
                    byte[] imageBytes = memoryStream.ToArray();

                    //I format the string with the HTML data prefix so it can be plugged directly into an <img> tag later
                    model.NewItem.ImageString = $"data:{model.ImageUpload.ContentType};base64,{Convert.ToBase64String(imageBytes)}";
                }
            }

            //I set the status to "Available" since it's a new food item
            model.NewItem.ItemStatus = "Available";

            //I link the food item to the user who posted it
            model.NewItem.PostedByUserId = model.SelectedUserId;

            //I add the new item to my Entity Framework context and commit the changes to SQL
            context.FoodItems.Add(model.NewItem);
            context.SaveChanges();

            //Once it saves, I redirect myself back to the Listings page so I can see my new item instantly
            return RedirectToAction("Index");
        }
    }
}