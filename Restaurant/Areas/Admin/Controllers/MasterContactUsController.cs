using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Models.Repositories;
using Restaurant.Models;
using System.Security.Claims;
using NuGet.Protocol;

namespace Restaurant.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class MasterContactUsController : Controller
    {
        private readonly IRepository<MasterContactUs> masterContactUs;

        public MasterContactUsController(IRepository<MasterContactUs> _masterContactUs)
        {
            masterContactUs = _masterContactUs;
        }
        public ActionResult Index()
        {
            var data = masterContactUs.View();
            return View(data);
        }

        // GET: MasterContactUsController/Details/5
        public IActionResult ToggleStatus(int id)
        {
            try
            {
                masterContactUs.Active(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }
        // GET: MasterContactUsController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MasterContactUsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterContactUs collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    collection.IsActive = true;
                    collection.CreateDate = DateTime.Now;
                    collection.CreateUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    masterContactUs.Add(collection);
                    return RedirectToAction(nameof(Index));
                }
                return View(collection);
            }
            catch
            {
                return View(collection);
            }
        }

        // GET: MasterContactUsController/Edit/5
        public ActionResult Edit(int id)
        {
            var data = masterContactUs.Find(id);
            return View(data);
        }

        // POST: MasterContactUsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterContactUs collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    collection.IsActive = true;
                    collection.EditDate = DateTime.Now;
                    collection.EditUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    masterContactUs.Update(id,collection);
                    return RedirectToAction(nameof(Index));
                }
                return View(collection);
            }
            catch
            {
                return View(collection);
            }
        }

        // GET: MasterContactUsController/Delete/5
    
        // POST: MasterContactUsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                masterContactUs.Delete(id, null);
            }
            catch
            {

            }

            return RedirectToAction(nameof(Index));
        }
    }
}
