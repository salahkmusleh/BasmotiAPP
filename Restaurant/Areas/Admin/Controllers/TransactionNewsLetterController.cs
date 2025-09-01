using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Models;
using Restaurant.Models.Repositories;

namespace Restaurant.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class TransactionNewsLetterController : Controller
    {
        private readonly IRepository<TransactionNewsletters> transactionNewsletters;

        // GET: TransactionNewsLetterController

        public TransactionNewsLetterController(IRepository<TransactionNewsletters> _transactionNewsletters)
        {
            transactionNewsletters=_transactionNewsletters;
        }
        public ActionResult Index()
        {
            var data = transactionNewsletters.View();
            return View(data);
        }


        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                transactionNewsletters.Delete(id, null);
            }
            catch
            {

            }

            return RedirectToAction(nameof(Index));
        }

    }
}
