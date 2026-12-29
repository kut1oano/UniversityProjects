namespace u24892272_HW02.Models
{
    public class Donation
    {
        public int DonationId { get; set; }
        public decimal Amount { get; set; }

        public int UserId { get; set; }
        public virtual User User { get; set; }
    }
}
