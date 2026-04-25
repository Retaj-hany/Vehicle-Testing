using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VehicleSystem.Models
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }
        [Required]
        public string PlateNumber { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }

        public int Year { get; set; }
        [ForeignKey("UserId")]
        public int UserId { get; set; }
        public User User { get; set; }

        public List<MainteanceRecord> MaintenanceRecords { get; set; } = new List<MainteanceRecord>();
    }
}
