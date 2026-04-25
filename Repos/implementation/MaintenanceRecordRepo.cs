using Microsoft.CodeAnalysis.Elfie.Serialization;
using Microsoft.EntityFrameworkCore;
using VehicleSystem.Data;
using VehicleSystem.Models;
using VehicleSystem.Repos.Interface;

namespace VehicleSystem.Repos.implementation
{
    public class MaintenanceRecordRepo : IMaintenanceRecord
    {
        public readonly VehicleContext context;
        public MaintenanceRecordRepo(VehicleContext context)
        {
            this.context = context;
        }
        public void Add(MainteanceRecord mainteance)
        {
            context.MainteanceRecords.Add(mainteance);  
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            var d = context.MainteanceRecords.Find(id);
            if(d != null)
            {
                context.MainteanceRecords.Remove(d);
                context.SaveChanges();
            }
        }

        public List<MainteanceRecord> GetAll()
        {
            return context.MainteanceRecords
                .Include(x=>x.Vehicle)
                .Include(v=>v.MaintenanceType).ToList();
        }

        public MainteanceRecord GetById(int id)
        {
            return context.MainteanceRecords
                .Include(x => x.Vehicle)
                .Include(d => d.MaintenanceType)
                .FirstOrDefault(j => j.MaintenanceTypeId == id);
        }

        public void Update(MainteanceRecord mainteance)
        {
            context.MainteanceRecords.Update(mainteance);
            context.SaveChanges();
        }
    }
}
