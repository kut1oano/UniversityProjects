using System.Collections.Generic;

namespace u24892272_HW02.Models
{
    //I am creating this ViewModel to separate my presentation logic from my data model. 
    //It groups my FoodItems and my dropdown lists into one neat package for the view.
    public class ListingsViewModel
    {
        //The list of items I want to display on the page
        public List<FoodItem> FoodItems { get; set; }

        //The lookup data I need to populate my dropdown filters
        public List<Category> Categories { get; set; }
        public List<Suburb> Suburbs { get; set; }
        public List<ItemType> AllItemTypes { get; set; }

        //Properties to hold the values the user actually selects so I can keep them selected after searching
        public int? SelectedCategoryId { get; set; }
        public int? SelectedItemTypeId { get; set; }
        public int? SelectedSuburbId { get; set; }
    }
}