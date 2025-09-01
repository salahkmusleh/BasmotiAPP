using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Areas.Admin.ViewModels;
using Restaurant.Models;
using Restaurant.Models.Repositories;
using System.Security.Claims;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace Restaurant.Areas.Admin.Controllers
{
        [Authorize]
        [Area("Admin")]
    public class MasterservicesController : Controller
    {
        private readonly IRepository<MasterServices> masterServices;

        public IHostingEnvironment Host { get; }

        // GET: MasterservicesController
        public MasterservicesController(IRepository<MasterServices> _masterServices , IHostingEnvironment host)
        {
            masterServices=_masterServices;
            Host=host;
        }
        public ActionResult Index()
        {
            var data = masterServices.View();
            return View(data);
        }

        // GET: MasterservicesController/Details/5
        public IActionResult ToggleStatus(int id)
        {
            try
            {

                masterServices.Active(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: MasterservicesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MasterservicesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterservicesModel collection)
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

                var data = new MasterServices
                {
                    MasterServicesDesc = collection.MasterServicesDesc,
                    MasterServicesId = collection.MasterServicesId,
                    MasterServicesImage = SaveImage(collection.File),
                   MasterServicesTitle = collection.MasterServicesTitle,
                };
                masterServices.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterservicesController/Edit/5
        public ActionResult Edit(int id)
        {
            var data = masterServices.Find(id);
            return View(data);
        }

        // POST: MasterservicesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterservicesModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {

                    return View();
                }

                collection.IsActive = true;
                collection.EditDate = DateTime.Now;
                collection.EditUser = User.FindFirst(ClaimTypes.NameIdentifier).Value;

                var data = new MasterServices
                {
                    MasterServicesDesc = collection.MasterServicesDesc,
                    MasterServicesId = collection.MasterServicesId,
                    MasterServicesImage = SaveImage(collection.File),
                    MasterServicesTitle = collection.MasterServicesTitle,
                };
                masterServices.Update(id , data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterservicesController/Delete/5
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                masterServices.Delete(id, null);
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
