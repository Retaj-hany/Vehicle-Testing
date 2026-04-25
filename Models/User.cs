using System.ComponentModel.DataAnnotations;

namespace VehicleSystem.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [MinLength(11)]
        [MaxLength(11)]

        public string Phone { get; set; }

        public List<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    }
}
