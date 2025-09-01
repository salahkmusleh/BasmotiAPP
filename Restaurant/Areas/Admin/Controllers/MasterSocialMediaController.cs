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
    public class MasterSocialMediaController : Controller
    {
        private readonly IRepository<MasterSocialMedia> masterSocialMedia;

        public IHostingEnvironment Host { get; }

        public MasterSocialMediaController(IHostingEnvironment host , IRepository<MasterSocialMedia> _masterSocialMedia)
        {
            Host=host;
            masterSocialMedia=_masterSocialMedia;
        }
        public ActionResult Index()
        {
           var data = masterSocialMedia.View();
            return View(data);
        }

        // GET: MasterSocialMediaController/Details/5
        public IActionResult ToggleStatus(int id)
        {
            try
            {

                masterSocialMedia.Active(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: MasterSocialMediaController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MasterSocialMediaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterSocialMediaModel collection)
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

                var data = new MasterSocialMedia
                {
                    MasterSocialMediaId = collection.MasterSocialMediaId,
                    MasterSocialMediaImageUrl = SaveImage(collection.File),
                    MasterSocialMediaUrl = collection.MasterSocialMediaUrl,
                };
                masterSocialMedia.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterSocialMediaController/Edit/5
        public ActionResult Edit(int id)
        {
            var data = masterSocialMedia.Find(id);
            return View(data);
        }

        // POST: MasterSocialMediaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterSocialMediaModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {

                    return View();
                }

                collection.IsActive = true;
                collection.EditDate = DateTime.Now;
                collection.EditUser= User.FindFirst(ClaimTypes.NameIdentifier).Value;

                var data = new MasterSocialMedia
                {
                    MasterSocialMediaId = collection.MasterSocialMediaId,
                    MasterSocialMediaImageUrl = SaveImage(collection.File),
                    MasterSocialMediaUrl = collection.MasterSocialMediaUrl,
                };
                masterSocialMedia.Update(id,data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterSocialMediaController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: MasterSocialMediaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                masterSocialMedia.Delete(id, null);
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
