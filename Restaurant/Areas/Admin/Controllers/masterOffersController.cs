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
    public class masterOffersController : Controller
    {
        private readonly IRepository<MasterOffers> masterOffers;

        public IHostingEnvironment Host { get; }

        public masterOffersController(IRepository<MasterOffers> _masterOffers , IHostingEnvironment host)
        {
            masterOffers=_masterOffers;
            Host=host;
        }
        // GET: masterOffersController
        public ActionResult Index()
        {
            var data = masterOffers.View();
            return View(data);
        }

        // GET: masterOffersController/Details/5
        public IActionResult ToggleStatus(int id)
        {
            try
            {

                masterOffers.Active(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: masterOffersController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: masterOffersController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterOfferModel collection )
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        Console.WriteLine(error.ErrorMessage); 
                    }
                    return View();
                }
                collection.IsActive= true;
                collection.CreateDate = DateTime.Now;
                collection.CreateUser = User.FindFirst(ClaimTypes.NameIdentifier).Value;

                var data = new MasterOffers
                {
                    MasterOffersId = collection.MasterOffersId,
                    MasterOffersBreef = collection.MasterOffersBreef,
                    MasterOffersDesc = collection.MasterOffersDesc,
                    MasterOffersImageUrl = SaveImage(collection.File),
                   MasterOffersTitle = collection.MasterOffersTitle,
                };
                masterOffers.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: masterOffersController/Edit/5
        public ActionResult Edit(int id)
        {
            var data = masterOffers.Find(id);
            return View(data);
        }

        // POST: masterOffersController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterOfferModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.ListMasterCategoryMenus = masterOffers.View();
                    return View();
                }
                collection.IsActive= true;
                collection.CreateDate = DateTime.Now;
                collection.CreateUser = User.FindFirst(ClaimTypes.NameIdentifier).Value;

                var data = new MasterOffers
                {
                    MasterOffersId = collection.MasterOffersId,
                    MasterOffersBreef = collection.MasterOffersBreef,
                    MasterOffersDesc = collection.MasterOffersDesc,
                    MasterOffersImageUrl = SaveImage(collection.File),
                    MasterOffersTitle = collection.MasterOffersTitle,
                };
                masterOffers.Update(id,data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: masterOffersController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: masterOffersController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
       
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                masterOffers.Delete(id, null);
            }
            catch
            {

            }

            return RedirectToAction(nameof(Index));
        }

        string SaveImage(IFormFile File)
        {
            string ImageName = "";
            if (File != null)
            {
                string ImagePath = Path.Combine(Host.WebRootPath, "Admin/Images");
                FileInfo f1 = new FileInfo(File.FileName);


                ImageName = "Image" + Guid.NewGuid().ToString() + f1.Extension;

                string FullPath = Path.Combine(ImagePath, ImageName);

                File.CopyTo(new FileStream(FullPath, FileMode.Create));
            }
            return ImageName;
        }
    }
}
