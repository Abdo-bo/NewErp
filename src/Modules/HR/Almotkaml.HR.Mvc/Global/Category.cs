using Almotkaml.Extensions;
using Almotkaml.HR.Mvc.Controllers;
using Almotkaml.HR.Mvc.Library;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Resources;
using System.Web.Mvc;

namespace Almotkaml.HR.Mvc.Global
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
        private string _actionName;

        public string ControllerName
        {
            get { return _controllerName; }
            set { _controllerName = value.Replace("Controller", ""); }
        }
        public string ActoinName
        {
            get { return _actionName; }
            set { _actionName = value.Replace("Action", ""); }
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
                ? new ResourceManager(typeof(Resources.Titles)).GetString(resxName)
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
                #region الإعدادات العامة
            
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
                                ActoinName=nameof(SettingController.Index ),
                                Icon = "cog",
                                IsVisible = permissions.Setting,
                            },
                            new Categry()
                            {
                                Title = "بيانات الجهة",
                                ControllerName = nameof(CompanyInfoController),
                                ActoinName=nameof(CompanyInfoController.Index ),
                                Icon = "info",
                                IsVisible = permissions.CompanyInfo,
                            },
                            //new Categry()
                            //{
                            //    Title = "صلاحيات المستخدمين",
                            //    ControllerName = nameof(UserGroupController),
                            //    ActoinName=nameof(UserGroupController.Index ),
                            //    Icon = "users",
                            //    IsVisible = permissions.UserGroup,
                            //},
                            //new Categry()
                            //{
                            //    Title = "إدارة المستخدمين",
                            //    ControllerName = nameof(UserController),
                            //    ActoinName=nameof(UserController.Index ),
                            //    Icon = "user",
                            //    IsVisible = permissions.User,
                            //},
                            //new Categry()
                            //{
                            //    Title = "مراقبة المستخدمين",
                            //    ControllerName = nameof(UserActivityController),
                            //    ActoinName=nameof(UserActivityController.Index ),
                            //    Icon = "eye",
                            //    IsVisible = permissions.UserActivity,
                            //},
                            new Categry()
                            {
                                Title = "النسخ الاحتياطي",
                                ControllerName = nameof(BackUpRestoreController),
                                ActoinName=nameof(BackUpRestoreController.Index ),
                                Icon = "database",
                                IsVisible = permissions.BackUp || permissions.Restore,
                                AddedPermissions = {nameof(permissions.BackUp), nameof(permissions.Restore)}
                            },
                        },
                    },
                    #endregion
                #region إدارة المستخدمين
            
                    new BaseCategory()
                    {
                        Title = "إدارة المستخدمين",
                        Icon = "cogs",
                        Categories =
                        {
                            //new Categry()
                            //{
                            //    Title = "إعدادات المنظومة",
                            //    ControllerName = nameof(SettingController),
                            //    ActoinName=nameof(SettingController.Index ),
                            //    Icon = "cog",
                            //    IsVisible = permissions.Setting,
                            //},
                            //new Categry()
                            //{
                            //    Title = "بيانات الجهة",
                            //    ControllerName = nameof(CompanyInfoController),
                            //    ActoinName=nameof(CompanyInfoController.Index ),
                            //    Icon = "info",
                            //    IsVisible = permissions.CompanyInfo,
                            //},
                            new Categry()
                            {
                                Title = "صلاحيات المستخدمين",
                                ControllerName = nameof(UserGroupController),
                                ActoinName=nameof(UserGroupController.Index ),
                                Icon = "users",
                                IsVisible = permissions.UserGroup,
                            },
                            new Categry()
                            {
                                Title = " المستخدمين",
                                ControllerName = nameof(UserController),
                                ActoinName=nameof(UserController.Index ),
                                Icon = "user",
                                IsVisible = permissions.User,
                            },
                            new Categry()
                            {
                                Title = "مراقبة المستخدمين",
                                ControllerName = nameof(UserActivityController),
                                ActoinName=nameof(UserActivityController.Index ),
                                Icon = "eye",
                                IsVisible = permissions.UserActivity,
                            },
                            //new Categry()
                            //{
                            //    Title = "النسخ الاحتياطي",
                            //    ControllerName = nameof(BackUpRestoreController),
                            //    ActoinName=nameof(BackUpRestoreController.Index ),
                            //    Icon = "database",
                            //    IsVisible = permissions.BackUp || permissions.Restore,
                            //    AddedPermissions = {nameof(permissions.BackUp), nameof(permissions.Restore)}
                            //},
                        },
                    },
                    #endregion
                #region إعدادات البيانات الأساسية
                
                    new BaseCategory()
                    {
                        Title = "إعدادات البيانات الأساسية",
                        Icon = "wrench",
                        Categories =
                        {
                            new Categry()
                            {
                                Title = "الجنسيات",
                                ControllerName = nameof(NationalityController),
                                ActoinName=nameof(NationalityController.Index ),
                                Icon = "address-card",
                                IsVisible = permissions.Nationality,
                            },
                            new Categry()
                            {
                                Title = "البلدان",
                                ControllerName = nameof(CountryController),
                                ActoinName=nameof(CountryController.Index ),
                                Icon = "globe",
                                IsVisible = permissions.Country,
                            },
                            new Categry()
                            {
                                Title = "المدن",
                                ControllerName = nameof(CityController),
                                ActoinName=nameof(CityController.Index ),
                                Icon = "building-o",
                                IsVisible = permissions.City,
                            },
                            new Categry()
                            {
                                Title = "الفرع البلدي",
                                ControllerName = nameof(BranchController),
                                ActoinName=nameof(BranchController.Index ),
                                Icon = "object-group",
                                IsVisible = permissions.Branch,
                            },
                            new Categry()
                            {
                                Title = "المحلة / الشارع",
                                ControllerName = nameof(PlaceController),
                                ActoinName=nameof(PlaceController.Index ),
                                Icon = "share-alt-square",
                                IsVisible = permissions.Place,
                            },
                            new Categry()
                            {
                                Title = "العطل",
                                ControllerName = nameof(HolidayController),
                                ActoinName=nameof(HolidayController.Index ),
                                Icon = "calendar-minus-o",
                                IsVisible = permissions.Holiday,
                            },
                            new Categry()
                            {
                                Title = "أنواع المكافآت",
                                ControllerName = nameof(RewardTypeController),
                                ActoinName=nameof(RewardTypeController.Index ),
                                Icon = "thumbs-o-up",
                                IsVisible = permissions.RewardType,
                            },
                            new Categry()
                            {
                                Title = "أنواع العقوبات",
                                ControllerName = nameof(SanctionTypeController),
                                ActoinName=nameof(SanctionTypeController.Index ),
                                Icon = "thumbs-o-down",
                                IsVisible = permissions.SanctionType,
                            },
                            new Categry()
                            {
                                Title = "أنواع الإجازات",
                                ControllerName = nameof(VacationTypeController),
                                ActoinName=nameof(VacationTypeController.Index ),
                                Icon = "sign-out",
                                IsVisible = permissions.VacationType,
                            },
                            new Categry()
                            {
                                Title = "أنواع الوثائق",
                                ControllerName = nameof(DocumentTypeController),
                                ActoinName=nameof(DocumentTypeController.Index ),
                                Icon = "file-pdf-o",
                                IsVisible = permissions.DocumentType,
                            },
                            new Categry()
                            {
                                Title = "المناصب",
                                ControllerName = nameof(PositionController),
                                ActoinName=nameof(PositionController.Index ),
                                Icon = "fa fa-briefcase",
                                IsVisible = permissions.Position,
                            },

                        },
                    },
                    #endregion
                #region إعدادات الهيكل التنظيمي
                
                    new BaseCategory()
                    {
                        Title = "إعدادات الهيكل التنظيمي",
                        Icon = "puzzle-piece",
                        Categories =
                        {
                            new Categry()
                            {
                                Title = "الفروع",
                                ControllerName = nameof(CenterController),
                                ActoinName=nameof(CenterController.Index ),
                                Icon = "sitemap",
                                IsVisible = permissions.Center,
                            },
                            new Categry()
                            {
                                Title = "الوحدة التنظيمية",
                                ControllerName = nameof(DepartmentController),
                                ActoinName=nameof(DepartmentController.Index ),
                                Icon = "share-alt",
                                IsVisible = permissions.Department,
                            },
                            new Categry()
                            {
                                Title = "الأقسام",
                                ControllerName = nameof(DivisionController),
                                ActoinName=nameof(DivisionController.Index ),
                                Icon = "cubes",
                                IsVisible = permissions.Division,
                            },
                            new Categry()
                            {
                                Title = "الوحدات",
                                ControllerName = nameof(UnitController),
                                ActoinName=nameof(UnitController.Index ),
                                Icon = "cube",
                                IsVisible = permissions.Unit,
                            },

                        },
                    },
                    #endregion
                #region إعدادات البيانات الوظيفية
                
                    new BaseCategory()
                    {
                        Title = "إعدادات البيانات الوظيفية",
                        Icon = "puzzle-piece",
                        Categories =
                        {


                            new Categry()
                            {
                                Title = "المسمى الوظيفي",
                                ControllerName = nameof(JobController),
                                ActoinName=nameof(JobController.Index ),
                                Icon = "briefcase",
                                IsVisible = permissions.Job,
                            },
                            new Categry()
                            {
                                Title = "الوضع الوظيفي",
                                ControllerName = nameof(AdjectiveEmployeeTypeController),
                                ActoinName=nameof(AdjectiveEmployeeTypeController.Index ),
                                Icon = "tags",
                                IsVisible = permissions.AdjectiveEmployeeType,
                            },

                            new Categry()
                            {
                                Title = "الوضع الحالي للموظف",
                                ControllerName = nameof(CurrentSituationController),
                                ActoinName=nameof(CurrentSituationController.Index ),
                                Icon = "hand-o-down",
                                IsVisible = permissions.CurrentSituation,
                            },
                               new Categry()
                            {
                                Title = "اعدادات الترقيات",
                                ControllerName = nameof(PromotionSettingController ),
                                ActoinName=nameof(PromotionSettingController.Index ),
                                Icon = "hand-o-down",
                                IsVisible = permissions.PromotionSetting,
                            },
                        },
                    },
                    #endregion
                #region إعدادات بيانات الملاك الوظيفي
                
                    new BaseCategory()
                    {
                        Title = "إعدادات بيانات الملاك الوظيفي",
                        Icon = "puzzle-piece",
                        Categories =
                        {


                            new Categry()
                            {
                                Title = "نوع الملاك الوظيفي",
                                ControllerName = nameof(StaffingTypeController),
                                ActoinName=nameof(StaffingTypeController.Index ),
                                Icon = "language",
                                IsVisible = permissions.StaffingType,
                            },
                            new Categry()
                            {
                                Title = "التصنيف الوظيفي حسب الملاك",
                                ControllerName = nameof(StaffingController),
                                ActoinName=nameof(StaffingController.Index ),
                                Icon = "compass",
                                IsVisible = permissions.Staffing,
                            },
                             new Categry()
                            {
                                Title = "التصنيف حسب الملاك",
                                ControllerName = nameof(StaffingClassificationController),
                                ActoinName=nameof(StaffingClassificationController.Index ),
                                Icon = "compass",
                                IsVisible = permissions.StaffingClassification,
                            },
                            new Categry()
                            {
                                Title = "التصنيف بحسب قانون العمل",
                                ControllerName = nameof(ClassificationOnWorkController),
                                ActoinName=nameof(ClassificationOnWorkController.Index ),
                                Icon = "list-alt",
                                IsVisible = permissions.ClassificationOnWork,
                            },
                              new Categry()
                            {
                                Title = "التصنيف بحسب لائحة الباحثين",
                                ControllerName = nameof(ClassificationOnSearchingController),
                                ActoinName=nameof(ClassificationOnSearchingController.Index ),
                                Icon = "indent",
                                IsVisible = permissions.ClassificationOnSearching,
                            },

                        },
                    },
                    #endregion
                #region إعدادات البيانات العلمية
                new BaseCategory()
                {
                    Title = "إعدادات البيانات العلمية",
                    Icon = "book",
                    Categories =
                    {
                        new Categry()
                        {
                            Title = "المؤهل العلمي",
                            ControllerName = nameof(QualificationTypeController),
                            ActoinName=nameof(QualificationTypeController.Index ),
                            Icon = "graduation-cap",
                            IsVisible = permissions.QualificationType,
                        },
                        new Categry()
                        {
                            Title = "التخصص الأساسي",
                            ControllerName = nameof(SpecialtyController),
                            ActoinName=nameof(SpecialtyController.Index ),
                            Icon = "magic",
                            IsVisible = permissions.Specialty,
                        },
                        new Categry()
                        {
                            Title = "التخصص الفرعي",
                            ControllerName = nameof(SubSpecialtyController),
                            ActoinName=nameof(SubSpecialtyController.Index ),
                            Icon = "paint-brush",
                            IsVisible = permissions.SubSpecialty,
                        },
                        new Categry()
                        {
                            Title = "التخصص الدقيق",
                            ControllerName = nameof(ExactSpecialtyController),
                            ActoinName=nameof(ExactSpecialtyController.Index ),
                            Icon = "star-o",
                            IsVisible = permissions.ExactSpecialty,
                        },
                    },
                },
                #endregion
                #region إعدادات البيانات المالية
                
                new BaseCategory()
                {
                    Title = "إعدادات البيانات المالية",
                    Icon = "bank",
                    Categories =
                    {
                             new Categry()
                        {
                            Title = "جدول المرتبات",
                            ControllerName = nameof(SalaryUnitController),
                            ActoinName=nameof(SalaryUnitController.Index ),
                            Icon = "newspaper-o",
                            IsVisible = permissions.SalaryUnit,
                        },
                        new Categry()
                        {
                            Title = "المصارف",
                            ControllerName = nameof(BankController),
                            ActoinName=nameof(BankController.Index ),
                            Icon = "university",
                            IsVisible = permissions.Bank,
                        },
                        new Categry()
                        {
                            Title = "فروع المصارف",
                            ControllerName = nameof(BankBranchController),
                            ActoinName=nameof(BankBranchController.Index ),
                            Icon = "share-alt-square",
                            IsVisible = permissions.BankBranch,
                        },
                         new Categry()
                        {
                            Title = "المحاكم",
                            ControllerName = nameof(CourtController),
                            ActoinName=nameof(CourtController.Index ),
                            Icon = "share-alt-square",
                            IsVisible = permissions.Court ,
                        },
                                new Categry()
                        {
                            Title = "اعداد العلاوات والخصميات",
                            ControllerName = nameof(PremiumController),
                            ActoinName=nameof(PremiumController.Index ),
                            Icon = "star",
                            IsVisible = permissions.Premium,
                        },
                    },
                },
                #endregion
                #region شؤون الموظفين
                
                new BaseCategory()
                {
                    Title = "إدارة شؤون الموظفين",
                    Icon = "address-book",
                    Categories =
                    {
                        new Categry()
                        {
                            Title = "الموظفين",
                            ControllerName = nameof(EmployeeController),
                            ActoinName=nameof(EmployeeController.Index ),
                            Icon = "user-circle",
                            IsVisible = permissions.Employee,
                            AddedPermissions =
                            {
                                nameof(Permission.Document),
                                nameof(Permission.Document_Create),
                                nameof(Permission.Document_Edit),
                                nameof(Permission.Document_Delete),
                            }
                        },
                        //  new Categry()
                        //{
                        //    Title = "إدارة الوضع العائلي",
                        //    ControllerName = nameof(EmployeeFamilyController),
                        //    ActoinName=nameof(EmployeeFamilyController.Index ),
                        //    Icon = "pencil-square-o",
                        //    IsVisible = permissions.EmployeeFamily,
                        //},
                      
                //        new Categry()
                //        {
                //            Title = "الدورات التدريبية",
                //            ControllerName = nameof(SelfCourseController),
                //            ActoinName=nameof(SelfCourseController.Index ),
                //            Icon = "street-view",
                //            IsVisible = permissions.SelfCourse,
                //        },
                        new Categry()
                        {
                            Title = "متعاون/منتدب من الجهة",
                            ControllerName = nameof(TransferController),
                            ActoinName=nameof(TransferController.Index ),
                            Icon = "share",
                            IsVisible = permissions.Transfer,
                        },
                        new Categry()
                        {
                            Title = "متعاون/منتدب إلى الجهة",
                            ControllerName = nameof(DelegationController),
                            ActoinName=nameof(DelegationController.Index ),
                            Icon = "handshake-o",
                            IsVisible = permissions.Delegation,
                        },

                                 new Categry()
                        {
                            Title = "صحيفة الدوام",
                            ControllerName = nameof(WorkTimePaperController),
                            ActoinName=nameof(WorkTimePaperController.Index ),
                            Icon = "newspaper-o",
                            IsVisible = permissions.Transfer,
                        },
                        new Categry()
                        {
                            Title = "بطاقة الموظف",
                            ControllerName = nameof(EmployeeCardReportController),
                            ActoinName=nameof(EmployeeCardReportController.Index ),
                            Icon = "fa fa-id-card",
                            IsVisible = permissions.EmployeeCardReport,
                        },
                    },
                },
                #endregion
                #region العمليات
                new BaseCategory()
                {
                    Title = "العمليات",
                    Icon = "recycle",
                    Categories =
                    {
                        //new Categry()
                        //{
                        //    Title = "الموظفين",
                        //    ControllerName = nameof(EmployeeFamilyController),
                        //    ActoinName=nameof(EmployeeFamilyController.Index ),
                        //    Icon = "users",
                        //    IsVisible = permissions.EmployeeFamily,
                        //},
                          new Categry()
                        {
                            Title = "الترقيات",
                            ControllerName = nameof(PromotionsController),
                            ActoinName=nameof(PromotionsController.Index ),
                            Icon = "star",
                            IsVisible = permissions.Promotions,
                        },
                        new Categry()
                        {
                            Title = "الغياب",
                            ControllerName = nameof(AbsenceController),
                            ActoinName = nameof(AbsenceController.Index),
                            Icon = "times",
                            IsVisible = permissions.Absence,
                        },
                        new Categry()
                        {
                            Title = "الإجازات",
                            ControllerName = nameof(VacationController),
                            ActoinName=nameof(VacationController.Index ),
                            Icon = "plane",
                            IsVisible = permissions.Vacation,
                        },
                        new Categry()
                        {
                            Title = "إضافة رصيد الإجازات",
                            ControllerName = nameof(VacationBalancController),
                            ActoinName=nameof(VacationBalancController.Index ),
                            Icon = "plus-square",
                            IsVisible = permissions.Vacation_BalancYear,
                        },
                        new Categry()
                        {
                            Title = "العقوبات",
                            ControllerName = nameof(SanctionController),
                            ActoinName=nameof(SanctionController.Index ),
                            Icon = "thumbs-down",
                            IsVisible = permissions.Sanction,
                        },
                        new Categry()
                        {
                            Title = "المكافآت",
                            ControllerName = nameof(RewardController),
                            ActoinName=nameof(RewardController.Index ),
                            Icon = "thumbs-up",
                            IsVisible = permissions.Reward,
                        },
                        new Categry()
                        {
                            Title = "العمل الإضافي",
                            ControllerName = nameof(ExtraworkController),
                            ActoinName=nameof(ExtraworkController.Index ),
                            Icon = "plus",
                            IsVisible = permissions.Extrawork,
                        },
                        new Categry()
                        {
                            Title = "التقييم السنوي",
                            ControllerName = nameof(EvaluationController),
                            ActoinName = nameof(EvaluationController.Index),
                            Icon = "balance-scale",
                            IsVisible = permissions.Evaluation,
                        },

                        new Categry()
                        {
                            Title = "تنبيه بالمتقاعدين",
                            ControllerName = nameof(RetirementController),
                            ActoinName = nameof(RetirementController.Index),
                            Icon = "unlink",
                            IsVisible = permissions.Retirement,
                        },
                        new Categry()
                        {
                            Title = "إنهاء الخدمة",
                            ControllerName = nameof(EndServicesController),
                            ActoinName = nameof(EndServicesController.Index),
                            Icon = "share-square-o",
                            IsVisible = permissions.EndServices,
                        },
                        new Categry()
                        {
                            Title = "التنقلات الادارية",
                            ControllerName = nameof(TransferHistoryController),
                            ActoinName = nameof(TransferHistoryController.Index),
                            Icon = "sitemap",
                            IsVisible = permissions.TransferHistory,
                        },
                  },
                },
                #endregion
                //#region التدريب
                //new BaseCategory()
                //{
                //    Title = "التدريب",
                //    Icon = "tasks",
                //    Categories =
                //    {
                //        new Categry()
                //        {
                //            Title = "المؤسسات",
                //            ControllerName = nameof(CorporationController),
                //            ActoinName=nameof(CorporationController.Index ),
                //            Icon = "university",
                //            IsVisible = permissions.Corporation,
                //        },
                //        new Categry()
                //        {
                //            Title = "الدورات",
                //            ControllerName = nameof(CourseController),
                //            ActoinName=nameof(CourseController.Index ),
                //            Icon = "tv",
                //            IsVisible = permissions.Course,
                //        },
                //        new Categry()
                //        {
                //            Title = "المدربين",
                //            ControllerName = nameof(CoachController),
                //            ActoinName=nameof(CoachController.Index ),
                //            Icon = "male",
                //            IsVisible = permissions.Coach,
                //        },
                //        new Categry()
                //        {
                //            Title = "حالة التطوير",
                //            ControllerName = nameof(DevelopmentStateController),
                //            ActoinName=nameof(DevelopmentStateController.Index ),
                //            Icon = "line-chart",
                //            IsVisible = permissions.DevelopmentState,
                //        },
                //        new Categry()
                //        {
                //            Title = "المؤهل المطلوب",
                //            ControllerName = nameof(RequestedQualificationController),
                //            ActoinName=nameof(RequestedQualificationController.Index ),
                //            Icon = "mortar-board",
                //            IsVisible = permissions.RequestedQualification,
                //        },

                //        new Categry()
                //        {
                //            Title = "المستوى الاول",
                //            ControllerName = nameof(DevelopmentTypeAController),
                //            ActoinName=nameof(DevelopmentTypeAController.Index ),
                //            Icon = "credit-card",
                //            IsVisible = permissions.DevelopmentTypeA,
                //        },
                //        new Categry()
                //        {
                //            Title = "المستوى الثاني",
                //            ControllerName = nameof(DevelopmentTypeBController),
                //            ActoinName=nameof(DevelopmentTypeBController.Index ),
                //            Icon = "cc-amex",
                //            IsVisible = permissions.DevelopmentTypeB,
                //        },
                //        new Categry()
                //        {
                //            Title = "المستوى الثالث",
                //            ControllerName = nameof(DevelopmentTypeCController),
                //            ActoinName=nameof(DevelopmentTypeCController.Index ),
                //            Icon = "cc-discover",
                //            IsVisible = permissions.DevelopmentTypeC,
                //        },
                //        new Categry()
                //        {
                //            Title = "المستوى الرابع",
                //            ControllerName = nameof(DevelopmentTypeDController),
                //            ActoinName=nameof(DevelopmentTypeDController.Index ),
                //            Icon = "credit-card-alt",
                //            IsVisible = permissions.DevelopmentTypeD,
                //        },
                //        new Categry()
                //        {
                //            Title = "التسجيل",
                //            ControllerName = nameof(TrainingController),
                //            ActoinName=nameof(TrainingController.Index ),
                //            Icon = "file-text",
                //            IsVisible = permissions.Training,
                //        },
                //    },
                //},
                //#endregion
                #region المرتبات
                

                new BaseCategory()
                {
                    Title = "المرتبات",
                    Icon = "money",
                    Categories =
                    {

                        new Categry()
                        {
                            Title = "البيانات المالية",
                            ControllerName = nameof(SalaryInfoController),
                            ActoinName=nameof(SalaryInfoController.Index ),
                            Icon = "file-text-o",
                            IsVisible = permissions.SalaryInfo,
                        },
                    new Categry()
                        {
                            Title = "احتساب مرتبات شهرية",
                            ControllerName = nameof(SalaryController),
                            ActoinName=nameof(SalaryController.Index ),
                            Icon = "credit-card-alt",
                            IsVisible = permissions.Salary,
                        },
                          new Categry()
                        {
                            Title = " احتساب مرتبات منفردة",
                            ControllerName = nameof(HistorySubsendedController),
                            ActoinName=nameof(HistorySubsendedController.Index ),
                            Icon = "credit-card-alt",
                            IsVisible = permissions.HistorySubsended,
                        },

                        new Categry()
                        {
                            Title = "السلف",
                            ControllerName = nameof(AdvancePaymentController),
                            ActoinName=nameof(AdvancePaymentController.Index ),
                            Icon = "envelope-open-o",
                            IsVisible = permissions.AdvancePayment,
                        },
                        new Categry()
                        {
                            Title = "الشهور السابقة",
                            ControllerName = nameof(OldSalaryController),
                            ActoinName=nameof(OldSalaryController.Index ),
                            Icon = "history",
                            IsVisible = permissions.OldSalary,
                        },
                                   new Categry()
                        {
                            Title = "أذنات الصرف",
                            ControllerName = nameof(GovernmentBillSalaryController),
                            ActoinName=nameof(GovernmentBillSalaryController.Index ),
                            Icon = "file-text-o",
                            IsVisible = permissions.GovernmentBillSalary,
                        },
                    },
                },
                #endregion
                #region تقارير الموارد البشرية
                
                new BaseCategory()
                {
                    Title = "تقارير الموارد البشرية",
                    Icon = "file-text-o",
                    Categories =
                    {
                        //new Categry()
                        //{
                        //    Title = "التقرير الحر",
                        //    ControllerName = nameof(EmployeeReportController),
                        //    ActoinName = nameof(EmployeeReportController.Index),
                        //    Icon = "newspaper-o",
                        //    IsVisible = permissions.EmployeeReport
                        //},
                         new Categry()
                        {
                            Title = "تقرير البيانات العلمية",
                            ControllerName = nameof(QualificationsReportController),
                            ActoinName=nameof(QualificationsReportController.Index ),
                            Icon = "bar-chart",
                            IsVisible = permissions.QualificationsReport ,
                        },

                        new Categry()
                        {
                            Title = "إنهاء الخدمة",
                            ControllerName = nameof(SettlementReportController),
                             ActoinName=nameof(SettlementReportController.Index ),
                            Icon = "bar-chart",
                            IsVisible = permissions.SettlementReport,
                        },
                        new Categry()
                        {
                            Title = "الإجازات",
                            ControllerName = nameof(SettlementVacationReportController),
                            ActoinName=nameof(SettlementVacationReportController.Index ),
                            Icon = "bar-chart",
                            IsVisible = permissions.SettlementVacationReport,
                        },
                         new Categry()
                        {
                            Title = "التقرير العام",
                            ControllerName = nameof(SettlementReportPublicEmployeeController),
                            ActoinName=nameof(SettlementReportPublicEmployeeController.Index ),
                            Icon = "bar-chart",
                            IsVisible = permissions.SettlementReportPublicEmployee,
                        },
                           new Categry()
                        {
                            Title = "كشف الوضع الحالي",
                            ControllerName = nameof(SettlementReportCurrentEmployeeController),
                            ActoinName=nameof(SettlementReportCurrentEmployeeController.Index ),
                            Icon = "bar-chart",
                            IsVisible = permissions.SettlementReportCurrentEmployee,
                        },
                        new Categry()
                        {
                            Title = "كشف الغياب والعقوبات",
                            ControllerName = nameof(SettlementAbsenceReportController),
                            ActoinName=nameof(SettlementAbsenceReportController.Index ),
                            Icon = "bar-chart",
                            IsVisible = permissions.SettlementAbsenceReport,
                        },

                      
                        new Categry()
                        {
                            Title = "تنقل الاداري",
                            ControllerName = nameof(TransferHistoryReportController),
                            ActoinName = nameof(TransferHistoryReportController.Index),

                            Icon = "sitemap",
                            IsVisible = permissions.TransferHistoryReport
                        },
                      },
                },
                     #endregion
                #region تقارير الشؤون المالية
                
                new BaseCategory()
                {
                    Title = "تقارير الشؤون المالية",
                    Icon = "file-text-o",
                    Categories =
                    {
                        new Categry()
                        {
                            Title = "التقرير المالي الحر",
                            ControllerName = nameof(SalaryReportController),
                            ActoinName = nameof(SalaryReportController.Index),
                            Icon = "newspaper-o",
                            IsVisible = permissions.SalaryReport
                        },
                         new Categry()
                        {
                            Title = "الكشف التحليلي",
                            ControllerName = nameof(SummaryReportController ),
                            ActoinName = nameof(SummaryReportController.Index),

                            Icon = "newspaper-o",
                            IsVisible = permissions.SummaryReport
                        },
                         new Categry()
                        {
                            Title = "كشف الحافظة المصرفية",
                            ControllerName = nameof(ClipboardBankingReportController ),
                            ActoinName = nameof(ClipboardBankingReportController.Index ),

                            Icon = "newspaper-o",
                            IsVisible = permissions.ClipboardBankingReport
                        },
                           new Categry()
                        {
                            Title = "كشف الضمان الاجتماعي",
                            ControllerName = nameof(SocialSecurityFundReportController),
                            ActoinName = nameof(SocialSecurityFundReportController.Index ),

                            Icon = "newspaper-o",
                            IsVisible = permissions.SocialSecurityFundReport
                        },

                       //new Categry()
                       //{
                       //    Title="تقارير المالية",
                       //     ControllerName = nameof(SalarySettlementReportController ),
                       //     ActoinName=nameof(SalarySettlementReportController.Index ),
                       //     Icon = "newspaper-o",
                       //     IsVisible = permissions.SalarySettlementReport

                       //},
                        new Categry()
                        {
                            Title = "كشف العلاوات والخصميات",
                            ControllerName = nameof(PremiumSettlementReportController),
                            ActoinName=nameof(PremiumSettlementReportController.Index ),
                            Icon = "bar-chart",
                            IsVisible = permissions.PremiumSettlementReport,
                        },
                        new Categry()
                        {
                            Title = "إستمارة المرتبات",
                            ControllerName = nameof(SalariesFormReportController),
                            ActoinName = nameof(SalariesFormReportController.Index),
                            Icon = "newspaper-o",
                            IsVisible = permissions.SalariesFormReport
                        },
                        //new Categry()
                        //{
                        //    Title = "بطاقة المرتب",
                        //    ControllerName = nameof(SalaryCardController),
                        //    ActoinName = nameof(salaryc.Index),

                        //    Icon = "newspaper-o",
                        //    IsVisible = permissions.SalaryCard
                        //},
                        new Categry()
                        {
                            Title = "كشف الضرائب",
                            ControllerName = nameof(TaxReportController),
                            ActoinName = nameof(TaxReportController.Index ),

                            Icon = "newspaper-o",
                            IsVisible = permissions.TaxReport
                        },
                        new Categry()
                        {
                            Title = "كشف التضامن",
                            ControllerName = nameof(SolidarityFundReportController ),
                            ActoinName = nameof(SolidarityFundReportController.Index ),

                            Icon = "newspaper-o",
                            IsVisible = permissions.SolidarityFundReport
                        },
                         new Categry()
                        {
                            Title = "كشف السلف والرواتب المقدمة",
                            ControllerName = nameof(AdvancePaymentReportController),
                            ActoinName=nameof(AdvancePaymentReportController.Index ),
                            Icon = "bar-chart",
                            IsVisible = permissions.AdvancePaymentReport,
                            },
                          new Categry()
                        {
                            Title = "كشف النفقة الشرعية",
                            ControllerName = nameof(AlimonyReportController ),
                            ActoinName = nameof(AlimonyReportController.Index),

                            Icon = "newspaper-o",
                            IsVisible = permissions.AlimonyReport
                        },

                              new Categry()
                        {
                            Title = "تقارير انهاء الخدمة",
                            ControllerName = nameof(EndServicesReportController  ),
                            ActoinName = nameof(EndServicesReportController.Index),

                            Icon = "newspaper-o",
                            IsVisible = permissions.EndServicesReport
                        },
                                  new Categry()
                        {
                            Title = "تقارير  المرتبات الموقوفة",
                            ControllerName = nameof(SalariesSubundedReportController),
                            ActoinName = nameof(SalariesSubundedReportController.Index),

                            Icon = "newspaper-o",
                            IsVisible = permissions.Salary
                        },
                              new Categry()
                        {
                            Title = "كشف صحائف الدوام",
                            ControllerName = nameof(TimesheetReportController),
                            ActoinName = nameof(TimesheetReportController.Index),

                            Icon = "newspaper-o",
                            IsVisible = permissions.SettlementAbsenceReport
                        },
                    },
                },
                #endregion
                //#region الإعدادات العامة
            
                //    new BaseCategory()
                //    {
                //        Title = "الإعدادات العامة",
                //        Icon = "cogs",
                //        Categories =
                //        {
                //            new Categry()
                //            {
                //                Title = "إعدادات المنظومة",
                //                ControllerName = nameof(SettingController),
                //                ActoinName=nameof(SettingController.Index ),
                //                Icon = "cog",
                //                IsVisible = permissions.Setting,
                //            },
                //            new Categry()
                //            {
                //                Title = "بيانات الجهة",
                //                ControllerName = nameof(CompanyInfoController),
                //                ActoinName=nameof(CompanyInfoController.Index ),
                //                Icon = "info",
                //                IsVisible = permissions.CompanyInfo,
                //            },

                //            new Categry()
                //            {
                //                Title = "النسخ الاحتياطي",
                //                ControllerName = nameof(BackUpRestoreController),
                //                ActoinName=nameof(BackUpRestoreController.Index ),
                //                Icon = "database",
                //                IsVisible = permissions.BackUp || permissions.Restore,
                //                AddedPermissions = {nameof(permissions.BackUp), nameof(permissions.Restore)}
                //            },
                //        },
                //    },
                //    #endregion
                //#region إدارة المستخدمين
            
                //    new BaseCategory()
                //    {
                //        Title = "إدارة المستخدمين",
                //        Icon = "cogs",
                //        Categories =
                //        {
                
                //            new Categry()
                //            {
                //                Title = "صلاحيات المستخدمين",
                //                ControllerName = nameof(UserGroupController),
                //                ActoinName=nameof(UserGroupController.Index ),
                //                Icon = "users",
                //                IsVisible = permissions.UserGroup,
                //            },
                //            new Categry()
                //            {
                //                Title = " المستخدمين",
                //                ControllerName = nameof(UserController),
                //                ActoinName=nameof(UserController.Index ),
                //                Icon = "user",
                //                IsVisible = permissions.User,
                //            },
                //            new Categry()
                //            {
                //                Title = "مراقبة المستخدمين",
                //                ControllerName = nameof(UserActivityController),
                //                ActoinName=nameof(UserActivityController.Index ),
                //                Icon = "eye",
                //                IsVisible = permissions.UserActivity,
                //            },

                //        },
                //    },
                //    #endregion
                //#region إعدادات البيانات الأساسية
                
                //    new BaseCategory()
                //    {
                //        Title = "إعدادات البيانات الأساسية",
                //        Icon = "wrench",
                //        Categories =
                //        {
                //            new Categry()
                //            {
                //                Title = "الجنسيات",
                //                ControllerName = nameof(NationalityController),
                //                ActoinName=nameof(NationalityController.Index ),
                //                Icon = "address-card",
                //                IsVisible = permissions.Nationality,
                //            },
                //            new Categry()
                //            {
                //                Title = "البلدان",
                //                ControllerName = nameof(CountryController),
                //                ActoinName=nameof(CountryController.Index ),
                //                Icon = "globe",
                //                IsVisible = permissions.Country,
                //            },
                //            new Categry()
                //            {
                //                Title = "المدن",
                //                ControllerName = nameof(CityController),
                //                ActoinName=nameof(CityController.Index ),
                //                Icon = "building-o",
                //                IsVisible = permissions.City,
                //            },
                //            new Categry()
                //            {
                //                Title = "الفرع البلدي",
                //                ControllerName = nameof(BranchController),
                //                ActoinName=nameof(BranchController.Index ),
                //                Icon = "object-group",
                //                IsVisible = permissions.Branch,
                //            },
                //            new Categry()
                //            {
                //                Title = "المحلة / الشارع",
                //                ControllerName = nameof(PlaceController),
                //                ActoinName=nameof(PlaceController.Index ),
                //                Icon = "share-alt-square",
                //                IsVisible = permissions.Place,
                //            },
                //            new Categry()
                //            {
                //                Title = "العطل",
                //                ControllerName = nameof(HolidayController),
                //                ActoinName=nameof(HolidayController.Index ),
                //                Icon = "calendar-minus-o",
                //                IsVisible = permissions.Holiday,
                //            },
                //            new Categry()
                //            {
                //                Title = "أنواع المكافآت",
                //                ControllerName = nameof(RewardTypeController),
                //                ActoinName=nameof(RewardTypeController.Index ),
                //                Icon = "thumbs-o-up",
                //                IsVisible = permissions.RewardType,
                //            },
                //            new Categry()
                //            {
                //                Title = "أنواع العقوبات",
                //                ControllerName = nameof(SanctionTypeController),
                //                ActoinName=nameof(SanctionTypeController.Index ),
                //                Icon = "thumbs-o-down",
                //                IsVisible = permissions.SanctionType,
                //            },
                //            new Categry()
                //            {
                //                Title = "أنواع الإجازات",
                //                ControllerName = nameof(VacationTypeController),
                //                ActoinName=nameof(VacationTypeController.Index ),
                //                Icon = "sign-out",
                //                IsVisible = permissions.VacationType,
                //            },
                //            new Categry()
                //            {
                //                Title = "أنواع الوثائق",
                //                ControllerName = nameof(DocumentTypeController),
                //                ActoinName=nameof(DocumentTypeController.Index ),
                //                Icon = "file-pdf-o",
                //                IsVisible = permissions.DocumentType,
                //            },
                           

                //        },
                //    },
                //    #endregion
                //#region إعدادات الهيكل التنظيمي
                
                //    new BaseCategory()
                //    {
                //        Title = "إعدادات الهيكل التنظيمي",
                //        Icon = "puzzle-piece",
                //        Categories =
                //        {
                //            new Categry()
                //            {
                //                Title = "الوحدات التنظيمية",
                //                ControllerName = nameof(CenterController),
                //                ActoinName=nameof(CenterController.Index ),
                //                Icon = "sitemap",
                //                IsVisible = permissions.Center,
                //            },
                //            new Categry()
                //            {
                //                Title = "الإدارات / المكاتب",
                //                ControllerName = nameof(DepartmentController),
                //                ActoinName=nameof(DepartmentController.Index ),
                //                Icon = "share-alt",
                //                IsVisible = permissions.Department,
                //            },
                //            new Categry()
                //            {
                //                Title = "الأقسام",
                //                ControllerName = nameof(DivisionController),
                //                ActoinName=nameof(DivisionController.Index ),
                //                Icon = "cubes",
                //                IsVisible = permissions.Division,
                //            },
                //            new Categry()
                //            {
                //                Title = "الوحدات",
                //                ControllerName = nameof(UnitController),
                //                ActoinName=nameof(UnitController.Index ),
                //                Icon = "cube",
                //                IsVisible = permissions.Unit,
                //            },

                //        },
                //    },
                //    #endregion
                //#region إعدادات البيانات الوظيفية
                
                //    new BaseCategory()
                //    {
                //        Title = "إعدادات البيانات الوظيفية",
                //        Icon = "puzzle-piece",
                //        Categories =
                //        {


                //            new Categry()
                //            {
                //                Title = "المسمى الوظيفي",
                //                ControllerName = nameof(JobController),
                //                ActoinName=nameof(JobController.Index ),
                //                Icon = "briefcase",
                //                IsVisible = permissions.Job,
                //            },
                //            new Categry()
                //            {
                //                Title = "الوضع الوظيفي",
                //                ControllerName = nameof(AdjectiveEmployeeTypeController),
                //                ActoinName=nameof(AdjectiveEmployeeTypeController.Index ),
                //                Icon = "tags",
                //                IsVisible = permissions.AdjectiveEmployeeType,
                //            },

                //            new Categry()
                //            {
                //                Title = "الوضع الحالي للموظف",
                //                ControllerName = nameof(CurrentSituationController),
                //                ActoinName=nameof(CurrentSituationController.Index ),
                //                Icon = "hand-o-down",
                //                IsVisible = permissions.CurrentSituation,
                //            },
                //             new Categry()
                //            {
                //                Title = "اعدادات الترقيات",
                //                ControllerName = nameof(PromotionSettingController ),
                //                ActoinName=nameof(PromotionSettingController.Index ),
                //                Icon = "hand-o-down",
                //                IsVisible = permissions.PromotionSetting,
                //            },
                //              new Categry()
                //            {
                //                Title = "المناصب",
                //                ControllerName = nameof(PositionController),
                //                ActoinName=nameof(PositionController.Index ),
                //                Icon = "fa fa-briefcase",
                //                IsVisible = permissions.Position,
                //            },
                //        },
                //    },
                //    #endregion
                //#region إعدادات بيانات الملاك الوظيفي
                
                //    new BaseCategory()
                //    {
                //        Title = "إعدادات بيانات الملاك الوظيفي",
                //        Icon = "puzzle-piece",
                //        Categories =
                //        {


                //            new Categry()
                //            {
                //                Title = "نوع الملاك الوظيفي",
                //                ControllerName = nameof(StaffingTypeController),
                //                ActoinName=nameof(StaffingTypeController.Index ),
                //                Icon = "language",
                //                IsVisible = permissions.StaffingType,
                //            },
                //            new Categry()
                //            {
                //                Title = "التصنيف الوظيفي حسب الملاك",
                //                ControllerName = nameof(StaffingController),
                //                ActoinName=nameof(StaffingController.Index ),
                //                Icon = "compass",
                //                IsVisible = permissions.Staffing,
                //            },
                //             new Categry()
                //            {
                //                Title = "التصنيف حسب الملاك",
                //                ControllerName = nameof(StaffingClassificationController),
                //                ActoinName=nameof(StaffingClassificationController.Index ),
                //                Icon = "compass",
                //                IsVisible = permissions.StaffingClassification,
                //            },
                //            new Categry()
                //            {
                //                Title = "التصنيف بحسب قانون العمل",
                //                ControllerName = nameof(ClassificationOnWorkController),
                //                ActoinName=nameof(ClassificationOnWorkController.Index ),
                //                Icon = "list-alt",
                //                IsVisible = permissions.ClassificationOnWork,
                //            },
                //              new Categry()
                //            {
                //                Title = "التصنيف بحسب لائحة الباحثين",
                //                ControllerName = nameof(ClassificationOnSearchingController),
                //                ActoinName=nameof(ClassificationOnSearchingController.Index ),
                //                Icon = "indent",
                //                IsVisible = permissions.ClassificationOnSearching,
                //            },

                //        },
                //    },
                //    #endregion
                //#region إعدادات البيانات العلمية
                //new BaseCategory()
                //{
                //    Title = "إعدادات البيانات العلمية",
                //    Icon = "book",
                //    Categories =
                //    {
                //        new Categry()
                //        {
                //            Title = "المؤهل العلمي",
                //            ControllerName = nameof(QualificationTypeController),
                //            ActoinName=nameof(QualificationTypeController.Index ),
                //            Icon = "graduation-cap",
                //            IsVisible = permissions.QualificationType,
                //        },
                //        new Categry()
                //        {
                //            Title = "التخصص الأساسي",
                //            ControllerName = nameof(SpecialtyController),
                //            ActoinName=nameof(SpecialtyController.Index ),
                //            Icon = "magic",
                //            IsVisible = permissions.Specialty,
                //        },
                //        new Categry()
                //        {
                //            Title = "التخصص الفرعي",
                //            ControllerName = nameof(SubSpecialtyController),
                //            ActoinName=nameof(SubSpecialtyController.Index ),
                //            Icon = "paint-brush",
                //            IsVisible = permissions.SubSpecialty,
                //        },
                //        new Categry()
                //        {
                //            Title = "التخصص الدقيق",
                //            ControllerName = nameof(ExactSpecialtyController),
                //            ActoinName=nameof(ExactSpecialtyController.Index ),
                //            Icon = "star-o",
                //            IsVisible = permissions.ExactSpecialty,
                //        },
                //    },
                //},
                //#endregion
                //#region إعدادات البيانات المالية
                
                //new BaseCategory()
                //{
                //    Title = "إعدادات البيانات المالية",
                //    Icon = "bank",
                //    Categories =
                //    {
                //             new Categry()
                //        {
                //            Title = "جدول المرتبات",
                //            ControllerName = nameof(SalaryUnitController),
                //            ActoinName=nameof(SalaryUnitController.Index ),
                //            Icon = "newspaper-o",
                //            IsVisible = permissions.SalaryUnit,
                //        },
                //        new Categry()
                //        {
                //            Title = "المصارف",
                //            ControllerName = nameof(BankController),
                //            ActoinName=nameof(BankController.Index ),
                //            Icon = "university",
                //            IsVisible = permissions.Bank,
                //        },
                //        new Categry()
                //        {
                //            Title = "فروع المصارف",
                //            ControllerName = nameof(BankBranchController),
                //            ActoinName=nameof(BankBranchController.Index ),
                //            Icon = "share-alt-square",
                //            IsVisible = permissions.BankBranch,
                //        },
                //         new Categry()
                //        {
                //            Title = "المحاكم",
                //            ControllerName = nameof(CourtController),
                //            ActoinName=nameof(CourtController.Index ),
                //            Icon = "share-alt-square",
                //            IsVisible = permissions.Court ,
                //        },
                //                new Categry()
                //        {
                //            Title = "اعداد العلاوات والخصميات",
                //            ControllerName = nameof(PremiumController),
                //            ActoinName=nameof(PremiumController.Index ),
                //            Icon = "star",
                //            IsVisible = permissions.Premium,
                //        },
                //    },
                //},
                //#endregion
                //#region شؤون الموظفين
                
                //new BaseCategory()
                //{
                //    Title = "إدارة شؤون الموظفين",
                //    Icon = "address-book",
                //    Categories =
                //    {
                //        new Categry()
                //        {
                //            Title = "الموظفين",
                //            ControllerName = nameof(EmployeeController),
                //            ActoinName=nameof(EmployeeController.Index ),
                //            Icon = "user-circle",
                //            IsVisible = permissions.Employee,
                //            AddedPermissions =
                //            {
                //                nameof(Permission.Document),
                //                nameof(Permission.Document_Create),
                //                nameof(Permission.Document_Edit),
                //                nameof(Permission.Document_Delete),
                //            }
                //        },
  
                //        new Categry()
                //        {
                //            Title = "متعاون/منتدب من الجهة",
                //            ControllerName = nameof(TransferController),
                //            ActoinName=nameof(TransferController.Index ),
                //            Icon = "share",
                //            IsVisible = permissions.Transfer,
                //        },
                //        new Categry()
                //        {
                //            Title = "متعاون/منتدب إلى الجهة",
                //            ControllerName = nameof(DelegationController),
                //            ActoinName=nameof(DelegationController.Index ),
                //            Icon = "handshake-o",
                //            IsVisible = permissions.Delegation,
                //        },

                //                 new Categry()
                //        {
                //            Title = "صحيفة الدوام",
                //            ControllerName = nameof(WorkTimePaperController),
                //            ActoinName=nameof(WorkTimePaperController.Index ),
                //            Icon = "newspaper-o",
                //            IsVisible = permissions.Transfer,
                //        },
                //        new Categry()
                //        {
                //            Title = "بطاقة الموظف",
                //            ControllerName = nameof(EmployeeCardReportController),
                //            ActoinName=nameof(EmployeeCardReportController.Index ),
                //            Icon = "fa fa-id-card",
                //            IsVisible = permissions.EmployeeCardReport,
                //        },
                //    },
                //},
                //#endregion
                //#region العمليات
                //new BaseCategory()
                //{
                //    Title = "العمليات",
                //    Icon = "recycle",
                //    Categories =
                //    {
                //          new Categry()
                //        {
                //            Title = "الترقيات",
                //            ControllerName = nameof(PromotionsController),
                //            ActoinName=nameof(PromotionsController.Index ),
                //            Icon = "star",
                //            IsVisible = permissions.Promotions,
                //        },
                //        new Categry()
                //        {
                //            Title = "الغياب",
                //            ControllerName = nameof(AbsenceController),
                //            ActoinName = nameof(AbsenceController.Index),
                //            Icon = "times",
                //            IsVisible = permissions.Absence,
                //        },
                //        new Categry()
                //        {
                //            Title = "الإجازات",
                //            ControllerName = nameof(VacationController),
                //            ActoinName=nameof(VacationController.Index ),
                //            Icon = "plane",
                //            IsVisible = permissions.Vacation,
                //        },
                //        new Categry()
                //        {
                //            Title = "إضافة رصيد الإجازات",
                //            ControllerName = nameof(VacationBalancController),
                //            ActoinName=nameof(VacationBalancController.Index ),
                //            Icon = "plus-square",
                //            IsVisible = permissions.Vacation_BalancYear,
                //        },
                //        new Categry()
                //        {
                //            Title = "العقوبات",
                //            ControllerName = nameof(SanctionController),
                //            ActoinName=nameof(SanctionController.Index ),
                //            Icon = "thumbs-down",
                //            IsVisible = permissions.Sanction,
                //        },
                //        new Categry()
                //        {
                //            Title = "المكافآت",
                //            ControllerName = nameof(RewardController),
                //            ActoinName=nameof(RewardController.Index ),
                //            Icon = "thumbs-up",
                //            IsVisible = permissions.Reward,
                //        },
                //        new Categry()
                //        {
                //            Title = "العمل الإضافي",
                //            ControllerName = nameof(ExtraworkController),
                //            ActoinName=nameof(ExtraworkController.Index ),
                //            Icon = "plus",
                //            IsVisible = permissions.Extrawork,
                //        },
                //        new Categry()
                //        {
                //            Title = "التقييم السنوي",
                //            ControllerName = nameof(EvaluationController),
                //            ActoinName = nameof(EvaluationController.Index),
                //            Icon = "balance-scale",
                //            IsVisible = permissions.Evaluation,
                //        },
                //        new Categry()
                //        {
                //            Title = "تسوية الوضع",
                //            ControllerName = nameof(SituationResolveJobController),
                //            ActoinName=nameof(SituationResolveJobController.Index ),
                //            Icon = "gavel",
                //            IsVisible = permissions.SituationResolveJob,
                //        },
                //        new Categry()
                //        {
                //            Title = "تنبيه بالمتقاعدين",
                //            ControllerName = nameof(RetirementController),
                //            ActoinName = nameof(RetirementController.Index),
                //            Icon = "unlink",
                //            IsVisible = permissions.Retirement,
                //        },
                //        new Categry()
                //        {
                //            Title = "إنهاء الخدمة",
                //            ControllerName = nameof(EndServicesController),
                //            ActoinName = nameof(EndServicesController.Index),
                //            Icon = "share-square-o",
                //            IsVisible = permissions.EndServices,
                //        },
                //        new Categry()
                //        {
                //            Title = "التنقلات الادارية",
                //            ControllerName = nameof(TransferHistoryController),
                //            ActoinName = nameof(TransferHistoryController.Index),
                //            Icon = "sitemap",
                //            IsVisible = permissions.TransferHistory,
                //        },
                //  },
                //},
                //#endregion
                //#region التدريب
                //new BaseCategory()
                //{
                //    Title = "التدريب",
                //    Icon = "tasks",
                //    Categories =
                //    {
                //        new Categry()
                //        {
                //            Title = "المؤسسات",
                //            ControllerName = nameof(CorporationController),
                //            ActoinName=nameof(CorporationController.Index ),
                //            Icon = "university",
                //            IsVisible = permissions.Corporation,
                //        },
                //        new Categry()
                //        {
                //            Title = "الدورات",
                //            ControllerName = nameof(CourseController),
                //            ActoinName=nameof(CourseController.Index ),
                //            Icon = "tv",
                //            IsVisible = permissions.Course,
                //        },
                //        new Categry()
                //        {
                //            Title = "المدربين",
                //            ControllerName = nameof(CoachController),
                //            ActoinName=nameof(CoachController.Index ),
                //            Icon = "male",
                //            IsVisible = permissions.Coach,
                //        },
                //        new Categry()
                //        {
                //            Title = "حالة التطوير",
                //            ControllerName = nameof(DevelopmentStateController),
                //            ActoinName=nameof(DevelopmentStateController.Index ),
                //            Icon = "line-chart",
                //            IsVisible = permissions.DevelopmentState,
                //        },
                //        new Categry()
                //        {
                //            Title = "المؤهل المطلوب",
                //            ControllerName = nameof(RequestedQualificationController),
                //            ActoinName=nameof(RequestedQualificationController.Index ),
                //            Icon = "mortar-board",
                //            IsVisible = permissions.RequestedQualification,
                //        },

                //        new Categry()
                //        {
                //            Title = "المستوى الاول",
                //            ControllerName = nameof(DevelopmentTypeAController),
                //            ActoinName=nameof(DevelopmentTypeAController.Index ),
                //            Icon = "credit-card",
                //            IsVisible = permissions.DevelopmentTypeA,
                //        },
                //        new Categry()
                //        {
                //            Title = "المستوى الثاني",
                //            ControllerName = nameof(DevelopmentTypeBController),
                //            ActoinName=nameof(DevelopmentTypeBController.Index ),
                //            Icon = "cc-amex",
                //            IsVisible = permissions.DevelopmentTypeB,
                //        },
                //        new Categry()
                //        {
                //            Title = "المستوى الثالث",
                //            ControllerName = nameof(DevelopmentTypeCController),
                //            ActoinName=nameof(DevelopmentTypeCController.Index ),
                //            Icon = "cc-discover",
                //            IsVisible = permissions.DevelopmentTypeC,
                //        },
                //        new Categry()
                //        {
                //            Title = "المستوى الرابع",
                //            ControllerName = nameof(DevelopmentTypeDController),
                //            ActoinName=nameof(DevelopmentTypeDController.Index ),
                //            Icon = "credit-card-alt",
                //            IsVisible = permissions.DevelopmentTypeD,
                //        },
                //        new Categry()
                //        {
                //            Title = "التسجيل",
                //            ControllerName = nameof(TrainingController),
                //            ActoinName=nameof(TrainingController.Index ),
                //            Icon = "file-text",
                //            IsVisible = permissions.Training,
                //        },
                //    },
                //},
                //#endregion
                //#region المرتبات
                

                //new BaseCategory()
                //{
                //    Title = "المرتبات",
                //    Icon = "money",
                //    Categories =
                //    {

                //        new Categry()
                //        {
                //            Title = "البيانات المالية",
                //            ControllerName = nameof(SalaryInfoController),
                //            ActoinName=nameof(SalaryInfoController.Index ),
                //            Icon = "file-text-o",
                //            IsVisible = permissions.SalaryInfo,
                //        },
                //    new Categry()
                //        {
                //            Title = "احتساب مرتبات شهرية",
                //            ControllerName = nameof(SalaryController),
                //            ActoinName=nameof(SalaryController.Index ),
                //            Icon = "credit-card-alt",
                //            IsVisible = permissions.Salary,
                //        },
                //          new Categry()
                //        {
                //            Title = " احتساب مرتبات منفردة",
                //            ControllerName = nameof(HistorySubsendedController),
                //            ActoinName=nameof(HistorySubsendedController.Index ),
                //            Icon = "credit-card-alt",
                //            IsVisible = permissions.HistorySubsended,
                //        },

                //        new Categry()
                //        {
                //            Title = "السلف",
                //            ControllerName = nameof(AdvancePaymentController),
                //            ActoinName=nameof(AdvancePaymentController.Index ),
                //            Icon = "envelope-open-o",
                //            IsVisible = permissions.AdvancePayment,
                //        },
                //        new Categry()
                //        {
                //            Title = "الشهور السابقة",
                //            ControllerName = nameof(OldSalaryController),
                //            ActoinName=nameof(OldSalaryController.Index ),
                //            Icon = "history",
                //            IsVisible = permissions.Salary_OldSalary,
                //        },
                //        new Categry()
                //        {
                //            Title = "أذ,نات الصرف",
                //            ControllerName = nameof(GovernmentBillSalaryController),
                //            ActoinName=nameof(GovernmentBillSalaryController.Index ),
                //            Icon = "file-text-o",
                //            IsVisible = permissions.GovernmentBillSalary,
                //        },
                //    },
                //},
                //#endregion
                //#region تقارير الموارد البشرية
                
                //new BaseCategory()
                //{
                //    Title = "تقارير الموارد البشرية",
                //    Icon = "file-text-o",
                //    Categories =
                //    {
                //        new Categry()
                //        {
                //            Title = "التقرير الحر",
                //            ControllerName = nameof(EmployeeReportController),
                //            ActoinName = nameof(EmployeeReportController.Index),
                //            Icon = "newspaper-o",
                //            IsVisible = permissions.EmployeeReport
                //        },
                //         new Categry()
                //        {
                //            Title = "تقرير البيانات العلمية",
                //            ControllerName = nameof(QualificationsReportController),
                //            ActoinName=nameof(QualificationsReportController.Index ),
                //            Icon = "bar-chart",
                //            IsVisible = permissions.Employee  ,
                //        },

                //        new Categry()
                //        {
                //            Title = "إنهاء الخدمة",
                //            ControllerName = nameof(SettlementReportController),
                //             ActoinName=nameof(SettlementReportController.Index ),
                //            Icon = "bar-chart",
                //            IsVisible = permissions.SettlementReport,
                //        },
                //        new Categry()
                //        {
                //            Title = "الإجازات",
                //            ControllerName = nameof(SettlementVacationReportController),
                //            ActoinName=nameof(SettlementVacationReportController.Index ),
                //            Icon = "bar-chart",
                //            IsVisible = permissions.SettlementVacationReport,
                //        },
                //         new Categry()
                //        {
                //            Title = "التقرير العام",
                //            ControllerName = nameof(SettlementReportPublicEmployeeController),
                //            ActoinName=nameof(SettlementReportPublicEmployeeController.Index ),
                //            Icon = "bar-chart",
                //            IsVisible = permissions.SettlementAbsenceReport,
                //        },
                //           new Categry()
                //        {
                //            Title = "كشف الوضع الحالي",
                //            ControllerName = nameof(SettlementReportCurrentEmployeeController),
                //            ActoinName=nameof(SettlementReportCurrentEmployeeController.Index ),
                //            Icon = "bar-chart",
                //            IsVisible = permissions.SettlementAbsenceReport,
                //        },
                //        new Categry()
                //        {
                //            Title = "كشف الغياب والعقوبات",
                //            ControllerName = nameof(SettlementAbsenceReportController),
                //            ActoinName=nameof(SettlementAbsenceReportController.Index ),
                //            Icon = "bar-chart",
                //            IsVisible = permissions.SettlementAbsenceReport,
                //        },

                //        new Categry()
                //        {
                //            Title = "كشف التنقلات الإدارية",
                //            ControllerName = nameof(TransferHistoryReportController),
                //            ActoinName = nameof(TransferHistoryReportController.Index),

                //            Icon = "sitemap",
                //            IsVisible = permissions.TransferHistoryReport
                //        },
                      
                //    },
                //},
                //#endregion
                //#region تقارير الشؤون المالية
                
                //new BaseCategory()
                //{
                //    Title = "تقارير الشؤون المالية",
                //    Icon = "file-text-o",
                //    Categories =
                //    {
                //        new Categry()
                //        {
                //            Title = "التقرير المالي الحر",
                //            ControllerName = nameof(SalaryController),
                //            ActoinName = nameof(SalaryController.IndexSalaryReport),
                //            Icon = "newspaper-o",
                //            IsVisible = permissions.Salary
                //        },
                //         new Categry()
                //        {
                //            Title = "الكشف التحليلي",
                //            ControllerName = nameof(SummaryReportController ),
                //            ActoinName = nameof(SummaryReportController.Index),

                //            Icon = "newspaper-o",
                //            IsVisible = permissions.Salary
                //        },
                //         new Categry()
                //        {
                //            Title = "كشف الحافظة المصرفية",
                //            ControllerName = nameof(ClipboardBankingReportController ),
                //            ActoinName = nameof(ClipboardBankingReportController.Index ),

                //            Icon = "newspaper-o",
                //            IsVisible = permissions.Salary
                //        },
                //              new Categry()
                //        {
                //            Title = "كشف ملخص الحوافظ ",
                //            ControllerName = nameof(AbstractClipboardBankingReportController ),
                //            ActoinName = nameof(AbstractClipboardBankingReportController.Index),

                //            Icon = "newspaper-o",
                //            IsVisible = permissions.Salary
                //        },
                //           new Categry()
                //        {
                //            Title = "كشف الضمان الاجتماعي",
                //            ControllerName = nameof(SocialSecurityFundReportController),
                //            ActoinName = nameof(SocialSecurityFundReportController.Index ),

                //            Icon = "newspaper-o",
                //            IsVisible = permissions.Salary
                //        },

                //       new Categry()
                //       {
                //           Title="تقارير المالية",
                //            ControllerName = nameof(SalarySettlementReportController ),
                //            ActoinName=nameof(SalarySettlementReportController.Index ),
                //            Icon = "newspaper-o",
                //            IsVisible = false,

                //       },
                //        new Categry()
                //        {
                //            Title = " العلاوات",
                //            ControllerName = nameof(PremiumSettlementReportController),
                //            ActoinName=nameof(PremiumSettlementReportController.Index ),
                //            Icon = "bar-chart",
                //            IsVisible = permissions.PremiumSettlementReport,
                //        },
                //        new Categry()
                //        {
                //            Title = "إستمارة المرتبات",
                //            ControllerName = nameof(SalariesFormReportController),
                //            ActoinName = nameof(SalariesFormReportController.Index),
                //            Icon = "newspaper-o",
                //            IsVisible = permissions.SalariesFormReport
                //        },
                //        new Categry()
                //        {
                //            Title = "شهادة المرتب",
                //            ControllerName = nameof(SalaryCertificateReportController),
                //            ActoinName = nameof(SalaryCertificateReportController.Index),
                //            Icon = "newspaper-o",
                //            IsVisible = permissions.SalaryCertificateReport
                //        },
                //        new Categry()
                //        {
                //            Title = "كشف الضرائب",
                //            ControllerName = nameof(TaxReportController),
                //            ActoinName = nameof(TaxReportController.Index ),

                //            Icon = "newspaper-o",
                //            IsVisible = permissions.Salary
                //        },
                //        new Categry()
                //        {
                //            Title = "كشف التضامن",
                //            ControllerName = nameof(SolidarityFundReportController ),
                //            ActoinName = nameof(SolidarityFundReportController.Index ),

                //            Icon = "newspaper-o",
                //            IsVisible = permissions.Salary
                //        },
                //         new Categry()
                //        {
                //            Title = "كشف السلف ",
                //            ControllerName = nameof(AdvancePaymentReportController),
                //            ActoinName=nameof(AdvancePaymentReportController.Index ),
                //            Icon = "bar-chart",
                //            IsVisible = permissions.AdvancePaymentReport,
                //            },
                //         new Categry()
                //        {
                //            Title = "كشف النفقة الشرعية",
                //            ControllerName = nameof(AlimonyReportController ),
                //            ActoinName = nameof(AlimonyReportController.Index),

                //            Icon = "newspaper-o",
                //            IsVisible = permissions.Salary
                //        },
                //          new Categry()
                //        {
                //            Title = "تقارير انهاء الخدمة",
                //            ControllerName = nameof(EndServicesReportController  ),
                //            ActoinName = nameof(EndServicesReportController.Index),

                //            Icon = "newspaper-o",
                //            IsVisible = permissions.Salary
                //        },
                          
                //          new Categry()
                //        {
                //            Title = "تقارير  المرتبات الموقوفة",
                //            ControllerName = nameof(SalariesSubundedReportController),
                //            ActoinName = nameof(SalariesSubundedReportController.Index),

                //            Icon = "newspaper-o",
                //            IsVisible = permissions.Salary
                //        },
                //                                    new Categry()
                //        {
                //            Title = "كشف صحائف الدوام",
                //            ControllerName = nameof(TimesheetReportController),
                //            ActoinName = nameof(TimesheetReportController.Index),

                //            Icon = "newspaper-o",
                //            IsVisible = permissions.SettlementAbsenceReport
                //        },

                //    },
                //},
                //#endregion
            };

            return Categories;
        }
    }

}