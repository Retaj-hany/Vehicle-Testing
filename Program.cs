using Microsoft.EntityFrameworkCore;
using VehicleSystem.Data;
using VehicleSystem.Repos.implementation;
using VehicleSystem.Repos.Interface;

namespace VehicleSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<VehicleContext>(x => x.UseSqlServer(builder.Configuration.GetConnectionString("Conn")));
            builder.Services.AddScoped<IUser, UserRepo>();
            builder.Services.AddScoped<IVehicle , VehicleRepo>();
            builder.Services.AddScoped<IMaintenanceRecord, MaintenanceRecordRepo>();
            builder.Services.AddScoped<IMaintenanceType , MaintenanceTypeRepo>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
