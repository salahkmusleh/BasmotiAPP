using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Models;
using Restaurant.Models.Repositories;
using System.Security.Claims;

namespace Restaurant.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class MasterWorkingHoursController : Controller
    {
        private readonly IRepository<MasterWorkingHours> masterWorkingHours;

        public MasterWorkingHoursController(IRepository<MasterWorkingHours> _masterWorkingHours)
        {
            masterWorkingHours=_masterWorkingHours;
        }
        public ActionResult Index()
        {
           var data =  masterWorkingHours.View();
            return View(data);
        }

        // GET: MasterWorkingHoursController/Details/5
        public IActionResult ToggleStatus(int id)
        {
            try
            {

                masterWorkingHours.Active(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }
        // GET: MasterWorkingHoursController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MasterWorkingHoursController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterWorkingHours collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    collection.IsActive = true;
                    collection.CreateDate = DateTime.Now;
                    collection.CreateUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    masterWorkingHours.Add(collection);
                    return RedirectToAction(nameof(Index));
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterWorkingHoursController/Edit/5
        public ActionResult Edit(int id)
        {
            var data = masterWorkingHours.Find(id);
            return View(data);
        }

        // POST: MasterWorkingHoursController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterWorkingHours collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    collection.IsActive = true;
                    collection.CreateDate = DateTime.Now;
                    collection.CreateUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    masterWorkingHours.Update(id,collection);
                    return RedirectToAction(nameof(Index));
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterWorkingHoursController/Delete/5
      
        // POST: MasterWorkingHoursController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                masterWorkingHours.Delete(id, null);
            }
            catch
            {

            }

            return RedirectToAction(nameof(Index));
        }
    }
}
