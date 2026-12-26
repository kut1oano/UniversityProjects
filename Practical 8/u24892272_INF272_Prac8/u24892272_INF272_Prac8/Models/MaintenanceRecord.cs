using System.ComponentModel.DataAnnotations;

namespace u24892272_INF272_Prac8.Models
{
    public class MaintenanceRecord
    {
        [Key]
        public int MaintenanceId { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }

        // Foreign Key mapping back to Equipment
        public int EquipmentId { get; set; }

        // Navigation property mapping back to the specific Equipment item
        // 'virtual' is required for lazy loading.
        public virtual Equipment Equipment { get; set; }
    }
}
