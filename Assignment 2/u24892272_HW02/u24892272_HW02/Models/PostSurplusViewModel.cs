using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace u24892272_HW02.Models
{
    //I'm creating this ViewModel to bundle all my dropdown lists, the uploaded file, 
    //and the new food item properties together into one package for the form.
    public class PostSurplusViewModel
    {
        //This object will hold all the typed-in text from the form fields
        public FoodItem NewItem { get; set; }

        //I need this specific IFormFile property to catch the uploaded image from the HTML form
        public IFormFile ImageUpload { get; set; }

        //The ID of the user posting the item
        public int SelectedUserId { get; set; }

        //Lookup lists to populate all my dropdown menus
        public List<User> Users { get; set; }
        public List<Category> Categories { get; set; }
        public List<ItemType> AllItemTypes { get; set; } //I need ALL item types here for my jQuery filter to work locally
        public List<Suburb> Suburbs { get; set; }
    }
}