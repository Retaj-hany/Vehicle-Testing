using VehicleSystem.Models;

namespace VehicleSystem.Repos.Interface
{
    public interface IVehicle
    {
        List<Vehicle> GetAll();
        Vehicle GetById(int id);
        void Add(Vehicle vehicle);
        void Update(Vehicle vehicle);
        void Delete(int id);
    }
}
