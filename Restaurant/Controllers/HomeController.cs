using Microsoft.AspNetCore.Mvc;
using Restaurant.Models.Repositories;
using Restaurant.Models;
using Restaurant.ViewModels;
using NuGet.Protocol.Core.Types;

namespace Restaurant.Controllers
{
    public class HomeController : Controller
    {
        public IRepository<MasterMenus> MasterMenuesRepo { get; }
        public IRepository<MasterSliders> MasterSlidersRepo { get; }
        public IRepository<SystemSettings> SystemSettingsRepo { get; }
        public IRepository<MasterItemMenus> MasterItemMenusRepo { get; }
        public IRepository<TransactionBookTables> TransactionBookTablesRepo { get; }
        public IRepository<MasterWhatPeopleSay> MasterWhatPeopleSayRepo { get; }
        public IRepository<MasterOffers> MasterOffersRepo { get; }
        public IRepository<MasterPartners> MasterPartnersRepo { get; }
        public IRepository<MasterSocialMedia> MasterSocialMediaRepo { get; }
        public IRepository<MasterContactUs> MasterContactUsRepo { get; }
        public IRepository<MasterWorkingHours> MasterWorkingHoursRepo { get; }
        public IRepository<TransactionNewsletters> TransactionNewslettersRepo { get; }
        public IRepository<TransactionContactUs> TransactionContactUsRepo { get; }
        public IRepository<MasterServices> MasterServicesRepo { get; }
        public IRepository<MasterCategoryMenus> MasterCategoryMenusRepo { get; }

        public HomeController(IRepository<MasterMenus> _MasterMenuesRepo, IRepository<MasterSliders> _MasterSlidersRepo,
            IRepository<SystemSettings> _SystemSettingsRepo, IRepository<MasterItemMenus> _MasterItemMenusRepo,
            IRepository<TransactionBookTables> _TransactionBookTablesRepo, IRepository<MasterWhatPeopleSay> _MasterWhatPeopleSayRepo,
            IRepository<MasterOffers> _MasterOffersRepo, IRepository<MasterPartners> _MasterPartnersRepo, IRepository<MasterSocialMedia> _MasterSocialMediaRepo,
            IRepository<MasterContactUs> _MasterContactUsRepo, IRepository<MasterWorkingHours> _MasterWorkingHoursRepo,
            IRepository<TransactionNewsletters> _TransactionNewslettersRepo, IRepository<TransactionContactUs> _TransactionContactUsRepo,
            IRepository<MasterServices> _MasterServicesRepo, IRepository<MasterCategoryMenus> _MasterCategoryMenusRepo)
        {
            MasterMenuesRepo = _MasterMenuesRepo;
            MasterSlidersRepo = _MasterSlidersRepo;
            SystemSettingsRepo = _SystemSettingsRepo;
            MasterItemMenusRepo = _MasterItemMenusRepo;
            TransactionBookTablesRepo = _TransactionBookTablesRepo;
            MasterWhatPeopleSayRepo = _MasterWhatPeopleSayRepo;
            MasterOffersRepo = _MasterOffersRepo;
            MasterPartnersRepo = _MasterPartnersRepo;
            MasterSocialMediaRepo = _MasterSocialMediaRepo;
            MasterContactUsRepo = _MasterContactUsRepo;
            MasterWorkingHoursRepo = _MasterWorkingHoursRepo;
            TransactionNewslettersRepo = _TransactionNewslettersRepo;
            TransactionContactUsRepo = _TransactionContactUsRepo;
            MasterServicesRepo = _MasterServicesRepo;
            MasterCategoryMenusRepo = _MasterCategoryMenusRepo;
        }


        public IActionResult Index()
        {
            var model = new HomeViewModel
            {
                ListMasterMenus = MasterMenuesRepo.ViewClient(),
                ListMasterSliders = MasterSlidersRepo.ViewClient(),
                SystemSettings = SystemSettingsRepo.ViewClient().SingleOrDefault(),
                ListMasterItemMenus = MasterItemMenusRepo.ViewClient(),
                TransactionBookTables = new TransactionBookTables(),
                ListMasterWhatPeopleSay = MasterWhatPeopleSayRepo.ViewClient(),
                MasterOffers = MasterOffersRepo.ViewClient().SingleOrDefault(),
                ListMasterPartners = MasterPartnersRepo.ViewClient(),
                ListMasterSocialMedia = MasterSocialMediaRepo.ViewClient(),
                MasterContactUs = MasterContactUsRepo.ViewClient().SingleOrDefault(),
                ListMasterWorkingHours = MasterWorkingHoursRepo.ViewClient(),
                TransactionNewsletters = new TransactionNewsletters()
            };
            return View(model);
        }


