using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Mvc.Library;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business;
using Almotkaml.HR.Mvc;
using Almotkaml.Web.Models;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HrLogin = Almotkaml.HR.Models.LoginModel;

namespace Almotkaml.Accounting.Mvc.Controllers
{
    // الإعدادات الموحدة: بيانات المنشأة + إعدادات المحاسبة + إعدادات الموظفين + النسخ الاحتياطي
    public class SettingsController : BaseController
    {
        private IHumanResource HumanResource { get; }

        public SettingsController()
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

        // GET: Settings
        public ActionResult Index()
        {
            var model = new UnifiedSettingsModel();

            // بيانات المنشأة (المحاسبة أساس + بيانات الموارد البشرية كحقول إضافية)
            var company = Accounting.CompanyInfo.Get();
            if (company != null)
            {
                model.CompanyAllowed = true;
                model.Company = new UnifiedCompanyModel { Company = company };
                if (HumanResource != null)
                {
                    var hrCompany = HumanResource.CompanyInfo.Get();
                    if (hrCompany != null)
                    {
                        model.Company.HrAllowed = true;
                        model.Company.HrCanSave = hrCompany.CanSubmit;
                        model.Company.PayrollUnit = hrCompany.PayrollUnit;
                        model.Company.References = hrCompany.References;
                        model.Company.FinancialAuditor = hrCompany.FinancialAuditor;
                        model.Company.FinancialAffairs = hrCompany.FinancialAffairs;
                        model.Company.Department = hrCompany.Department;
                    }
                }
            }

            // إعدادات المحاسبة
            var accSettings = Accounting.Setting.Get();
            if (accSettings != null)
            {
                model.AccSettingAllowed = true;
                model.AccSettings = accSettings;
                model.AccSerialized = JsonConvert.SerializeObject(accSettings);
            }

            // إعدادات الموظفين (تُعرض أجزاؤها كما هي عبر واجهة الموارد)
            if (HumanResource != null)
            {
                var hrSettings = HumanResource.Setting.GetSettings();
                if (hrSettings != null)
                {
                    model.HrSettingAllowed = true;
                    model.HrSettings = hrSettings;
                    SaveModel(hrSettings);
                }
            }

            // النسخ الاحتياطي
            var perms = Accounting.StartUp.ApplicationUser.Permissions;
            model.CanBackUp = perms.BackUp;
            model.CanRestore = perms.Restore;
            model.BackUpAllowed = perms.BackUp || perms.Restore;

            var folder = ConfigurationManager.AppSettings["BackUpFolder"] ?? @"d:\NewErpBackUp\";
            model.DefaultBackUpPath = folder + "AlmotkamlERP_" + DateTime.Now.ToString("yyMMddHHmmss") + ".bak";

            if (!model.CompanyAllowed && !model.AccSettingAllowed && !model.HrSettingAllowed && !model.BackUpAllowed)
                return AccountingState();

            return View(model);
        }

        // POST: حفظ بيانات المنشأة (المحاسبة + الموارد البشرية معًا)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveCompany(CompanyInfoModel model, string PayrollUnit, string References,
            string FinancialAuditor, string FinancialAffairs, string Department,
            HttpPostedFileBase file, string save, string accUpdate, string hrUpdate)
        {
            if (save == null)
                return RedirectToAction(nameof(Index));

            var tryAcc = accUpdate == "1";
            var tryHr = hrUpdate == "1";

            if (!tryAcc && !tryHr)
            {
                TempData["Note"] = "ليست لديك صلاحية تعديل بيانات المنشأة";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .Where(m => !string.IsNullOrWhiteSpace(m))
                    .Distinct()
                    .ToList();
                TempData["Note"] = errors.Count > 0
                    ? "تحقق من الحقول: " + string.Join(" — ", errors)
                    : "تحقق من الحقول المطلوبة";
                return RedirectToAction(nameof(Index));
            }

            var logoPath = Upload(file, model.LogoPath);
            model.LogoPath = logoPath;

            if (tryAcc && !Accounting.CompanyInfo.Save(model))
            {
                TempData["Note"] = string.IsNullOrWhiteSpace(Accounting.Message)
                    ? "تعذر حفظ بيانات المنشأة"
                    : Accounting.Message;
                return RedirectToAction(nameof(Index));
            }

            if (tryHr && HumanResource != null)
            {
                var hrModel = new Almotkaml.HR.Models.CompanyInfoModel
                {
                    ShortName = model.ShortName,
                    LongName = model.LongName,
                    EnglishName = model.EnglishName,
                    Phone = model.Phone,
                    Mobile = model.Mobile,
                    Email = model.Email,
                    Address = model.Address,
                    Website = model.Website,
                    LogoPath = logoPath,
                    PayrollUnit = PayrollUnit,
                    References = References,
                    FinancialAuditor = FinancialAuditor,
                    FinancialAffairs = FinancialAffairs,
                    Department = Department
                };

                if (!HumanResource.CompanyInfo.Save(hrModel))
                {
                    TempData["Note"] = tryAcc
                        ? "حُفظت بيانات المحاسبة — وتعذر حفظ بيانات الموارد البشرية: " + (HumanResource.Message ?? "")
                        : (string.IsNullOrWhiteSpace(HumanResource.Message) ? "تعذر حفظ البيانات" : HumanResource.Message);
                    return RedirectToAction(nameof(Index));
                }
            }

            SuccessNote();
            return RedirectToAction(nameof(Index));
        }

