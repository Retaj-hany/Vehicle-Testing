using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VehicleSystem.Models;
using VehicleSystem.Repos.Interface;

namespace VehicleSystem.Controllers
{
    public class MaintenanceTypeController : Controller
    {
        public readonly IMaintenanceType _maintenanceTyperepo;
        public MaintenanceTypeController(IMaintenanceType maintenanceType)
        {
            this._maintenanceTyperepo = maintenanceType;
        }

        // GET: MaintenanceTypeController
        public ActionResult Index()
        {
            var s = _maintenanceTyperepo.GetAll();
            return View(s);
        }

        // GET: MaintenanceTypeController/Details/5
        public ActionResult Details(int id)
        {
            var f = _maintenanceTyperepo.GetById(id);   
            return View(f);
        }

        // GET: MaintenanceTypeController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MaintenanceTypeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MaintenanceType maintenanceType)
        {
            _maintenanceTyperepo.Add(maintenanceType);
            return RedirectToAction("Index");
        }

        // GET: MaintenanceTypeController/Edit/5
        public ActionResult Edit(int id)
        {
            var s = _maintenanceTyperepo.GetById(id);
            return View(s);
        }

        // POST: MaintenanceTypeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MaintenanceType maintenanceType)
        {
            _maintenanceTyperepo.Update(maintenanceType);
            return RedirectToAction("Index");
          
        }

        // GET: MaintenanceTypeController/Delete/5
        public ActionResult Delete(int id)
        {
            _maintenanceTyperepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
