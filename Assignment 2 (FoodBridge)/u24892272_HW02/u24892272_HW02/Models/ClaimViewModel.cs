using System.Collections.Generic;

namespace u24892272_HW02.Models
{
    //I am creating this ViewModel to package the specific food item being claimed 
    //together with the list of users so I can populate the dropdown on the form.
    public class ClaimViewModel
    {
        //This will hold the details of the item the user clicked on
        public FoodItem SelectedItem { get; set; }

        //This holds the lookup data for the full name dropdown
        public List<User> Users { get; set; }

        //I'll use this property to capture the ID of the user who submits the claim
        public int SelectedUserId { get; set; }
    }
}