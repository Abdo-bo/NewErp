using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class HomeController : BaseController
    {
        public ActionResult Index()
        {
            var model = Accounting.Home.View();

            if (model == null)
                return AccountingState();

            return View(model);
        }
    }
}