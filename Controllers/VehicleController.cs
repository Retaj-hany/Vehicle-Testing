using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VehicleSystem.Models;
using VehicleSystem.Repos.Interface;
using VehicleSystem.ViewModel;

namespace VehicleSystem.Controllers
{
    public class VehicleController : Controller
    {
        public readonly IVehicle _vehiclerepo;
        public readonly IUser _userrepo;

        public VehicleController(IVehicle vehiclerepo, IUser userrepo)
        {
            _vehiclerepo = vehiclerepo;
            _userrepo = userrepo;
        }


        // GET: VehicleController
        public ActionResult Index()
        {
            var k = _vehiclerepo.GetAll();
            return View(k);
        }

        // GET: VehicleController/Details/5
        public ActionResult Details(int id)
        {
            var s=  _vehiclerepo.GetById(id);
            return View(s);
        }

        // GET: VehicleController/Create
        public ActionResult Create()
        {
            var r = new VehicleVM()
            {
                userss = _userrepo.GetAll(),
            };
            return View(r);
        }

        // POST: VehicleController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VehicleVM vM)
        {
            var f = new Vehicle()
            {
                Brand = vM.Brand,
                Model = vM.Brand,
                PlateNumber = vM.PlateNumber,
                UserId = vM.UserId,
                Year = vM.Year,
                VehicleId = vM.VehicleId,

            };
            _vehiclerepo.Add(f);
            return RedirectToAction("Index");
            
        }

        // GET: VehicleController/Edit/5
        public ActionResult Edit(int id)
        {
            var s = _vehiclerepo.GetById(id);
            var d = new VehicleVM()
            {
                Brand = s.Brand,
                Model = s.Brand,
                PlateNumber = s.PlateNumber,
                userss = _userrepo.GetAll(),
                UserId = s.UserId,
                VehicleId = s.VehicleId,
                Year = s.Year,
            };
            return View(d);
        }

        // POST: VehicleController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(VehicleVM vM)
        {
            var l = new Vehicle()
            {
                Brand = vM.Brand,
                Year = vM.Year,
                VehicleId = vM.VehicleId,
                UserId = vM.UserId,
                Model = vM.Model,
                PlateNumber = vM.PlateNumber,

            };
            _vehiclerepo.Update(l);
            return RedirectToAction("Index");   
        }

        // GET: VehicleController/Delete/5
        public ActionResult Delete(int id)
        {
           _vehiclerepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