        // POST: إنشاء نسخة احتياطية إلى مسار محدد
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DoBackup(string backUpPath, string save)
        {
            if (!Accounting.StartUp.ApplicationUser.Permissions.BackUp)
                return Content("ليست لديك صلاحية النسخ الاحتياطي");

            if (string.IsNullOrWhiteSpace(backUpPath))
            {
                TempData["Note"] = "حدد مسار حفظ النسخة أولًا";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var directory = Path.GetDirectoryName(backUpPath);
                if (!string.IsNullOrWhiteSpace(directory))
                    Directory.CreateDirectory(directory);

                if (Accounting.BackUpRestore.BackUp(backUpPath))
                    TempData["Note"] = "تم إنشاء النسخة الاحتياطية بنجاح: " + backUpPath;
                else
                    TempData["Note"] = "تعذر إنشاء النسخة الاحتياطية — تحقق من المسار وصلاحيات SQL Server";
            }
            catch (Exception ex)
            {
                TempData["Note"] = "خطأ في النسخ الاحتياطي: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: استعادة نسخة احتياطية من مسار محدد
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DoRestore(string restorePath, string save)
        {
            if (!Accounting.StartUp.ApplicationUser.Permissions.Restore)
                return Content("ليست لديك صلاحية الاستعادة");

            if (string.IsNullOrWhiteSpace(restorePath))
            {
                TempData["Note"] = "حدد مسار ملف النسخة أولًا";
                return RedirectToAction(nameof(Index));
            }

            if (!System.IO.File.Exists(restorePath))
            {
                TempData["Note"] = "ملف النسخة غير موجود: " + restorePath;
                return RedirectToAction(nameof(Index));
            }

            try
            {
                if (Accounting.BackUpRestore.Restore(restorePath))
                    TempData["Note"] = "تمت الاستعادة بنجاح — أوقف الموقع وشغّله من IIS لتطبيق التغييرات";
                else
                    TempData["Note"] = "تعذر الاستعادة — تحقق من المسار وصلاحيات SQL Server";
            }
            catch (Exception ex)
            {
                TempData["Note"] = "خطأ في الاستعادة: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private string Upload(HttpPostedFileBase file, string currentPath)
        {
            const string defaultPath = "~/Images/Almotkaml.png";

            if (file == null || file.ContentLength <= 0)
                return string.IsNullOrWhiteSpace(currentPath) ? defaultPath : currentPath;

            var temp = Path.Combine(Server.MapPath("~/Tempfiles/"));
            var virtualPath = AccountingConfig.ApplicationFolderVirtualPath + "Images/Logo.png";
            var target = AccountingConfig.ApplicationFolderFullPath + "Images\\Logo.png";
            Directory.CreateDirectory(temp);
            Directory.CreateDirectory(AccountingConfig.ApplicationFolderFullPath + "Images");

            var fileName = Path.GetFileName(file.FileName);
            if (fileName == null)
                return defaultPath;

            var path = temp + fileName;

            try
            {
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }
            catch
            {
                Accounting.Message = "Error delete old image !";
                return defaultPath;
            }

            file.SaveAs(path);

            try
            {
                if (System.IO.File.Exists(target))
                    System.IO.File.Delete(target);
            }
            catch
            {
                Accounting.Message = "Error delete old image !";
                return defaultPath;
            }

            System.IO.File.Move(temp + fileName, target);

            return string.IsNullOrWhiteSpace(fileName) ? defaultPath : virtualPath;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && HumanResource != null)
                HumanResource.Dispose();
            base.Dispose(disposing);
        }
    }
}
