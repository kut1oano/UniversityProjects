using System.ComponentModel.DataAnnotations;

namespace u24892272_INF272_Prac8.Models
{
    public class Equipment
    {
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; }
        public string EquipmentType { get; set; }
        public DateTime PurchaseDate { get; set; }

        // Navigation property for one-to-many relationship. 
        // 'virtual' is required for lazy loading.
        public virtual ICollection<MaintenanceRecord> MaintenanceRecords { get; set; }
    }
}
