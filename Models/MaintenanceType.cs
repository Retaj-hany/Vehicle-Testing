using System.ComponentModel.DataAnnotations;

namespace VehicleSystem.Models
{
    public class MaintenanceType
    {
        [Key]
        public int MaintenanceTypeId { get; set; }
        [Required]
        public string Name { get; set; }

        public int RecommendedKm { get; set; }

        public List<MainteanceRecord> MaintenanceRecords { get; set; } = new List<MainteanceRecord>();
    }
}
