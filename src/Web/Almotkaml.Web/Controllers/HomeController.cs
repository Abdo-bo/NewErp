using System.Web.Mvc;

namespace Almotkaml.Web.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            // دخول موحّد: إن لم يسجّل الدخول بعد → صفحة تسجيل الدخول الموحّدة
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Account", new { area = "Accounting" });

            return View();
        }
    }
}
