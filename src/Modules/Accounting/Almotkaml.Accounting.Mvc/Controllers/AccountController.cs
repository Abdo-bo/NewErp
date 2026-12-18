using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    [AllowAnonymous]
    public class AccountController : BaseController
    {
        // GET: Account
        public RedirectToRouteResult Index()
        {
            return RedirectToAction(nameof(HomeController.Index), ControllerName(nameof(HomeController)));
        }

        public ActionResult Login()
        {
            if (Authentication.IsLoggedIn)
                return RedirectToAction(nameof(Index));

            var model = Accounting.Account.Prepare();

            SaveModel(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel model, string savedModel)
        {
            LoadModel(model, savedModel);

            if (Authentication.IsLoggedIn)
                return RedirectToAction(nameof(Index));

            if (!ModelState.IsValid)
                return View(model);

            if (!Accounting.Account.Login(model))
                return View(model);

            SessionManager.Set(model);

            return RedirectToAction(nameof(HomeController.Index), ControllerName(nameof(HomeController)));
        }

        public RedirectToRouteResult Logout()
        {
            Session.Clear();

            return RedirectToAction(nameof(Login));
        }


        public ActionResult UserProfile()
        {
            var model = Accounting.Account.Profile();

            return View(model);
        }

        // POST: User/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UserProfile(ProfileModel model)
        {
            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxProfile(model);
        }

        private PartialViewResult AjaxProfile(ProfileModel model)
        {
            if (!ModelState.IsValid)
                return PartialView("_Form", model);

            if (!Accounting.Account.Update(model))
                return AjaxAccountingState("_Form", model);

            CallRedirect();

            return PartialView("_Form", model);
        }

        public PartialViewResult LoadNotifications()
            => PartialView("_Notifications", Accounting.Account.ShowRecent());

        private void LoadModel(LoginModel model, string serializedModel)
        {
            var loadedModel = LoadSavedModel<LoginModel>(serializedModel);

            if (loadedModel == null)
                return;

            model.YearsList = loadedModel.YearsList;
        }
    }
}