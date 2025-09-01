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
    public class MasterPartnerController : Controller
    {
        public IRepository<MasterPartners> masterPartners { get; }
        public IHostingEnvironment Host { get; }

        public MasterPartnerController(IRepository<MasterPartners> _masterPartners , IHostingEnvironment host)
        {
            masterPartners=_masterPartners;
            Host=host;
        }
        public ActionResult Index()
        {
            var data = masterPartners.View();
            return View(data);
        }

        // GET: MasterPartnerController/Details/5
        public IActionResult ToggleStatus(int id)
        {
            try
            {

                masterPartners.Active(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: MasterPartnerController/Create
        public ActionResult Create()
        {

            return View();
        }

        // POST: MasterPartnerController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterPartnersModel collection)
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

                var data = new MasterPartners
                {
                    MasterPartnersId = collection.MasterPartnersId,
                    MasterPartnersLogoImageUrl = SaveImage(collection.File),
                    MasterPartnersName = collection.MasterPartnersName,
                    MasterPartnersWebsiteUrl = collection.MasterPartnersWebsiteUrl,
                };
                masterPartners.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterPartnerController/Edit/5
        public ActionResult Edit(int id)
        {
            var data = masterPartners.Find(id);
            return View(data);
        }

        // POST: MasterPartnerController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterPartnersModel collection)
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

                var data = new MasterPartners
                {
                    MasterPartnersId = collection.MasterPartnersId,
                    MasterPartnersLogoImageUrl = SaveImage(collection.File),
                    MasterPartnersName = collection.MasterPartnersName,
                    MasterPartnersWebsiteUrl = collection.MasterPartnersWebsiteUrl,
                };
                masterPartners.Update(id,data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

       
        // POST: MasterPartnerController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                masterPartners.Delete(id, null);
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
