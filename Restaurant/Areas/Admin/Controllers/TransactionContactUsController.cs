using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Models;
using Restaurant.Models.Repositories;

namespace Restaurant.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class TransactionContactUsController : Controller
    {
        private readonly IRepository<TransactionContactUs> transactionContactUs;

        public TransactionContactUsController(IRepository<TransactionContactUs> _transactionContactUs)
        {
            transactionContactUs=_transactionContactUs;
        }
        public ActionResult Index()
        {
            var data = transactionContactUs.View();
            return View(data);
        }



        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                transactionContactUs.Delete(id, null);
            }
            catch
            {

            }

            return RedirectToAction(nameof(Index));
        }

    }
}
