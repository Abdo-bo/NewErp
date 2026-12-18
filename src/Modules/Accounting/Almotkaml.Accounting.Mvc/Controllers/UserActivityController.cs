using Almotkaml.Accounting.Models;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    public class UserActivityController : BaseController
    {
        // GET: UserActivity
        public ActionResult Index()
        {
            var model = Accounting.UserActivity.Index();

            if (model == null)
                return AccountingState();

            SaveModel(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(UserActivityModel model, string search, string savedModel)
        {
            LoadModel(model, savedModel);

            Accounting.UserActivity.Refresh(model);


            if (!Request.IsAjaxRequest())
                return AjaxNotWorking();

            return AjaxIndex(model, search);
        }

        private PartialViewResult AjaxIndex(UserActivityModel model, string search)
        {
            if (search == null)
            {
                ModelState.Clear();
                return PartialView("_Form", model);
            }

            if (!Accounting.UserActivity.Search(model))
                return AjaxAccountingState("_Form", model);

            return PartialView("_Form", model);
        }

        private void LoadModel(UserActivityModel model, string savedModel)
        {
            var loadedModel = LoadSavedModel<UserActivityModel>(savedModel);

            if (loadedModel == null)
                return;

            model.GridRows = loadedModel.GridRows;
            model.UserList = loadedModel.UserList;
        }
    }
}