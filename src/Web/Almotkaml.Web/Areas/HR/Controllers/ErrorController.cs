using Almotkaml.HR.Models;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Controllers
{
    public class ErrorController : BaseController
    {

        // GET: Error
        public ActionResult Index()
        {
            GetPermission();
            return View();
        }

        // GET: Error
        public ActionResult PageNotFound()
        {
            GetPermission();
            return View();
        }
    }
}