using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Models;
using Restaurant.Models.Repositories;

namespace Restaurant.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class TransactionBooktableController : Controller
    {
        private readonly IRepository<TransactionBookTables> transactionBookTables;

        public TransactionBooktableController(IRepository<TransactionBookTables> _transactionBookTables)
        {
            transactionBookTables=_transactionBookTables;
        }
        public ActionResult Index()
        {
            var data = transactionBookTables.View();
            return View(data);
        }



        // POST: TransactionBooktableController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                transactionBookTables.Delete(id, null);
            }
            catch
            {

            }

            return RedirectToAction(nameof(Index));
        }
    }
}
