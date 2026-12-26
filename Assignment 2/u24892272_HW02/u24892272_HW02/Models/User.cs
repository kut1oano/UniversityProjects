namespace u24892272_HW02.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }

        //Read only property for my dropdown boxes
        public string FullName => $"{FirstName} {LastName}";
    }
}