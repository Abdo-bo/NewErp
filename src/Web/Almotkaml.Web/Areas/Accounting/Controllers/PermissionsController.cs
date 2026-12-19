using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business;
using Almotkaml.HR.Mvc;
using Almotkaml.Web.Models;
using System.Linq;
using System.Web.Mvc;
using HrForm = Almotkaml.HR.Models.UserGroupFormModel;
using HrLogin = Almotkaml.HR.Models.LoginModel;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    // صلاحيات المستخدمين: مجموعات المحاسبة + مجموعات الموارد البشرية في صفحة واحدة
    // (حلّت محل الشاشتين القديمتين: UserGroup في المحاسبة والموظفين)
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
                model.AccCanCreate = accIndex.CanCreate;
                model.AccCanDelete = accIndex.CanDelete;

                if (accIndex.CanCreate)
                {
                    var prepare = Accounting.UserGroup.Prepare();
                    if (prepare != null)
                    {
                        model.AccGroups.Add(new UnifiedGroupModel<UserGroupFormModel>
                        {
                            Id = 0,
                            IsCreate = true,
                            Form = prepare
                        });
                    }
                }

                foreach (var row in accIndex.UserGroupGrid.OrderBy(r => r.Name).ToList())
                {
                    var form = Accounting.UserGroup.Find(row.UserGroupId);
                    if (form == null)
                        continue;
                    model.AccGroups.Add(new UnifiedGroupModel<UserGroupFormModel>
                    {
                        Id = row.UserGroupId,
                        Form = form,
                        CanDelete = accIndex.CanDelete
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
                    model.HrCanCreate = hrIndex.CanCreate;
                    model.HrCanDelete = hrIndex.CanDelete;

                    if (hrIndex.CanCreate)
                    {
                        var prepare = HumanResource.UserGroup.Prepare();
                        if (prepare != null)
                        {
                            model.HrGroups.Add(new UnifiedGroupModel<HrForm>
                            {
                                Id = 0,
                                IsCreate = true,
                                Form = prepare
                            });
                        }
                    }

                    foreach (var row in hrIndex.UserGroupGrid.OrderBy(r => r.Name).ToList())
                    {
                        var form = HumanResource.UserGroup.Find(row.UserGroupId);
                        if (form == null)
                            continue;
                        model.HrGroups.Add(new UnifiedGroupModel<HrForm>
                        {
                            Id = row.UserGroupId,
                            Form = form,
                            CanDelete = hrIndex.CanDelete
                        });
                    }
                }
            }

            if (!model.AccAllowed && !model.HrAllowed)
                return AccountingState();

            return View(model);
        }

        // POST: إنشاء مجموعة محاسبة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateAcc(UserGroupFormModel model, string save)
        {
            if (save == null)
                return RedirectToAction(nameof(Index));

            if (!ModelState.IsValid)
            {
                TempData["Note"] = "اسم المجموعة مطلوب";
                return RedirectToAction(nameof(Index));
            }

            if (!Accounting.UserGroup.Create(model))
            {
                if (Accounting.RequestState == RequestState.NoPermission)
                    return Content("ليست لديك الصلاحية لإنشاء مجموعات المحاسبة");
                TempData["Note"] = string.IsNullOrWhiteSpace(Accounting.Message)
                    ? "تعذر إنشاء المجموعة"
                    : Accounting.Message;
                return RedirectToAction(nameof(Index));
            }

            SuccessNote();
            return RedirectToAction(nameof(Index));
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

        // POST: حذف مجموعة محاسبة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteAcc(int id)
        {
            var form = Accounting.UserGroup.Find(id);
            if (form == null)
                return AccountingState();

            if (!Accounting.UserGroup.Delete(id, form))
            {
                if (Accounting.RequestState == RequestState.NoPermission)
                    return Content("ليست لديك الصلاحية لحذف مجموعات المحاسبة");
                TempData["Note"] = string.IsNullOrWhiteSpace(Accounting.Message)
                    ? "تعذر حذف المجموعة"
                    : Accounting.Message;
                return RedirectToAction(nameof(Index));
            }

            SuccessNote();
            return RedirectToAction(nameof(Index));
        }

        // POST: إنشاء مجموعة موظفين
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateHr(HrForm model, string save)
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

            if (!HumanResource.UserGroup.Create(model))
            {
                if (HumanResource.RequestState == RequestState.NoPermission)
                    return Content("ليست لديك الصلاحية لإنشاء مجموعات الموارد البشرية");
                TempData["Note"] = string.IsNullOrWhiteSpace(HumanResource.Message)
                    ? "تعذر إنشاء المجموعة"
                    : HumanResource.Message;
                return RedirectToAction(nameof(Index));
            }

            TempData["Note"] = HumanResource.Message;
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

        // POST: حذف مجموعة موظفين
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteHr(int id)
        {
            if (HumanResource == null)
            {
                TempData["Note"] = "تعذر تحميل وحدة الموارد البشرية";
                return RedirectToAction(nameof(Index));
            }

            var form = HumanResource.UserGroup.Find(id);
            if (form == null)
            {
                if (HumanResource.RequestState == RequestState.NoPermission)
                    return Content("ليست لديك الصلاحية لعرض مجموعات الموارد البشرية");
                if (HumanResource.RequestState == RequestState.NotFound)
                    return HttpNotFound();
                TempData["Note"] = "المجموعة غير موجودة";
                return RedirectToAction(nameof(Index));
            }

            if (!HumanResource.UserGroup.Delete(id, form))
            {
                if (HumanResource.RequestState == RequestState.NoPermission)
                    return Content("ليست لديك الصلاحية لحذف مجموعات الموارد البشرية");
                TempData["Note"] = string.IsNullOrWhiteSpace(HumanResource.Message)
                    ? "تعذر حذف المجموعة"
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
