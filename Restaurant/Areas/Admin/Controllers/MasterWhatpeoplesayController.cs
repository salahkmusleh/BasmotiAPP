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
    public class MasterWhatpeoplesayController : Controller
    {
        private readonly IRepository<MasterWhatPeopleSay> masterWhatPeopleSay;

        public IHostingEnvironment Host { get; }

        public MasterWhatpeoplesayController(IRepository<MasterWhatPeopleSay> _masterWhatPeopleSay, IHostingEnvironment host)
        {
            masterWhatPeopleSay = _masterWhatPeopleSay;
            Host = host;
        }
        public ActionResult Index()
        {
            var data = masterWhatPeopleSay.View();
            return View(data);
        }

        // GET: MasterWhatpeoplesayController/Details/5
        public IActionResult ToggleStatus(int id)
        {
            try
            {

                masterWhatPeopleSay.Active(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }
        // GET: MasterWhatpeoplesayController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MasterWhatpeoplesayController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterWhatpeoplesayModel collection)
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

                    var data = new MasterWhatPeopleSay
                    {
                        MasterWhatPeopleSayId = collection.MasterWhatPeopleSayId,
                        MasterWhatPeopleSayBreef = collection.MasterWhatPeopleSayBreef,
                        MasterWhatPeopleSayDescription = collection.MasterWhatPeopleSayDescription,
                        MasterWhatPeopleSayTitle = collection.MasterWhatPeopleSayTitle,
                        CustomerName = collection.CustomerName,
                        CustomerImageUrl = SaveImage(collection.File),
                    };
                    masterWhatPeopleSay.Add(data);
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    return View();
                }
            }
            
            

        // GET: MasterWhatpeoplesayController/Edit/5
        public ActionResult Edit(int id)
        {
            var data = masterWhatPeopleSay.Find(id);
            return View(data);
        }

        // POST: MasterWhatpeoplesayController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterWhatpeoplesayModel collection)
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

                var data = new MasterWhatPeopleSay
                {
                    MasterWhatPeopleSayId = collection.MasterWhatPeopleSayId,
                    MasterWhatPeopleSayBreef = collection.MasterWhatPeopleSayBreef,
                    MasterWhatPeopleSayDescription = collection.MasterWhatPeopleSayDescription,
                    MasterWhatPeopleSayTitle = collection.MasterWhatPeopleSayTitle,
                    CustomerName = collection.CustomerName,
                    CustomerImageUrl =SaveImage(collection.File),
                };
                masterWhatPeopleSay.Update(id,data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterWhatpeoplesayController/Delete/5
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                masterWhatPeopleSay.Delete(id, null);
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
