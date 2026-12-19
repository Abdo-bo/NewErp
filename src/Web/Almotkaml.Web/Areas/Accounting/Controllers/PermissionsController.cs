using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business;
using Almotkaml.HR.Mvc;
using Almotkaml.Web.Models;
using System.Web.Mvc;
using HrForm = Almotkaml.HR.Models.UserGroupFormModel;
using HrLogin = Almotkaml.HR.Models.LoginModel;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    // صفحة الصلاحيات الموحدة: مجموعات المحاسبة + مجموعات الموارد البشرية في صفحة واحدة
    public class PermissionsController : BaseController
    {
        private IHumanResource HumanResource { get; }

        public PermissionsController()
        {
            try
            {
                HumanResource = new HumanResource(new StartUp<HrLogin>
                {
                    LoginModel = new HrLogin
                    {
                        UserName = SessionManager.UserName,
                        Password = SessionManager.Password
                    },
                    AppConfig = HumanResourceConfig.LoadConfig()
                }, new ErpConfig().LoadConfig());
            }
            catch
            {
                HumanResource = null;
            }
        }

        // GET: Permissions
        public ActionResult Index()
        {
            var model = new UnifiedPermissionsModel();

            var accIndex = Accounting.UserGroup.Index();
            if (accIndex != null)
            {
                model.AccAllowed = true;
                model.AccCanEdit = accIndex.CanEdit;
                foreach (var row in accIndex.UserGroupGrid)
                {
                    var form = Accounting.UserGroup.Find(row.UserGroupId);
                    if (form == null)
                        continue;
                    model.AccGroups.Add(new UnifiedGroupModel<UserGroupFormModel>
                    {
                        Id = row.UserGroupId,
                        Form = form
                    });
                }
            }

            if (HumanResource != null)
            {
                var hrIndex = HumanResource.UserGroup.Index();
                if (hrIndex != null)
                {
                    model.HrAllowed = true;
                    model.HrCanEdit = hrIndex.CanEdit;
                    foreach (var row in hrIndex.UserGroupGrid)
                    {
                        var form = HumanResource.UserGroup.Find(row.UserGroupId);
                        if (form == null)
                            continue;
                        model.HrGroups.Add(new UnifiedGroupModel<HrForm>
                        {
                            Id = row.UserGroupId,
                            Form = form
                        });
                    }
                }
            }

            if (!model.AccAllowed && !model.HrAllowed)
                return AccountingState();

            return View(model);
        }

        // POST: حفظ صلاحيات مجموعة محاسبة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveAcc(int id, UserGroupFormModel model, string save)
        {
            if (save == null)
                return RedirectToAction(nameof(Index));

            if (!ModelState.IsValid)
            {
                TempData["Note"] = "اسم المجموعة مطلوب";
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.UserGroup.Edit(id, model))
            {
                if (Accounting.RequestState == RequestState.NoPermission)
                    return Content("ليست لديك الصلاحية لتعديل صلاحيات المحاسبة");
                if (Accounting.RequestState == RequestState.NotFound)
                    return HttpNotFound();
                TempData["Note"] = string.IsNullOrWhiteSpace(Accounting.Message)
                    ? "تعذر حفظ بيانات المحاسبة"
                    : Accounting.Message;
                return RedirectToAction(nameof(Index));
            }

            SuccessNote();
            return RedirectToAction(nameof(Index));
        }

        // POST: حفظ صلاحيات مجموعة موظفين
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveHr(int id, HrForm model, string save)
        {
            if (save == null)
                return RedirectToAction(nameof(Index));

            if (!ModelState.IsValid)
            {
                TempData["Note"] = "اسم المجموعة مطلوب";
                return RedirectToAction(nameof(Index));
            }

            if (HumanResource == null)
            {
                TempData["Note"] = "تعذر تحميل وحدة الموارد البشرية";
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.UserGroup.Edit(id, model))
            {
                if (HumanResource.RequestState == RequestState.NoPermission)
                    return Content("ليست لديك الصلاحية لتعديل صلاحيات الموارد البشرية");
                if (HumanResource.RequestState == RequestState.NotFound)
                    return HttpNotFound();
                TempData["Note"] = string.IsNullOrWhiteSpace(HumanResource.Message)
                    ? "تعذر حفظ بيانات الموارد البشرية"
                    : HumanResource.Message;
                return RedirectToAction(nameof(Index));
            }

            TempData["Note"] = HumanResource.Message;
            return RedirectToAction(nameof(Index));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && HumanResource != null)
                HumanResource.Dispose();
            base.Dispose(disposing);
        }
    }
}
