using System.Collections.Generic;

namespace u24892272_HW02.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        //Navigation property for the one-to-many relationship between categories and items
        public virtual ICollection<ItemType> ItemTypes { get; set; }
    }
}
