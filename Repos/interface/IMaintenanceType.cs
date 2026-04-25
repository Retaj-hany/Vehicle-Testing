using VehicleSystem.Models;

namespace VehicleSystem.Repos.Interface
{
    public interface IMaintenanceType
    {
        List<MaintenanceType> GetAll();
        MaintenanceType GetById(int id);
        void Add(MaintenanceType  maintenanceType);
        void Update(MaintenanceType maintenanceType);
        void Delete(int id);
    }
}
