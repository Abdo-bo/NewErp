using Almotkaml.Accounting.Mvc.Controllers;
using Almotkaml.Accounting.Mvc.Library;
using Almotkaml.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Resources;
using System.Web.Mvc;

namespace Almotkaml.Accounting.Mvc.Global
{
    public class BaseCategory
    {
        public string Title { get; set; }
        public string Icon { get; set; }
        public ICollection<Categry> Categories { get; } = new HashSet<Categry>();
    }

    public class Categry
    {
        private string _controllerName;
        public string ControllerName
        {
            get { return _controllerName; }
            set { _controllerName = value.Replace("Controller", ""); }
        }

        public string Title { get; set; }
        public string Icon { get; set; }
        public bool IsVisible { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<string> AddedPermissions { get; } = new HashSet<string>();
    }

    public class AllTrue
    {
        public AllTrue()
        {
            _areTrue = true;
        }
        private bool _areTrue;

        public bool AreTrue
        {
            get { return _areTrue; }
            set
            {
                if (_areTrue)
                    _areTrue = value;
            }
        }
    }

    public class Category
    {
        private ICollection<BaseCategory> Categories { get; set; }

        public static string GetPermissionPhrase(string name, Permission permission)
        {
            var secondName = name.Contains("_") ? name.Split('_')[1] : name;

            switch (secondName)
            {
                case "Create":
                    return "إضافة";
                case "Edit":
                    return "تعديل";
                case "Delete":
                    return "حذف";
            }

            var resxName = permission.GetAttribute<DisplayAttribute>(name)?.Name;

            return resxName != null
                ? new ResourceManager(typeof(Accounting.Resources.Titles)).GetString(resxName)
                : secondName;
        }