        public IActionResult About()
        {
            var model = new HomeViewModel
            {
                SystemSettings = SystemSettingsRepo.ViewClient().SingleOrDefault(),
                ListMasterMenus = MasterMenuesRepo.ViewClient(),
                ListMasterServices = MasterServicesRepo.ViewClient(),
                ListMasterWorkingHours = MasterWorkingHoursRepo.ViewClient(),
                ListMasterSocialMedia = MasterSocialMediaRepo.ViewClient(),
                MasterContactUs = MasterContactUsRepo.ViewClient().SingleOrDefault(),
                TransactionNewsletters = new TransactionNewsletters(),
            };
            return View(model);
        }
        public IActionResult Contact()
        {
            var model = new HomeViewModel
            {
                ListMasterMenus = MasterMenuesRepo.ViewClient(),
                TransactionContactUs = new TransactionContactUs(),
                MasterContactUs= MasterContactUsRepo.ViewClient().SingleOrDefault(),
                SystemSettings = SystemSettingsRepo.ViewClient().SingleOrDefault(),
                ListMasterSocialMedia = MasterSocialMediaRepo.ViewClient(),
                TransactionNewsletters = new TransactionNewsletters(),
                ListMasterWorkingHours = MasterWorkingHoursRepo.ViewClient(),

            };
            return View(model);
        }
    
        public IActionResult Menu(string category = "All items")
        {
            var model = new HomeViewModel
            {
                SystemSettings = SystemSettingsRepo.ViewClient().SingleOrDefault(),
                ListMasterMenus = MasterMenuesRepo.ViewClient(),
                ListMasterItemMenus = MasterItemMenusRepo.ViewClient(),
                ListMasterCategoryMenus = MasterCategoryMenusRepo.ViewClient(),
                ListMasterWorkingHours = MasterWorkingHoursRepo.ViewClient(),
                ListMasterSocialMedia = MasterSocialMediaRepo.ViewClient(),
                MasterContactUs = MasterContactUsRepo.ViewClient().SingleOrDefault(),
                ListMasterPartners = MasterPartnersRepo.ViewClient(),
                TransactionNewsletters = new TransactionNewsletters(),
            };
            return View(model);
        }
        public ActionResult ItemDetails(int id)
        {
            var item = MasterItemMenusRepo.Find(id);
            var model = new HomeViewModel
            {
                SystemSettings = SystemSettingsRepo.ViewClient().SingleOrDefault(),
                ListMasterMenus = MasterMenuesRepo.ViewClient(),
                ListMasterWorkingHours = MasterWorkingHoursRepo.ViewClient(),
                ListMasterSocialMedia = MasterSocialMediaRepo.ViewClient(),
                MasterContactUs = MasterContactUsRepo.ViewClient().SingleOrDefault(),
                TransactionNewsletters = new TransactionNewsletters(),
                MasterItemMenus = item,
            };
            return View(model);

        }
        // GET: HomeController/Create
        public ActionResult CreateReservation()
        {
            return View();
        }

        // POST: TransactionBookTablesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateReservation(HomeViewModel collection)
        {
            try
            {
                TransactionBookTablesRepo.Add(collection.TransactionBookTables);
                return RedirectToAction(nameof(Index));

            }
            catch
            {
                return View();
            }
        }
        public ActionResult CreateNewsletters()
        {
            return View();
        }
        // POST: TransactionBookTablesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateNewsletters(NewLettersViewModels collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Please fill in all required fields.");
                    collection.ListMasterMenus = MasterMenuesRepo.ViewClient();
                    collection.ListMasterSliders = MasterSlidersRepo.ViewClient();
                    collection.SystemSettings = SystemSettingsRepo.ViewClient().SingleOrDefault();
                    collection.ListMasterItemMenus = MasterItemMenusRepo.ViewClient();
                    collection.ListMasterWhatPeopleSay = MasterWhatPeopleSayRepo.ViewClient();
                    collection.MasterOffers = MasterOffersRepo.ViewClient().SingleOrDefault();
                    collection.ListMasterPartners = MasterPartnersRepo.ViewClient();
                    collection.ListMasterSocialMedia = MasterSocialMediaRepo.ViewClient();
                    collection.MasterContactUs = MasterContactUsRepo.ViewClient().SingleOrDefault();
                    collection.ListMasterWorkingHours = MasterWorkingHoursRepo.ViewClient();
                    return View();
                }
                TransactionNewslettersRepo.Add(collection.TransactionNewsletters);


                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        public ActionResult CreateContactUs()
        {
            return View();
        }
        // POST: TransactionBookTablesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateContactUs(HomeViewModel collection)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Please fill in all required fields.");
                    collection.ListMasterMenus = MasterMenuesRepo.ViewClient();
                    collection.SystemSettings = SystemSettingsRepo.ViewClient().SingleOrDefault();
                    collection.ListMasterSocialMedia = MasterSocialMediaRepo.ViewClient();
                    collection.MasterContactUs = MasterContactUsRepo.ViewClient().SingleOrDefault();
                    collection.ListMasterWorkingHours = MasterWorkingHoursRepo.ViewClient();
                    return View();
                }
                TransactionContactUsRepo.Add(collection.TransactionContactUs);
                return RedirectToAction(nameof(Contact));
            }
            catch
            {
                return View();
            }
        }
    }

}