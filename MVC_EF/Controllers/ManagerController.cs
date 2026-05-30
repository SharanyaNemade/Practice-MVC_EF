using Microsoft.AspNetCore.Mvc;
using MVC_EF.Interface;
using MVC_EF.Models;

namespace MVC_EF.Controllers
{
    public class ManagerController : Controller
    {

        IManagerService service;


        public ManagerController(IManagerService service)
        {
            this.service = service;
        }



        // GET : Manager
        public IActionResult Index()
        {
            var managers = service.GetAllManagers();
            return View(managers);
        }

        // GET : Manager/Details/5
        public IActionResult Details(int id)
        {
            var manager = service.GetManagerById(id);

            if (manager == null)
            {
                return NotFound();
            }

            return View(manager);
        }

        // GET : Manager/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST : Manager/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Manager manager)
        {
            if (ModelState.IsValid)
            {
                service.AddManager(manager);
                return RedirectToAction(nameof(Index));
            }

            return View(manager);
        }

        // GET : Manager/Edit/5
        public IActionResult Edit(int id)
        {
            var manager = service.GetManagerById(id);

            if (manager == null)
            {
                return NotFound();
            }

            return View(manager);
        }

        // POST : Manager/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Manager manager)
        {
            if (ModelState.IsValid)
            {
                service.UpdateManager(manager);
                return RedirectToAction(nameof(Index));
            }

            return View(manager);
        }

        // GET : Manager/Delete/5
        public IActionResult Delete(int id)
        {
            var manager = service.GetManagerById(id);

            if (manager == null)
            {
                return NotFound();
            }

            return View(manager);
        }

        // POST : Manager/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            service.DeleteManager(id);

            return RedirectToAction(nameof(Index));
        }
    }
}
