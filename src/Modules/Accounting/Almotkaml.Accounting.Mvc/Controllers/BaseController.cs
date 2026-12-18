using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    [Authorized]
    public abstract class BaseController : Controller
    {
        protected IAccounting Accounting { get; }
        protected BaseController()
        {
            if (Controller == "Account" && Action == "Login")
            {
                Authentication.ToLogin = true;
            }


            LoginModel loginModel = null;

            try
            {
                SessionManager.Load();
                loginModel = new LoginModel()
                {
                    UserName = SessionManager.UserName,
                    Password = SessionManager.Password,
                    Year = SessionManager.Year
                };
            }
            catch
            {
                RedirectToLogin();
            }

            Accounting = GetAccounting(loginModel);

            if (Accounting.IsLogged)
                IsSigned();
            else
                RedirectToLogin();

            ShowCategory();
        }

        protected long LongValue(string value)
        {
            long number;
            return long.TryParse(value, out number) ? number : 0;
        }

        protected int IntValue(string value)
        {
            int number;
            return int.TryParse(value, out number) ? number : 0;
        }

        protected override void Dispose(bool disposing)
        {
            Accounting.Dispose();
            base.Dispose(disposing);
        }

        private static IAccounting GetAccounting(LoginModel loginModel)
        {
            var typeName = ConfigurationManager.AppSettings["AccountingType"];
            var type = Type.GetType(typeName, true);
            if (type == null) return null;

            return ObjectCreator.Create<IAccounting>(type, new StartUp<LoginModel>()
            {
                LoginModel = loginModel,
                AppConfig = AccountingConfig.LoadConfig()
            });
        }

        private void ShowCategory()
        {
            ViewData["CategoryMode"] = System.Web.HttpContext.Current?.Request.QueryString["c"];

            ViewData["ActiveController"] = Controller;
            ViewData[Controller] = "active";
        }

        protected ActionResult AjaxNotWorking() => new HttpStatusCodeResult(HttpStatusCode.BadRequest);

        #region helpers

        protected string Controller { get; } = HtmlRequestHelper.Controller(null);
        protected string Action { get; } = HtmlRequestHelper.Action(null);
        protected string Id { get; } = HtmlRequestHelper.Id(null);

        private ActionResult RedirectToLogin()
        {
            Authentication.IsLoggedIn = false;
            return RedirectToAction("Login", "Account");
        }

        private ContentResult NoPermission()
        {
            Authentication.Allowed = false;
            return Content("ليست لديك الصلاحية لدخول هذه الصفحة");
        }

        private void IsSigned()
        {
            Authentication.IsLoggedIn = true;
            Authentication.Allowed = true;
            ViewBag.SettingsModel = Accounting.StartUp.Settings;
            ViewBag.CompanyInfoModel = Accounting.StartUp.CompanyInfo;
            ViewBag.ProfileModel = Accounting.StartUp.ApplicationUser;
            ViewBag.ApplicationModel = Accounting;
            ViewBag.IsDemo = Accounting.StartUp.AppConfig.IsDemo;
        }

        protected ActionResult AccountingState(object model = null)
        {
            ModelStateReCheck();

            switch (Accounting.RequestState)
            {
                case RequestState.BadRequest:
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

                case RequestState.NoPermission:
                    return NoPermission();

                case RequestState.NotFound:
                    return HttpNotFound();

                case RequestState.NotLogged:
                    return RedirectToLogin();

                case RequestState.Valid:
                    return View(model);
                default:
                    return View(model);
            }
        }
        protected PartialViewResult AjaxAccountingState(string partialViewName, object model)
        {
            ModelStateReCheck();

            switch (Accounting.RequestState)
            {
                case RequestState.BadRequest:
                    Accounting.Message = "Bad Request";
                    break;

                case RequestState.NoPermission:
                    Accounting.Message = "No Permission";
                    break;

                case RequestState.NotFound:
                    Accounting.Message = "Not Found";
                    break;
                case RequestState.Valid:
                    break;
                case RequestState.NotLogged:
                    Accounting.Message = "Not Logged In";
                    break;
                default:
                    Accounting.Message = Accounting.ModelState.ValidationMessages;
                    break;
                    //throw new ArgumentOutOfRangeException();
            }

            return PartialView(partialViewName, model);
        }

        protected void CallRedirect(long modelId = 0)
        {
            var message = Accounting.Message;
            Accounting.Message = "Done";
            ViewData["ModelId"] = modelId;

            ViewData["ValidationMessage"] = message;
            TempData["Note"] = message;
        }

        protected void CallRedirect(bool forceRedirectToIndex)
        {
            var message = Accounting.Message;
            //Accounting.Message = forceRedirectToIndex ? "fDone" : "Done";

            ViewData["ShowMessageAfterRedirect"] = forceRedirectToIndex;
            ViewData["ValidationMessage"] = message;
            ViewData["ValidationMessage"] = message;
            TempData["Note"] = message;
        }

        protected void SuccessNote()
        {
            TempData["Note"] = Accounting.Message;
        }

        protected void SaveModel(object model)
        {
            ViewData["SerializedModel"] = JsonConvert.SerializeObject(model);
        }

        protected TModel LoadSavedModel<TModel>(string savedModel)
        {
            return JsonConvert.DeserializeObject<TModel>(savedModel);
        }

        protected string ControllerName(string controller)
        {
            return controller.Replace("Controller", "");
        }

        protected void ClearModelState(Type properType, string propertyName, bool closePanel = false)
        {
            foreach (var property in properType.GetProperties())
            {
                if (ModelState.Keys.Contains(propertyName + "." + property.Name))
                    ModelState[propertyName + "." + property.Name].Errors.Clear();
            }

            if (closePanel)
                ClosePanel();
        }

        //protected long LongValue(string value)
        //{
        //    long number;
        //    return long.TryParse(value, out number) ? number : 0;
        //}

        protected void ClosePanel()
        {
            ViewData["PanelStateOpened"] = "none";
            ViewData["PanelStateClosed"] = "";
        }

        protected void OpenPanel()
        {
            ViewData["PanelStateOpened"] = "";
            ViewData["PanelStateClosed"] = "none";
        }

        private void ModelStateReCheck()
        {
            //if()
            foreach (var propertyState in Accounting.ModelState.Properties.Where(p => !p.IsValid))
                //;
            ModelState.AddModelError(propertyState.Name ?? "", propertyState.ErrorMessage);
        }

        #endregion
    }
}