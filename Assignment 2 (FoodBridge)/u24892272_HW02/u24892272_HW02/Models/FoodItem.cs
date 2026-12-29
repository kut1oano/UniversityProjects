namespace u24892272_HW02.Models
{
    public class FoodItem
    {
        public int FoodItemId { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; } 
        public string Storage { get; set; } //Ambient, Chilled, or Frozen
        public DateTime BestBeforeDate { get; set; }
        public string ItemNotes { get; set; }
        public string ItemStatus { get; set; } //"Available" or "Claimed"
        public string ImageString { get; set; } //I will be storing my images as Base64 strings

        //Foreign keys for each food item
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }

        public int ItemTypeId { get; set; }
        public virtual ItemType ItemType { get; set; }

        public int SuburbId { get; set; }
        public virtual Suburb Suburb { get; set; }

        public int PostedByUserId { get; set; }
        public virtual User PostedByUser { get; set; }

        public int? ClaimedByUserId { get; set; }
        public virtual User ClaimedByUser { get; set; }
    }
}
