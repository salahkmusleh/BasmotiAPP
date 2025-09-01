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
    public class MasterMenuController : Controller
    {
        public IRepository<MasterMenus> masterMenus { get; }

        public MasterMenuController(IRepository<MasterMenus> _masterMenus)
        {
            masterMenus = _masterMenus;
        }

   
        public ActionResult Index()
        {
            var data = masterMenus.View();
            return View(data);
        }
               
        public IActionResult ToggleStatus(int id)
        {
            try
            {
                masterMenus.Active(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

     
        public ActionResult Create()
        {

            return View();
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterMenus collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    collection.IsActive = true;
                    collection.CreateDate = DateTime.Now;
                    collection.CreateUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    masterMenus.Add(collection);
                    return RedirectToAction(nameof(Index));
                }

                return View(collection);
            }
            catch
            {
                return View(collection);
            }
        }

        
        public ActionResult Edit(int id)
        {
            var data = masterMenus.Find(id);
            return View(data);
        }

   
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterMenus collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    collection.IsActive = true;
                    collection.EditDate = DateTime.Now;
                    collection.EditUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    masterMenus.Update(id, collection);
                    return RedirectToAction(nameof(Index));
                }

                return View(collection);
            }
            catch
            {
                return View(collection);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                masterMenus.Delete(id, null);
            }
            catch
            {
              
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
