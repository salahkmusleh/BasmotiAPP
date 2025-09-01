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
    public class masterCategorymenuController : Controller
    {
        public IRepository<MasterCategoryMenus> masterCategoryMenus { get; }

        public masterCategorymenuController(IRepository<MasterCategoryMenus> _masterCategoryMenus)
        {
           masterCategoryMenus=_masterCategoryMenus;
        }
        public ActionResult Index()
        {
            var data = masterCategoryMenus.View();
            return View(data);
        }

        // GET: masterCategorymenuController/Details/5
        public IActionResult ToggleStatus(int id)
        {
            try
            {
                masterCategoryMenus.Active(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: masterCategorymenuController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: masterCategorymenuController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterCategoryMenus collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    collection.IsActive = true; 
                    collection.CreateDate = DateTime.Now;   
                    collection.CreateUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    masterCategoryMenus.Add(collection);
                    return RedirectToAction(nameof(Index));
                }
                return View(collection);
            }
            catch
            {
                return View(collection);
            }
        }

        // GET: masterCategorymenuController/Edit/5
        public ActionResult Edit(int id)
        {
            var data = masterCategoryMenus.Find(id);
            return View(data);
        }

        // POST: masterCategorymenuController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterCategoryMenus collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    collection.IsActive =true;
                    collection.EditDate = DateTime.Now;
                    collection.EditUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    masterCategoryMenus.Update(id,collection);
                    return RedirectToAction(nameof(Index));
                }
                return View(collection);
            }
            catch
            {
                return View(collection);
            }
        }

        // GET: masterCategorymenuController/Delete/5


        // POST: masterCategorymenuController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                masterCategoryMenus.Delete(id, null);
            }
            catch
            {
                return View();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
