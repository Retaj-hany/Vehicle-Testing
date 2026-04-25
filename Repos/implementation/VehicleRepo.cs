using Microsoft.EntityFrameworkCore;
using VehicleSystem.Data;
using VehicleSystem.Models;
using VehicleSystem.Repos.Interface;

namespace VehicleSystem.Repos.implementation
{
    public class VehicleRepo : IVehicle
    {
        public readonly VehicleContext context;
        public VehicleRepo(VehicleContext context)
        {
            this.context = context;
        }
        public void Add(Vehicle vehicle)
        {
            context.Vehicles.Add(vehicle);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            var s = context.Vehicles.Find(id);
            if(s!= null)
            {
                context.Vehicles.Remove(s); 
                context.SaveChanges();
            }
        }

        public List<Vehicle> GetAll()
        {
            return context.Vehicles.Include(c=>c.User).ToList();
        }

        public Vehicle GetById(int id)
        {
            return context.Vehicles
                .Include(x => x.User)
                .FirstOrDefault(q => q.VehicleId == id);
        }

        public void Update(Vehicle vehicle)
        {
           context.Vehicles.Update(vehicle);
            context.SaveChanges();  
        }
    }
}
