using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol;
using Restaurant.Areas.Admin.ViewModels;
using Restaurant.Models;
using Restaurant.Models.Repositories;
using System.Security.Claims;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace Restaurant.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class masterSlidersController : Controller
    {
        private readonly IRepository<MasterSliders> masterSliders;

        public IHostingEnvironment Host { get; }

        public masterSlidersController(IHostingEnvironment host , IRepository<MasterSliders> _masterSliders)
        {
            Host=host;
            masterSliders=_masterSliders;
        }
        public ActionResult Index()
        {
            var data = masterSliders.View();
            return View(data);
        }

        // GET: masterSlidersController/Details/5
        public IActionResult ToggleStatus(int id)
        {
            try
            {

                masterSliders.Active(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: masterSlidersController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: masterSlidersController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterSlidersModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {

                    return View();
                }

                collection.IsActive = true;
                collection.CreateDate = DateTime.Now;
                collection.CreateUser = User.FindFirst(ClaimTypes.NameIdentifier).Value;

                var data = new MasterSliders
                {
                   MasterSlidersBreef = collection.MasterSlidersBreef,
                   MasterSlidersDesc = collection.MasterSlidersDesc,
                   MasterSlidersId = collection.MasterSlidersId,
                   MasterSlidersImageUrl = SaveImage(collection.File),
                   MasterSlidersTitle = collection.MasterSlidersTitle,
                   
                };
                masterSliders.Add (data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: masterSlidersController/Edit/5
        public ActionResult Edit(int id)
        {
            var data = masterSliders.Find(id);
            return View(data);
        }

        // POST: masterSlidersController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterSlidersModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {

                    return View();
                }

                collection.IsActive = true;
                collection.CreateDate = DateTime.Now;
                collection.CreateUser = User.FindFirst(ClaimTypes.NameIdentifier).Value;

                var data = new MasterSliders
                {
                    MasterSlidersBreef = collection.MasterSlidersBreef,
                    MasterSlidersDesc = collection.MasterSlidersDesc,
                    MasterSlidersId = collection.MasterSlidersId,
                    MasterSlidersImageUrl = SaveImage(collection.File),
                    MasterSlidersTitle = collection.MasterSlidersTitle,

                };
                masterSliders.Update(id,data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: masterSlidersController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: masterSlidersController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                masterSliders.Delete(id, null);
            }
            catch
            {

            }

            return RedirectToAction(nameof(Index));
        }

        string SaveImage(IFormFile uploadedFile)
        {
            string imageName = "";
            if (uploadedFile != null)
            {
                string imagePath = Path.Combine(Host.WebRootPath, "Admin/Images");
                FileInfo f1 = new FileInfo(uploadedFile.FileName);

                imageName = "Image_" + Guid.NewGuid().ToString() + f1.Extension;
                string fullPath = Path.Combine(imagePath, imageName);


                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    uploadedFile.CopyTo(stream);
                }
            }
            return imageName;
        }
    }
}
