using System.ComponentModel.DataAnnotations.Schema;
using VehicleSystem.Models;

namespace VehicleSystem.ViewModel
{
    public class VehicleVM
    {
        public int VehicleId { get; set; }
        public string PlateNumber { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }

        public int Year { get; set; }
        [ForeignKey("UserId")]
        public int UserId { get; set; }
        public User User { get; set; }

        public List<User> userss = new List<User>();
    }
}
