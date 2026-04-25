using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VehicleSystem.Models;
using VehicleSystem.Repos.Interface;
using VehicleSystem.ViewModel;

namespace VehicleSystem.Controllers
{
    public class MaintenanceRecordController : Controller
    {
        public readonly IMaintenanceRecord _mainrecordrepo;
        public readonly IVehicle _vehiclerepo;
        public readonly IMaintenanceType _maintenancetype;

        public MaintenanceRecordController(IMaintenanceRecord mainrecordrepo, IVehicle vehiclerepo, IMaintenanceType maintenancetype)
        {
            _mainrecordrepo = mainrecordrepo;
            _vehiclerepo = vehiclerepo;
            _maintenancetype = maintenancetype;
        }


        // GET: MaintenanceRecordController
        public ActionResult Index()
        {
            var s = _mainrecordrepo.GetAll();
            return View(s);
        }

        // GET: MaintenanceRecordController/Details/5
        public ActionResult Details(int id)
        {
            var f = _mainrecordrepo.GetById(id);
            return View(f);
        }

        // GET: MaintenanceRecordController/Create
        public ActionResult Create()
        {
            var g = new MainenanceRecordVM()
            {
                maintenanceTypess = _maintenancetype.GetAll(),
                 vehicless = _vehiclerepo.GetAll(),
            };
            return View(g);
        }

        // POST: MaintenanceRecordController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MainenanceRecordVM vM)
        {
            var s = new MainteanceRecord()
            {
                CurrentKm = vM.CurrentKm,
                MainteanceRecordId = vM.MainteanceRecordId,
                MaintenanceTypeId = vM.MaintenanceTypeId,
                Notes = vM.Notes,
                ServiceDate = vM.ServiceDate,
                VehicleId = vM.VehicleId,
            };
            _mainrecordrepo.Add(s);
            return RedirectToAction("Index");
        }

        // GET: MaintenanceRecordController/Edit/5
        public ActionResult Edit(int id)
        {
            var h = _mainrecordrepo.GetById(id);
            var s = new MainenanceRecordVM()
            {
                CurrentKm = h.CurrentKm,
                MainteanceRecordId = h.MainteanceRecordId,
                VehicleId = h.VehicleId,
                MaintenanceTypeId = h.MaintenanceTypeId,
                ServiceDate = h.ServiceDate,
                Notes = h.Notes,
                maintenanceTypess = _maintenancetype.GetAll(),
                vehicless = _vehiclerepo.GetAll(),
            };
            return View(s);
        }

        // POST: MaintenanceRecordController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MainenanceRecordVM vM)
        {
            var s = new MainteanceRecord()
            {
                Notes = vM.Notes,
                CurrentKm = vM.CurrentKm,
                MainteanceRecordId = vM.MainteanceRecordId,
                MaintenanceTypeId = vM.MainteanceRecordId,
                ServiceDate = vM.ServiceDate,
                VehicleId = vM.VehicleId,
            };
            _mainrecordrepo.Update(s);
            return RedirectToAction("Index");
        }

        // GET: MaintenanceRecordController/Delete/5
        public ActionResult Delete(int id)
        {
            _mainrecordrepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
