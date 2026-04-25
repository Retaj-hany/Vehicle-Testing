using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using VehicleSystem.Models;

namespace VehicleSystem.ViewModel
{
    public class MainenanceRecordVM
    {
        public int MainteanceRecordId { get; set; }

        public int CurrentKm { get; set; }

        public string Notes { get; set; }

        public DateTime ServiceDate { get; set; }
        [ForeignKey("VehicleId")]
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; }
        [ForeignKey("MaintenanceTypeId")]
        public int MaintenanceTypeId { get; set; }
        public MaintenanceType MaintenanceType { get; set; }
        public List<Vehicle> vehicless = new List<Vehicle>();
        public List<MaintenanceType> maintenanceTypess = new List<MaintenanceType>();
    }
}
