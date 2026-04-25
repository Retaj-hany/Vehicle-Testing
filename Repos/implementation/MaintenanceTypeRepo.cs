using Microsoft.EntityFrameworkCore;
using VehicleSystem.Data;
using VehicleSystem.Models;
using VehicleSystem.Repos.Interface;

namespace VehicleSystem.Repos.implementation
{
    public class MaintenanceTypeRepo : IMaintenanceType
    {
        public readonly VehicleContext Context;
        public MaintenanceTypeRepo(VehicleContext context)
        {
            this.Context = context;
        }
        public void Add(MaintenanceType maintenanceType)
        {
             Context.maintenanceTypes.Add(maintenanceType);
             Context.SaveChanges();
        }

        public void Delete(int id)
        {
            var f = Context.maintenanceTypes.Find(id);
            if (f != null)
            {
                Context.maintenanceTypes.Remove(f);
                Context.SaveChanges();
            }
        }

        public List<MaintenanceType> GetAll()
        {
           return Context.maintenanceTypes.ToList();
        }

        public MaintenanceType GetById(int id)
        {
            return Context.maintenanceTypes.Find(id);
        }

        public void Update(MaintenanceType maintenanceType)
        {
            Context.maintenanceTypes.Update(maintenanceType);
            Context.SaveChanges();
        }
    }
}
