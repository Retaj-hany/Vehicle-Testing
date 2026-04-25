using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VehicleSystem.Models;
using VehicleSystem.Repos.Interface;

namespace VehicleSystem.Controllers
{
    public class UserControlller : Controller
    {
        public readonly IUser _userrepo;
        public UserControlller(IUser userrepo)
        {
            _userrepo = userrepo;
        }

        // GET: UserControlller
        public ActionResult Index(string ?Name)
        {
            var s = _userrepo.GetAll();
            if (!string.IsNullOrEmpty(Name))
            {
                s = _userrepo.GetUser(Name);
            }
            return View(s);
        }

        // GET: UserControlller/Details/5
        public ActionResult Details(int id)
        {
            var s = _userrepo.GetById(id);
            return View(s);
        }

        // GET: UserControlller/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserControlller/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User user)
        {
            _userrepo.Add(user);
            return RedirectToAction("Index");
        }

        // GET: UserControlller/Edit/5
        public ActionResult Edit(int id)
        {
            var d = _userrepo.GetById(id);
            return View(d);
        }

        // POST: UserControlller/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(User user)
        {
            _userrepo.Update(user);
            return RedirectToAction("Index");
        }

        // GET: UserControlller/Delete/5
        public ActionResult Delete(int id)
        {
            _userrepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
