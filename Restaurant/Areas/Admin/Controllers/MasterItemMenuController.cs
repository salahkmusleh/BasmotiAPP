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
    public class MasterItemMenuController : Controller
    {
        private readonly IRepository<MasterItemMenus> masterItemMenus;
        private readonly IRepository<MasterCategoryMenus> masterCategoryMenus;

        public IHostingEnvironment Host { get; }

        public MasterItemMenuController(IRepository<MasterItemMenus> _masterItemMenus , IHostingEnvironment host , IRepository<MasterCategoryMenus> _masterCategoryMenus)
        {
            masterItemMenus=_masterItemMenus;
            Host=host;
            masterCategoryMenus=_masterCategoryMenus;
        }
        // GET: MasterItemMenuController
        public ActionResult Index()
        {
            var data = masterItemMenus.View();
            return View(data);
        }

        // GET: MasterItemMenuController/Details/5
        public IActionResult ToggleStatus(int id)
        {
            try
            {
                masterItemMenus.Active(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: MasterItemMenuController/Create
        public ActionResult Create()
        {
            ViewBag.ListMasterCategoryMenus = masterCategoryMenus.View();
            return View();
        }
   
        // POST: MasterItemMenuController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MasterItemMenuModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.ListMasterCategoryMenus = masterCategoryMenus.View();
                    return View();
                }
                collection.IsActive= true;
                collection.CreateDate = DateTime.Now;
                collection.CreateUser = User.FindFirst(ClaimTypes.NameIdentifier).Value;
               
                var data = new MasterItemMenus
                {
                    MasterItemMenusId = collection.MasterItemMenusId,
                    MasterCategoryMenuId = collection.MasterCategoryMenuId,
                    MasterItemMenuTitle = collection.MasterItemMenuTitle,
                    MasterItemMenuBreef = collection.MasterItemMenuBreef,
                    MasterItemMenuDesc = collection.MasterItemMenuDesc,
                    MasterItemMenuPrice = collection.MasterItemMenuPrice,
                    MasterItemMenuImageUrl = SaveImage(collection.File),
                    MasterItemMenuDate = collection.MasterItemMenuDate,
                    IsActive = collection.IsActive,
                    CreateDate = collection.CreateDate,
                    CreateUser = collection.CreateUser
                };
                masterItemMenus.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: MasterItemMenuController/Edit/5
        public ActionResult Edit(int id)
        {
            var item = masterItemMenus.Find(id); 

            ViewBag.ListMasterCategoryMenus = masterCategoryMenus.View();

            return View(item); 
        }


        // POST: MasterItemMenuController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MasterItemMenuModel collection)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ListMasterCategoryMenus = masterCategoryMenus.View();
                return View();
            }

            try
            {
                collection.IsActive = true;
                collection.EditDate = DateTime.Now;
                collection.EditUser = User.FindFirst(ClaimTypes.NameIdentifier).Value;

                var data = new MasterItemMenus
                {
                    MasterItemMenusId = collection.MasterItemMenusId,
                    MasterCategoryMenuId = collection.MasterCategoryMenuId,
                    MasterItemMenuTitle = collection.MasterItemMenuTitle,
                    MasterItemMenuBreef = collection.MasterItemMenuBreef,
                    MasterItemMenuDesc = collection.MasterItemMenuDesc,
                    MasterItemMenuPrice = collection.MasterItemMenuPrice,
                    MasterItemMenuImageUrl = SaveImage(collection.File),
                    MasterItemMenuDate = collection.MasterItemMenuDate,
                    IsActive = collection.IsActive,
                    CreateDate = collection.CreateDate,
                    CreateUser = collection.CreateUser
                };

                masterItemMenus.Update(id,data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }


        // GET: MasterItemMenuController/Delete/5
      

        // POST: MasterItemMenuController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                masterItemMenus.Delete(id, null);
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