        public ICollection<BaseCategory> GetCategories(HtmlHelper htmlHelper)
        {
            if (Categories != null)
                return Categories;

            var permissions = htmlHelper.GetPermissions();

            if (permissions == null)
                throw new Exception("No permissions loaded");

            var settings = htmlHelper.GetSettings();

            if (settings == null)
                throw new Exception("No settings loaded");

            Categories = new HashSet<BaseCategory>()
            {
                new BaseCategory()
                {
                    Title = "الإعدادات العامة",
                    Icon = "cogs",
                    Categories =
                    {
                        new Categry()
                        {
                            Title = "إعدادات المنظومة",
                            ControllerName = nameof(SettingController),
                            Icon = "cog",
                            IsVisible = permissions.Setting,
                        },
                        new Categry()
                        {
                            Title = "بيانات الجهة",
                            ControllerName = nameof(CompanyInfoController),
                            Icon = "info",
                            IsVisible = permissions.CompanyInfo,
                        },
                        new Categry()
                        {
                            Title = "صلاحيات المستخدمين",
                            ControllerName = nameof(UserGroupController),
                            Icon = "users",
                            IsVisible = permissions.UserGroup,
                        },
                        new Categry()
                        {
                            Title = "إدارة المستخدمين",
                            ControllerName = nameof(UserController),
                            Icon = "user",
                            IsVisible = permissions.User,
                        },
                        new Categry()
                        {
                            Title = "مراقبة المستخدمين",
                            ControllerName = nameof(UserActivityController),
                            Icon = "eye",
                            IsVisible = permissions.UserActivity,
                        },
                        new Categry()
                        {
                            Title = "النسخ الاحتياطي",
                            ControllerName = nameof(BackUpRestoreController),
                            Icon = "database",
                            IsVisible = permissions.BackUp || permissions.Restore,
                            AddedPermissions = {nameof(permissions.BackUp), nameof(permissions.Restore)}
                        },
                    },
                },
                new BaseCategory()
                {
                    Title = "الإعدادات الأساسية",
                    Icon = "wrench",
                    Categories =
                    {
                        new Categry()
                        {
                            Title = "المستويات المحاسبية",
                            ControllerName = nameof(AccountingLevelController),
                            Icon = "sort-amount-asc",
                            IsVisible = permissions.AccountingLevel,
                        },
                        new Categry()
                        {
                            Title = "الدليل المحاسبي",
                            ControllerName = nameof(AccountingManualController),
                            Icon = "list-ol",
                            IsVisible = permissions.AccountingManual,
                        },
                        new Categry()
                        {
                            Title = "مراكز التكلفة",
                            ControllerName = nameof(CostCenterController),
                            Icon = "briefcase",
                            IsVisible = permissions.CostCenter,
                        },
                        new Categry()
                        {
                            Title = "السنوات المالية",
                            ControllerName = nameof(FiscalYearController),
                            Icon = "calendar-check-o",
                            IsVisible = permissions.FiscalYear,
                        },
                        new Categry()
                        {
                            Title = "التفويضات",
                            ControllerName = nameof(AuthorizationController),
                            Icon = "usd",
                            IsVisible = permissions.Authorization,
                            IsActive = settings.GovernmentShapeBill
                        },
                        new Categry()
                        {
                            Title = "المناقلات",
                            ControllerName = nameof(AuthorizationTransferController),
                            Icon = "refresh",
                            IsVisible = permissions.AuthorizationTransfer,
                            IsActive = settings.GovernmentShapeBill
                        },
                    },
                },
                new BaseCategory()
                {
                    Title = "الصرف والقبض",
                    Icon = "exchange",
                    Categories =
                    {
                         new Categry()
                        {
                            Title = "فواتير المبيعات",
                            ControllerName = nameof(SaleInvoiceController),
                            Icon = "credit-card",
                            IsVisible = permissions.SaleInvoice,
                            //IsActive = settings.SaleInvoice == false,
                        },
                        new Categry()
                        {
                            Title = "اذن صرف نقدي",
                            ControllerName = nameof(BillCashController),
                            Icon = "credit-card",
                            IsVisible = permissions.BillCash,
                            IsActive = settings.GovernmentShapeBill == false,
                        },
                        new Categry()
                        {
                            Title = "اذن صرف صك",
                            ControllerName = nameof(BillBondController),
                            Icon = "list-alt",
                            IsVisible = permissions.BillBond,
                            IsActive = settings.GovernmentShapeBill == false,
                        },
                        new Categry()
                        {
                            Title = "أذونات الصرف",
                            ControllerName = nameof(GovernmentBillController),
                            Icon = "list-alt",
                            IsVisible = permissions.GovernmentBill,
                            IsActive = settings.GovernmentShapeBill
                        },
                        new Categry()
                        {
                            Title = "اذن صرف المرتبات",
                            ControllerName = nameof(GovernmentSalariesBillController),
                            Icon = "list-alt",
                            IsVisible = permissions.GovernmentSalariesBill,
                            IsActive = settings.GovernmentShapeBill,
                        },
                        new Categry()
                        {
                            Title = "العهد",
                            ControllerName = nameof(CustodyController),
                            Icon = "handshake-o",
                            IsVisible = permissions.Custody,
                            IsActive = settings.GovernmentShapeBill == false
                        },
                        new Categry()
                        {
                            Title = "العهد",
                            ControllerName = nameof(GovernmentCustodyController),
                            Icon = "handshake-o",
                            IsVisible = permissions.GovernmentCustody,
                            IsActive = settings.GovernmentShapeBill
                        },
                        new Categry()
                        {
                            Title = "سند قبض",
                            ControllerName = nameof(ReceiptCashController),
                            Icon = "money",
                            IsVisible = permissions.ReceiptCash,
                        },
                        //new Categry()
                        //{
                        //    Title = "سند قبض نقدي",
                        //    ControllerName = nameof(ReceiptCashController),
                        //    Icon = "money",
                        //    IsVisible = permissions.ReceiptCash,
                        //},
                        //new Categry()
                        //{
                        //    Title = "سند قبض صك",
                        //    ControllerName = nameof(ReceiptBondController),
                        //    Icon = "th-large",
                        //    IsVisible = permissions.ReceiptBond,
                        //},
                        new Categry()
                        {
                            Title = "المصروفات المقفلة",
                            ControllerName = nameof(ClosedBillController),
                            Icon = "file-pdf-o",
                            IsVisible = permissions.ClosedBill,
                        },
                         new Categry()
                        {
                            Title = "فواتير المبيعات المقفلة",
                            ControllerName = nameof(ClosedSaleInvoiceController),
                            Icon = "file-archive-o",
                            IsVisible = permissions.ClosedSaleInvoice,
                        },
                        new Categry()
                        {
                            Title = "العهد المقفلة",
                            ControllerName = nameof(ClosedCustodyController),
                            Icon = "file-archive-o",
                            IsVisible = permissions.ClosedCustody,
                        },
                        new Categry()
                        {
                            Title = "المقبوضات المقفلة",
                            ControllerName = nameof(ClosedReceiptController),
                            Icon = "file-text",
                            IsVisible = permissions.ClosedReceipt,
                        },
                        new Categry()
                        {
                            Title = "صكوك معلقة سابقة",
                            ControllerName = nameof(PastSuspendedBondController),
                            Icon = "file-word-o",
                            IsVisible = permissions.PastSuspendedBond,
                        },
                         new Categry()
                        {
                            Title = "الإيرادات",
                            ControllerName = nameof(RevenuesController),
                            Icon = "file-text",
                            IsVisible = permissions.Revenues,
                        },
                        new Categry()
                        {
                            Title = "سجلات التسوية",
                            ControllerName = nameof(BankReconciliationController),
                            Icon = "file-excel-o",
                            IsVisible = permissions.BankReconciliation,
                        },
                        new Categry()
                        {
                            Title = "التسويات المصرفية",
                            ControllerName = nameof(BankReconciliationReportController),
                            Icon = "spinner",
                            IsVisible = permissions.BankReconciliationReport,
                        },
                    },
                },
                new BaseCategory()
                {
                    Title = "القيود",
                    Icon = "file-text-o",
                    Categories =
                    {
                        new Categry()
                        {
                            Title = "القيود اليدوية",
                            ControllerName = nameof(ManualEntryController),
                            Icon = "link",
                            IsVisible = permissions.ManualEntry,
                        },
                        new Categry()
                        {
                            Title = "القيود الاوتوماتيكية",
                            ControllerName = nameof(ExternalEntryController),
                            Icon = "random",
                            IsVisible = permissions.ExternalEntry,
                        },
                        new Categry()
                        {
                            Title = "القيود المرحلة",
                            ControllerName = nameof(DeportedEntryController),
                            Icon = "reply-all",
                            IsVisible = permissions.DeportedEntry,
                        },
                        new Categry()
                        {
                            Title = "قيد الإقفال",
                            ControllerName = nameof(ClosingEntryController),
                            Icon = "lock",
                            IsVisible = permissions.ClosingEntry
                        },
                    },
                },
                new BaseCategory()
                {
                    Title = "التقارير",
                    Icon = "pie-chart",
                    Categories =
                    {
			new Categry()
                        {
                            Title = "مذكرة الغاء صك",
                            ControllerName = nameof(CanceledBondsTempController),
                            Icon = "chain-broken",
                            IsVisible = permissions.CanceledBondsTemp
                        },
                          new Categry()
                        {
                            Title = "الصكوك الملغية",
                            ControllerName = nameof(CanceledBondsController),
                            Icon = "chain-broken",
                            IsVisible = permissions.CanceledBonds
                        },
                          new Categry()
                        {
                            Title = "الصكوك",
                            ControllerName = nameof(BondController),
                            Icon = "file-word-o",
                            IsVisible = permissions.Bond,
                        },
                        new Categry()
                        {
                            Title = "تقرير القيود",
                            ControllerName = nameof(EntryReportController),
                            Icon = "chain-broken",
                            IsVisible = permissions.EntryReport
                        },
                        new Categry()
                        {
                            Title = "كشف العهد",
                            ControllerName = nameof(CustodiesAccountStatementController),
                            Icon = "bar-chart",
                            IsVisible = permissions.CustodiesAccountStatement
                        },
                        new Categry()
                        {
                            Title = "كشف حساب التفويضات",
                            ControllerName = nameof(GovernmentAuthorizationsAccountStatementController),
                            Icon = "gavel",
                            IsVisible = permissions.GovernmentAuthorizationsAccountStatement,
                            IsActive = settings.GovernmentShapeBill
                        },
                        new Categry()
                        {
                            Title = "تقرير مراكز التكلفة",
                            ControllerName = nameof(CostCentersAccountStatementController),
                            Icon = "area-chart",
                            IsVisible = permissions.CostCentersAccountStatement
                        },
                          new Categry()
                        {
                            Title = "الأرشيف",
                            ControllerName = nameof(ArchiveController),
                            Icon = "file-archive-o",
                            IsVisible = permissions.Archive
                        },
                    },
                },
                 new BaseCategory()
                {
                    Title = "التقارير الختامية",
                    Icon = "pie-chart",
                    Categories =
                    {
                        new Categry()
                        {
                            Title = "كشف حركة حساب",
                            ControllerName = nameof(EntriesAccountStatementController),
                            Icon = "bar-chart",
                            IsVisible = permissions.EntriesAccountStatement
                        },
                        new Categry()
                        {
                            Title = "كشف مصرف او خزينة",
                            ControllerName = nameof(BankAndTreasuryAccountStatementController),
                            Icon = "bank",
                            IsVisible = permissions.BankAndTreasuryAccountStatement,
                            IsActive = !settings.GovernmentShapeBill
                        },
                        new Categry()
                        {
                            Title = "كشف سجل مصرف",
                            ControllerName = nameof(BankAndTreasuryAccountStatementController),
                            Icon = "bank",
                            IsVisible = permissions.BankAndTreasuryAccountStatement,
                            IsActive = settings.GovernmentShapeBill
                        },
                        new Categry()
                        {
                            Title = "كشف حساب اعتماد",
                            ControllerName = nameof(AuthorizationsAccountStatementController),
                            Icon = "gavel",
                            IsVisible = permissions.AuthorizationsAccountStatement,
                            IsActive = !settings.GovernmentShapeBill
                        },
                        new Categry()
                        {
                            Title = "كشف أرصدة التفويضات",
                            ControllerName = nameof(GovernmentAuthorizationsBalanceController),
                            Icon = "file-text",
                            IsVisible = permissions.GovernmentAuthorizationsBalance,
                            IsActive = settings.GovernmentShapeBill
                        },
                        new Categry()
                        {
                            Title = "ميزان المراجعة",
                            ControllerName = nameof(TrialBalanceController),
                            Icon = "balance-scale",
                            IsVisible = permissions.TrialBalance
                        },
                        new Categry()
                        {
                            Title = "دفتر الأستاذ",
                            ControllerName = nameof(LedgerController),
                            Icon = "address-book-o",
                            IsVisible = permissions.Ledger
                        },
                        new Categry()
                        {
                            Title = "الارباح والخسائر",
                            ControllerName = nameof(EarnsAndLossesController),
                            Icon = "address-book-o",
                            IsVisible = permissions.EarnsAndLosses,
                            IsActive = !settings.GovernmentShapeBill
                        },
                        new Categry()
                        {
                            Title = "كشف الايرادات والمصروفات",
                            ControllerName = nameof(EarnsAndLossesController),
                            Icon = "address-book-o",
                            IsVisible = permissions.EarnsAndLosses,
                            IsActive = settings.GovernmentShapeBill
                        },
                        new Categry()
                        {
                            Title = "الحساب الختامي",
                            ControllerName = nameof(FinalAccountStatementController),
                            Icon = "bar-chart",
                            IsVisible = permissions.FinalAccountStatement,
                            IsActive = settings.GovernmentShapeBill
                        },
                        new Categry()
                        {
                            Title = "الميزانية",
                            ControllerName = nameof(EstimatedBudgetController),
                            Icon = "line-chart",
                            IsVisible = permissions.EstimatedBudget
                        },
                        new Categry()
                        {
                            Title = "قائمة الدخل",
                            ControllerName = nameof(IncomeStatementController),
                            Icon = "line-chart",
                            IsVisible = permissions.IncomeStatement
                        },
                        new Categry()
                        {
                            Title = "الميزانية العمومية",
                            ControllerName = nameof(BalanceSheetController),
                            Icon = "line-chart",
                            IsVisible = permissions.BalanceSheet
                        },
                         new Categry()
                        {
                            Title = "تقرير التدفقات المالية",
                            ControllerName = nameof(CashflowstatementController),
                            Icon = "line-chart",
                            IsVisible = permissions.Cashflowstatement
                        },
                    },
                },
                new BaseCategory()
                {
                    Title = "الأصول",
                    Icon = "globe",
                    Categories =
                    {
                        new Categry()
                        {
                            Title = "تصنيفات الأصول",
                            ControllerName = nameof(AssetGroupController),
                            Icon = "bars",
                            IsVisible = permissions.AssetGroup
                        },
                        new Categry()
                        {
                            Title = "الأصول",
                            ControllerName = nameof(AssetController),
                            Icon = "diamond",
                            IsVisible = permissions.Asset
                        },
                        new Categry()
                        {
                            Title = "تقارير الأصول",
                            ControllerName = nameof(AssetReportController),
                            Icon = "file-image-o",
                            IsVisible = permissions.AssetReport
                        },
                    },
                },
            };

            return Categories;
        }
    }
}