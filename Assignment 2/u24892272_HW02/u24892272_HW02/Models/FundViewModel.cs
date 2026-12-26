using System.Collections.Generic;

namespace u24892272_HW02.Models
{
    //I'm creating this ViewModel to package the new donation form data, my list of users, 
    //and the variables needed to calculate the progress bar all into one object.
    public class FundViewModel
    {
        //This will hold the amount the user types in
        public Donation NewDonation { get; set; }

        //The ID of the user making the donation
        public int SelectedUserId { get; set; }

        //The list of users to populate my dropdown
        public List<User> Users { get; set; }

        //These properties will drive the math for my Bootstrap progress bar
        public decimal TotalRaised { get; set; }

        //I'm setting the goal amount as R100000
        public decimal GoalAmount { get; set; } = 100000.00m;
    }
}