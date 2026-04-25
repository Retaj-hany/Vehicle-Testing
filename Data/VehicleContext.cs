using Microsoft.EntityFrameworkCore;
using VehicleSystem.Models;

namespace VehicleSystem.Data
{
    public class VehicleContext : DbContext
    {
       public VehicleContext(DbContextOptions<VehicleContext> options) : base(options) { }

        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<MainteanceRecord> MainteanceRecords { get; set; }
        public DbSet<MaintenanceType> maintenanceTypes  { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vehicle>()
                 .HasOne(x => x.User)
                 .WithMany(e => e.Vehicles)
                 .HasForeignKey(e => e.UserId)
                 .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MainteanceRecord>()
                .HasOne(s=>s.Vehicle)
                .WithMany(d=>d.MaintenanceRecords)
                .HasForeignKey(h=>h.VehicleId)
                .OnDelete(DeleteBehavior.NoAction);

        }  
    }
}
