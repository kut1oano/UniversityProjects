using System.Collections.Generic;

namespace u24892272_HW02.Models
{
    public class ItemType
    {
        public int ItemTypeId { get; set; }
        public string TypeName { get; set; }

        public int CategoryId { get; set; }

        //Links back to the Category class to complete the one-to-many relationship
        public virtual Category Category { get; set; } 
    }
}
