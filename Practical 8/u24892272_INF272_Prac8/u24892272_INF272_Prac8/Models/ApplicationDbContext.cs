using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using u24892272_INF272_Prac8.Models;

namespace u24892272_INF272_Prac8.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            // Forces Entity Framework to generate the database automatically
            Database.EnsureCreated();
        }

        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<MaintenanceRecord> MaintenanceRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Seed Equipment Table
            modelBuilder.Entity<Equipment>().HasData(
                new Equipment { EquipmentId = 1, EquipmentName = "Patient Monitor", EquipmentType = "Monitoring", PurchaseDate = new DateTime(2025, 3, 15) },
                new Equipment { EquipmentId = 2, EquipmentName = "Ventilator", EquipmentType = "Life Support", PurchaseDate = new DateTime(2024, 7, 10) },
                new Equipment { EquipmentId = 3, EquipmentName = "ECG Machine", EquipmentType = "Monitoring", PurchaseDate = new DateTime(2025, 1, 20) },
                new Equipment { EquipmentId = 4, EquipmentName = "Ultrasound Machine", EquipmentType = "Imaging", PurchaseDate = new DateTime(2024, 11, 5) },
                new Equipment { EquipmentId = 5, EquipmentName = "Infusion Pump", EquipmentType = "Medication", PurchaseDate = new DateTime(2025, 6, 18) }
            );

            // 2. Seed Maintenance Record Table (2 per equipment)
            modelBuilder.Entity<MaintenanceRecord>().HasData(
                new MaintenanceRecord { MaintenanceId = 1, MaintenanceDate = new DateTime(2026, 1, 15), Description = "Battery replaced", Cost = 1500.00m, EquipmentId = 1 },
                new MaintenanceRecord { MaintenanceId = 2, MaintenanceDate = new DateTime(2026, 7, 20), Description = "System inspection", Cost = 800.00m, EquipmentId = 1 },
                new MaintenanceRecord { MaintenanceId = 3, MaintenanceDate = new DateTime(2026, 2, 10), Description = "Annual service", Cost = 2500.00m, EquipmentId = 2 },
                new MaintenanceRecord { MaintenanceId = 4, MaintenanceDate = new DateTime(2026, 8, 5), Description = "Filter replaced", Cost = 1200.00m, EquipmentId = 2 },
                new MaintenanceRecord { MaintenanceId = 5, MaintenanceDate = new DateTime(2026, 3, 12), Description = "Electrical inspection", Cost = 950.00m, EquipmentId = 3 },
                new MaintenanceRecord { MaintenanceId = 6, MaintenanceDate = new DateTime(2026, 8, 18), Description = "Calibration completed", Cost = 1100.00m, EquipmentId = 3 },
                new MaintenanceRecord { MaintenanceId = 7, MaintenanceDate = new DateTime(2026, 1, 25), Description = "Probe inspection", Cost = 1800.00m, EquipmentId = 4 },
                new MaintenanceRecord { MaintenanceId = 8, MaintenanceDate = new DateTime(2026, 6, 30), Description = "Software update", Cost = 750.00m, EquipmentId = 4 },
                new MaintenanceRecord { MaintenanceId = 9, MaintenanceDate = new DateTime(2026, 2, 5), Description = "Pump calibration", Cost = 650.00m, EquipmentId = 5 },
                new MaintenanceRecord { MaintenanceId = 10, MaintenanceDate = new DateTime(2026, 7, 15), Description = "Battery replaced", Cost = 500.00m, EquipmentId = 5 }
            );
        }
    }
}
