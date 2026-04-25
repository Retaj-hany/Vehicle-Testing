using VehicleSystem.Models;

namespace VehicleSystem.Repos.Interface
{
    public interface IMaintenanceRecord
    {
        List<MainteanceRecord> GetAll();
        MainteanceRecord GetById(int id);
        void Add(MainteanceRecord mainteance);
        void Update(MainteanceRecord mainteance);
        void Delete(int id);
    }
}
