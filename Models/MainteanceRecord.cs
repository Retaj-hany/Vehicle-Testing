using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VehicleSystem.Models
{
    public class MainteanceRecord
    {
        [Key]
        public int MainteanceRecordId { get; set; }

        [Required, DataType(DataType.Date)]

        public int CurrentKm { get; set; }

        public string Notes { get; set; }

        public DateTime ServiceDate { get; set; }
        [ForeignKey("VehicleId")]
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; }
        [ForeignKey("MaintenanceTypeId")]
        public int MaintenanceTypeId { get; set; }
        public MaintenanceType MaintenanceType { get; set; }

    }
}
