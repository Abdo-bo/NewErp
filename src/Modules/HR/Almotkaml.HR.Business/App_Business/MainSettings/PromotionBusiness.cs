using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using Almotkaml.HR.Repository;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class PromotionBusiness : Business, IPromotionBusiness
    {
        public PromotionBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Promotions && permission;
        public PromotionModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions_Create))
                return Null<PromotionModel>(RequestState.NoPermission);

            var DegreeList = UnitOfWork.SalaryUnits.GetBySalayClassification(SalayClassification.Default).ToList();
            var ClampDegreeList = UnitOfWork.SalaryUnits.GetBySalayClassification(SalayClassification.Clamp ).ToList();
            var promotionGrid = new List<PromotionGridRow>();
            var grid = UnitOfWork.Promotions.GetEmployeePromotion();
            var promotionSetting = UnitOfWork.PromotionSettings.GetAll();
            foreach (var promo in grid.GroupBy(p=>p.EmployeeId) )
            {
               
                var index = promo.LastOrDefault().Employee.JobInfo?.SalayClassification!=SalayClassification.Clamp
                    ? promo.LastOrDefault().Degree < (DegreeList.Select(d => d.Degree).Max())
                    :promo.LastOrDefault().Degree < (ClampDegreeList.Select(n => n.Degree).Max());

                if (index)
                {
                    var Promotion = promo.ToList().LastOrDefault();

                    var CountYear = promotionSetting?.FirstOrDefault(p => p.PromotionSettingId == Promotion.PromotionSettingID)?.YearsCount ?? 0;
                    var a = Promotion.DecisionDate.ToDateTime ().AddYears(CountYear);
                    if (a <= DateTime.Now)
                    {
                        var valueDegree = Convert.ToInt32(Promotion.Degree);
                        var ClampDegree =(ClampDegree)valueDegree;

                        var valueDueDegree = Convert.ToInt32(Promotion.Degree) + 1;
                        var DueClampDegree = (ClampDegree)valueDueDegree;

                        var row = new PromotionGridRow()
                        {

                            PromotionId = Promotion.PromotionId,
                            EmployeeId = Promotion.EmployeeId,
                            EmployeeName=Promotion .EmployeeName ,
                            DueDegree = (Promotion?.Employee?.JobInfo?.SalayClassification == SalayClassification.Clamp) ? typeof(ClampDegree).DisplayFieldName(DueClampDegree.ToString()) : (Convert .ToInt32 (Promotion.Degree)+1).ToString(),
                            Degree =( Promotion?.Employee?.JobInfo?.SalayClassification == SalayClassification.Clamp) ? typeof(ClampDegree).DisplayFieldName(ClampDegree.ToString())  : Promotion.Degree,
                            PromotionStatus = Promotion.PromotionStatus,
                            DecisionNumber = Promotion.DecisionNumber,
                            DecisionDate = Promotion.DecisionDate,
                            JobNunber  = Promotion.JobNunber ,
                            Note = Promotion.Note,
                            Jobname =Promotion .Jobname ,
                            DueDecisionDate = Promotion.DecisionDate.ToDateTime().AddYears(CountYear).ToString("yyyy/MM/dd"),

                    };
                            promotionGrid.Add(row);
                        }
                }
            }



            return new PromotionModel()
            {

                PromotionGrid = promotionGrid.ToList(),
                JobList = UnitOfWork.Jobs.GetAll().ToList(),
                CanEdit = ApplicationUser.Permissions.Promotions_Edit,
                CanSubmit = ApplicationUser.Permissions.Promotions_Create,
                CanPromotion = ApplicationUser.Permissions.Promotions_Create,
                CanSettlement = ApplicationUser.Permissions.Promotions_Create,
                CanDelete = ApplicationUser.Permissions.Promotions_Delete,
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),

                ExtraordinaryPromotionModel =
                {
                PromotionGrid = promotionGrid.ToList(),
                JobList = UnitOfWork.Jobs.GetAll().ToList(),
                CanEdit = ApplicationUser.Permissions.Promotions_Edit,
                CanSubmit = ApplicationUser.Permissions.Promotions_Create,
                CanPromotion = ApplicationUser.Permissions.Promotions_Create,
                CanSettlement = ApplicationUser.Permissions.Promotions_Create,
                CanDelete = ApplicationUser.Permissions.Promotions_Delete,
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),


            }

        };
        }
        
        public bool Select(PromotionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions_Edit))
                return Fail(RequestState.NoPermission);
            if (model.PromotionId <= 0)
                return Fail(RequestState.BadRequest);

            var promotion = UnitOfWork.Promotions.Find(model.PromotionId);

            if (promotion == null)
                return Fail(RequestState.NotFound);

            model.PromotionId = promotion.PromotionId;
            model.EmployeeId = promotion.EmployeeId;
            model.Note = promotion.Note;
            model.JobId  = promotion.JobId ;
            model.DecisionDate  = promotion.DecisionDate.ToString ("yyyy/MM/dd");
            model.DecisionNumber  = promotion.DecisionNumber;
            model.Degree = promotion.Degree;
            model.PromotionStatus = promotion.PromotionStatus;
            model.DegreeNow = promotion.Employee?.JobInfo?.DegreeNow ?? 0;
            model.JobName = promotion.Job?.Name ?? "";
            model.DueDegree = promotion.Degree ?? 0;


            return true;
        }
        public PromotionModel Find(int id)
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions_Edit))
                return Null<PromotionModel>(RequestState.NoPermission);
            if (id <= 0)
                return Null<PromotionModel>(RequestState.NoPermission);

            var promotion = UnitOfWork.Promotions.Find(id);

            if (promotion == null)
                return Null<PromotionModel>(RequestState.NoPermission);
            return new PromotionModel()
            {
            EmployeeId = promotion.EmployeeId,
            EmployeeName= promotion.Employee?.GetFullName(),
            Note = promotion.Note,
            JobId = promotion.JobId,
            DecisionDate = promotion.DecisionDate.ToString(),
            DecisionNumber = promotion.DecisionNumber,
            Degree = promotion.Degree,
            PromotionStatus = promotion.PromotionStatus,

            };
        
        }
        public bool Create(PromotionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var promotionSettenigID = UnitOfWork.PromotionSettings.GetAll().Where(h => model.DueDegree >= h.FromDegree && model.DueDegree <= h.ToDegree).Select(k => k.PromotionSettingId);

             
            var promotions = UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId);
            var LastJobId = promotions.Select( e => e.Employee.JobInfo.JobId).LastOrDefault ();

            if ((model.DecisionDate.ToDateTime () < model.DueDecisionDate.ToDateTime())|| (model.DecisionDate.ToDateTime() > DateTime.Today ))
            {
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد من تاريخ القرار");
                return false;
            }
            if (promotions.Where(e => e.DecisionNumber== model.DecisionNumber).Any())
            {
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد من رقم القرار ");
                return false;
            }

            var DegreeList = UnitOfWork.SalaryUnits.GetBySalayClassification(SalayClassification.Default).ToList();
            if (model.DueDegree > (DegreeList.Select(d => d.Degree).Max()))
            {
                ModelState.AddError(m => model.EmployeeId, "الدرجة الحالية المدخلة غير موجودة في سلم الدرجات الوظيفية");
                return false;
            }

                var promotion = Promotion.New()

                .WithDegree(model.SalayClassification == SalayClassification.Clamp ? (int)(model.DueClampDegree) : model.DueDegree)
                .WithPromotionStatus(model.PromotionStatus )
                .WithDecisionNumber(model .DecisionNumber)
                .WithDecisionDate (model.DecisionDate.ToDateTime())
                .WithNote(model.Note)
                .WithBouns (model .Bouns )
                .WithJobId(model.JobId == null ? LastJobId: model.JobId)
                .WithEmployeeId(model.EmployeeId)
                .WithPromotionSetteingId(promotionSettenigID?.Single()??0)
                .WithIsDefault(false )
                .Biuld();

            UnitOfWork.Promotions.Add(promotion);

            promotion.Employee.JobInfo.Modify()
                     .DegreeNow (model.SalayClassification == SalayClassification.Clamp ? (int)(model.DueClampDegree) : model.DueDegree)
                     .DateDegreeNow(model.DecisionDate.ToDateTime())
                     .Job(model.JobId == null ? LastJobId : model.JobId)
                     .Confirm();

            promotion.Employee.SalaryInfo .Modify(model.NewBasicSalary??0);
                 

            UnitOfWork.Complete(n => n.Promotions_Create, "قام بالإضافه على بيانات غياب ");
            model.PromotionGrid = UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId).ToList ();
            Clear(model);
            return SuccessCreate();
        }
        public bool Edit(PromotionModel model)
        {
            if (model.PromotionId <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.Promotions_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            //if (UnitOfWork.Promotions.CheckPromotionBy(model.EmployeeId, model.DecisionDate.ToDateTime()))
            //    return false;

            var promotione = UnitOfWork.Promotions.Find(model.PromotionId);

            if (promotione == null)
                return Fail(RequestState.NotFound);


            promotione.Modify()
                .Degree(model.DueDegree )
                .DecisionDate(model.DecisionDate.ToDateTime())
                .DecisionNumber (model .DecisionNumber)
                .Bouns (model.Bouns )
                .Note(model.Note)
                .PromotionStatus(model.PromotionStatus)
                .Confirm();

            promotione.Employee.JobInfo.Modify()
         .DegreeNow(model.DueDegree)
         .DateDegreeNow(model.DecisionDate.ToDateTime())
         .Job(model.JobId)
         .Confirm();

            UnitOfWork.Complete(n => n.Promotions_Edit, "قام بالتحديث على بيانات الغياب");

            Clear(model);
            model.PromotionGrid = UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId).ToList ();
            return SuccessEdit();
        }
        public bool Delete(PromotionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions_Delete))
                return Fail(RequestState.NoPermission);

            if (model.PromotionId <= 0)
                return Fail(RequestState.BadRequest);

            var promotion = UnitOfWork.Promotions.Find(model.PromotionId);

            if (promotion == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.Promotions.Remove(promotion);

            if (!UnitOfWork.TryComplete(n => n.Promotions_Delete, "قام بحذف في بيانات الغياب "  ))
                return Fail(UnitOfWork.Message);

            model.PromotionGrid = UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId).ToList ();
            return SuccessDelete();
        }      
        private void Clear(PromotionModel model)
        {
            model.PromotionId = 0;
            //model.DecisionDate = "";
            model.Note = "";
            model.PromotionStatus = 0;
            model.DecisionNumber = "";
            model.EmployeeId = 0;
        }
        private void Clear(ExtraordinaryPromotionModel model)
        {
            model.PromotionId = 0;      
            model.Note = "";
            model.PromotionStatus = PromotionStatus.ExtraordinaryPromotion;
            model.DecisionNumber = "";
            model.DecisionDate = "";
            model.DueDegree = null;
            model.JobId = 0;
            
        }
        public void Refresh(PromotionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions))
                return;
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId);

            if (employee == null)
                return;
            model.EmployeeName = employee.GetFullName();
            model.DegreeNow  = employee.JobInfo?.DegreeNow??0;
            model.Bouns = employee.JobInfo?.Bouns ?? 0;
            model.JobName = employee.JobInfo?.Job?.Name ?? "";
            model.CanDelete  = ApplicationUser.Permissions.Promotions_Delete;
            model.CanSubmit = ApplicationUser.Permissions.Promotions_Create;
            model.CanEdit = ApplicationUser.Permissions.Promotions_Edit;
            model.CanPromotion = ApplicationUser.Permissions.Promotions_Create;
            model.CanSettlement = ApplicationUser.Permissions.Promotions_Create;
            model.SalayClassification = employee.JobInfo?.SalayClassification ?? 0;
            model.PromotionStatus = PromotionStatus.Settlement;
            model.SettlementGrid  = UnitOfWork.Promotions .GetPromotionByEmployeeId (model.EmployeeId).Where (p=>p.PromotionStatus == PromotionStatus.Settlement).ToGrids().ToList();
        }
        public void Refresh(PromotionModel model, int id)
        {

            if (!HavePermission(ApplicationUser.Permissions.Promotions))
                return;
            var promotion = UnitOfWork.Promotions.Find(id);

            var clampdegreelist = Enum.GetValues(typeof(ClampDegree)).Cast<ClampDegree>().ToList();

            model.EmployeeId = promotion.EmployeeId;
            model.EmployeeName = promotion.Employee?.GetFullName();
            model.Note = promotion.Note;
            model.JobList = UnitOfWork.Jobs.GetAll().ToList();
            model.JobName = promotion.Employee? .JobInfo ?.Job? .Name??"" ;
            model.LastDecisionDate = promotion.DecisionDate.ToString ("yyyy/MM/dd");
            model.LastDecisionNumber = promotion.DecisionNumber;
            model.DueDecisionDate = promotion.DecisionDate.AddYears(promotion.PromotionSetting? .YearsCount ??0).ToString ("yyyy/MM/dd");
            model.Degree = promotion.Degree??0;
            model.DueDegree = model.Degree + 1;
            model.Bouns = promotion.Bouns;
            model.DegreeYears = DateTime.Now.Year - promotion.DecisionDate.Year;
            model.PromotionStatus = PromotionStatus.Promotion;
            model.CanSubmit = ApplicationUser.Permissions.Promotions_Create;
            model.CanEdit = ApplicationUser.Permissions.Promotions_Edit;
            model.CanPromotion = ApplicationUser.Permissions.Promotions_Create;
            model.CanSettlement = ApplicationUser.Permissions.Promotions_Create;
            model.PromotionStatus = PromotionStatus.Promotion;
            model.SalayClassification  = promotion.Employee?.JobInfo?.SalayClassification ??0;
            model.ClampDegree = (ClampDegree)Enum.Parse(typeof(ClampDegree), model.Degree.ToString());// Enum.GetName(typeof(ClampDegree), promotion.Employee?.JobInfo?.DegreeNow??0); //ClampDegree promotion.Employee?.JobInfo ?.DegreeNow;
            model.DueClampDegree = (ClampDegree)Enum.Parse(typeof(ClampDegree), model.DueDegree.ToString());// Enum.GetName(typeof(ClampDegree), promotion.Employee?.JobInfo?.DegreeNow??0); //ClampDegree promotion.Employee?.JobInfo ?.DegreeNow;

            ///////////////حساب العلاوة  /////////////////


        

           var salary = UnitOfWork.Salaries.GetAll().Where(e => e.EmployeeId == promotion.Employee.EmployeeId).LastOrDefault();
           var Degree = promotion.Employee.JobInfo.DegreeNow;
           var BasicSalary = promotion.Employee?.SalaryInfo?.BasicSalary??0;
           var DueDegree = Degree + 1;
           var salaryLast = model.SalayClassification == SalayClassification.Clamp ? UnitOfWork.SalaryUnits.GetAll()
                .Where( f=> f.Degree  ==  (int)(model.DueClampDegree)&& ( f.SalayClassification == SalayClassification.Clamp)).ToList().FirstOrDefault()
          : UnitOfWork.SalaryUnits.GetAll().Where(f => f.Degree == model.DueDegree&&(f.SalayClassification == SalayClassification.Default )).ToList().FirstOrDefault();
            var DueBasicSalary = salaryLast?.BeginningValue??0;
            var premLast = salaryLast.PremiumValue;
            var yearsCount = UnitOfWork.PromotionSettings.GetAll().Where(h => DueDegree >= h.FromDegree && DueDegree <= h.ToDegree).Select(k => k.YearsCount ).Single ();
            var bouns = 0;
            var salaryUnits = UnitOfWork.SalaryUnits.GetAll().ToList();
            decimal basicSalary = 0;
            for (bouns = 0; bouns < yearsCount;)
            {

                if (BasicSalary < DueBasicSalary)
                {

                    model.Bouns = bouns;

                    if (promotion.Employee.JobInfo.JobType == JobType.Designation)
                    {
                        var salaryUnit = salaryUnits.FirstOrDefault(s => s.Degree == Degree
                             && s.SalayClassification == model.SalayClassification);
                        var boun = model.Bouns;
                        if (boun >= 10)
                            boun = 10;
                        var bou = salaryUnit.PremiumValue * bouns;
                        var extra = (salaryUnit.BeginningValue + (salaryUnit.PremiumValue * boun)) * Convert.ToDecimal(0.4);
                        if (promotion.Employee.JobInfo.SalayClassification == SalayClassification.Clamp)
                            basicSalary = salaryUnit.BeginningValue + bou;
                        if (promotion.Employee.JobInfo.SalayClassification == SalayClassification.Default)
                            basicSalary = salaryUnit.BeginningValue + salaryUnit?.PremiumValue ?? 0 * boun ?? 0;

                    }

                    model.NewBasicSalary = basicSalary;

                    return;
                }
                bouns += 1;
                DueBasicSalary += premLast;
            }

    }
        ///////////////////نرقية اسثنائية 
        public ExtraordinaryPromotionModel PrepareExtraordinary()
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions_Create))
                return Null<ExtraordinaryPromotionModel>(RequestState.NoPermission);


            return new ExtraordinaryPromotionModel()
            {

               
                JobList = UnitOfWork.Jobs.GetAll().ToList(),
                CanEdit = ApplicationUser.Permissions.Promotions_Edit,
                CanSubmit = ApplicationUser.Permissions.Promotions_Create,
                CanPromotion = ApplicationUser.Permissions.Promotions_Create,
                CanSettlement = ApplicationUser.Permissions.Promotions_Create,
                CanDelete = ApplicationUser.Permissions.Promotions_Delete,
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
            };
        }
        public bool CreateExtraordinary(ExtraordinaryPromotionModel  model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var promotionSettenigID = UnitOfWork.PromotionSettings.GetAll().Where(h => model.DueDegree >= h.FromDegree && model.DueDegree <= h.ToDegree).Select(k => k.PromotionSettingId);
            var promotions = UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId);
            var LastJobId = promotions.Select(e => e.Employee.JobInfo.JobId).LastOrDefault();


            if (model.DecisionDate.ToDateTime() > DateTime.Today)
            {
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد من تاريخ القرار");
                return false;
            }
            if (model.SalayClassification == SalayClassification.Clamp)
            {
                if (promotions.Any(a => a.Employee.JobInfo.DegreeNow > (int)(model.ClampDegree) || a.Employee.JobInfo.Bouns >= model.Bouns))
                {
                    ModelState.AddError(m => model.EmployeeId, "الدرجة  المدخلة أقل من الدرجة الحالية للموظف ");
                    return false;
                }
            }

            if (model.SalayClassification == SalayClassification.Default)
            {
                if (promotions.Any(a => a.Employee.JobInfo.DegreeNow > model.DueDegree || a.Employee.JobInfo.Bouns >= model.Bouns))
                {
                    ModelState.AddError(m => model.EmployeeId, "الدرجة  المدخلة أقل من الدرجة الحالية للموظف ");
                    return false;
                }
            }

            if (promotions.Where(e => e.DecisionNumber == model.DecisionNumber && e.PromotionStatus == PromotionStatus.Settlement).Any())
            {
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد من رقم القرار ");
                return false;
            }
            var DegreeList = UnitOfWork.SalaryUnits.GetBySalayClassification(SalayClassification.Default).ToList();
            if (model.DueDegree > (DegreeList.Select(d => d.Degree).Max()))
            {
                ModelState.AddError(m => model.EmployeeId, "الدرجة الحالية المدخلة غير موجودة في سلم الدرجات الوظيفية");
                return false;
            }

            var promotion = Promotion.New()
                .WithDegree(model.SalayClassification == SalayClassification.Clamp ? (int)(model.DueClampDegree) : model.DueDegree)
                .WithPromotionStatus(model.PromotionStatus)
                .WithDecisionNumber(model.DecisionNumber)
                .WithDecisionDate(model.DecisionDate.ToDateTime())
                .WithNote(model.Note)
                .WithBouns(model.Bouns)
                .WithJobId(model.JobId)
                .WithEmployeeId(model.EmployeeId)
                 .WithPromotionSetteingId(promotionSettenigID?.Single() ?? 0)
                 .WithIsDefault(false)
                .Biuld();

            UnitOfWork.Promotions.Add(promotion);

            promotion.Employee.JobInfo.Modify()
                     .DegreeNow(model.SalayClassification == SalayClassification.Clamp ? (int)(model.DueClampDegree) : model.DueDegree)
                     .DateDegreeNow(model.DecisionDate.ToDateTime())
                     .Job(model.JobId)
                     .Confirm();
            promotion.Employee.SalaryInfo.Modify(model.NewBasicSalary ?? 0);
            UnitOfWork.Complete(n => n.Promotions_Create, "قام بالإضافه على بيانات غياب ");
            RefreshExtraordinary(model);         
            Clear(model);
            return SuccessCreate();
        }
        public void RefreshExtraordinary(ExtraordinaryPromotionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions))
                return;
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId);

            var lastPromotion = UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId).Where(p => p.PromotionStatus == PromotionStatus.ExtraordinaryPromotion ).ToGrids();
            var lastPromotionAll = UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId).ToGrids().LastOrDefault();

            model.ExtraordinaryGrid = lastPromotion
                       .Select(s => new ExtraordinaryGridRow()
                       {
                           CANEDIT = (s.PromotionId == lastPromotion.LastOrDefault().PromotionId && lastPromotionAll.PromotionId == lastPromotion.LastOrDefault().PromotionId) ? true : false,
                           PromotionId = s.PromotionId,
                           EmployeeId = s.EmployeeId,
                           EmployeeName = s.EmployeeName,
                           Degree = s.Degree,
                           PromotionStatus = s.PromotionStatus,
                           DecisionNumber = s.DecisionNumber,
                           DecisionDate = s.DecisionDate,
                           Jobid = s.Jobid,
                           Jobname = s.Jobmame,
                           Note = s.Note,
                           PromotionSettingID = s.PromotionSettingID,
                           JobNunber = s.JobNunber,
                       }).ToList();

            if (employee == null)
                return;
            model.EmployeeName = employee.GetFullName();
            model.DegreeNow = employee.JobInfo?.DegreeNow ?? 0;
            //model.Bouns = employee.JobInfo?.Bouns ?? 0;
            model.JobName = employee.JobInfo?.Job?.Name ?? "";
            model.CanDelete = ApplicationUser.Permissions.Promotions_Delete;
            model.CanSubmit = ApplicationUser.Permissions.Promotions_Create;
            model.CanEdit = ApplicationUser.Permissions.Promotions_Edit;
            model.CanPromotion = ApplicationUser.Permissions.Promotions_Create;
            model.CanSettlement = ApplicationUser.Permissions.Promotions_Create;
            model.SalayClassification = employee.JobInfo?.SalayClassification ?? 0;
            model.PromotionStatus = PromotionStatus.ExtraordinaryPromotion;
            //model.ExtraordinaryGrid = UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId).Where(p => p.PromotionStatus == PromotionStatus.ExtraordinaryPromotion).ToGridExtraordinary().ToList();
            //////***** حساب المرتب الأساسي  *****//////
            var salaryUnits = UnitOfWork.SalaryUnits.GetAll().ToList();
            decimal basicSalary = 0;

            if (model.ClampDegree != null || model.DueDegree != null)
            {
                if (employee.JobInfo.JobType == JobType.Designation)
                {
                    var salaryUnit = salaryUnits.FirstOrDefault(s => s.Degree == model.DueDegree
                         && s.SalayClassification == model.SalayClassification);
                    var boun = model.Bouns;
                    if (boun >= 10)
                        boun = 10;
                    var bou = salaryUnit.PremiumValue * boun;
                    var extra = (salaryUnit.BeginningValue + (salaryUnit.PremiumValue * boun)) * Convert.ToDecimal(0.4);
                    if (employee.JobInfo.SalayClassification == SalayClassification.Clamp)
                        basicSalary = salaryUnit.BeginningValue + bou ?? 0;
                    if (employee.JobInfo.SalayClassification == SalayClassification.Default)
                        basicSalary = salaryUnit.BeginningValue + salaryUnit?.PremiumValue ?? 0 * boun ?? 0;
                }


                model.NewBasicSalary = basicSalary;
            }

            }
        public bool SelectExtraordinary(ExtraordinaryPromotionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions_Edit))
                return Fail(RequestState.NoPermission);
            if (model.PromotionId <= 0)
                return Fail(RequestState.BadRequest);

            var promotion = UnitOfWork.Promotions.Find(model.PromotionId);

            if (promotion == null)
                return Fail(RequestState.NotFound);

            model.PromotionId = promotion.PromotionId;
            model.EmployeeId = promotion.EmployeeId;
            model.Note = promotion.Note;
            model.JobId = promotion.JobId;
            model.DecisionDate = promotion.DecisionDate.ToString("yyyy/MM/dd");
            model.DecisionNumber = promotion.DecisionNumber;
            model.Degree = promotion.Degree;
            model.PromotionStatus = promotion.PromotionStatus;
            model.DegreeNow = promotion.Employee?.JobInfo?.DegreeNow ?? 0;
            model.JobName = promotion.Employee?.JobInfo?.Job?.Name ?? "";
            model.DueDegree = promotion.Degree ?? 0;


            return true;
        }
        public bool DeleteExtraordinary(ExtraordinaryPromotionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions_Delete))
                return Fail(RequestState.NoPermission);

            if (model.PromotionId <= 0)
                return Fail(RequestState.BadRequest);

            var promotion = UnitOfWork.Promotions.Find(model.PromotionId);

            if (promotion == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.Promotions.Remove(promotion);

            if (!UnitOfWork.TryComplete(n => n.Promotions_Delete, "قام بحذف في بيانات الغياب "))
                return Fail(UnitOfWork.Message);

            RefreshExtraordinary(model);
            Clear(model);
            return SuccessDelete();
        }
        public bool EditExtraordinary(ExtraordinaryPromotionModel model)
        {
            if (model.PromotionId <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.Promotions_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var promotione = UnitOfWork.Promotions.Find(model.PromotionId);

            if (promotione == null)
                return Fail(RequestState.NotFound);


            promotione.Modify()
                .Degree(model.DueDegree)
                .DecisionDate(model.DecisionDate.ToDateTime())
                .DecisionNumber(model.DecisionNumber)
                .Bouns(model.Bouns)
                .Note(model.Note)
                .PromotionStatus(model.PromotionStatus)
                .Confirm();

            promotione.Employee.JobInfo.Modify()
         .DegreeNow(model.DueDegree)
         .DateDegreeNow(model.DecisionDate.ToDateTime())
         .Job(model.JobId)
         .Confirm();

            promotione.Employee.SalaryInfo.Modify(model.NewBasicSalary ?? 0);
            UnitOfWork.Complete(n => n.Promotions_Edit, "قام بالتحديث على بيانات الغياب");

            RefreshExtraordinary(model);
            Clear(model);
            return SuccessEdit();
        }
        private void ClearExtraordinary(ExtraordinaryPromotionModel model)
        {
            model.PromotionId = 0;
            model.Note = "";
            model.PromotionStatus = PromotionStatus.ExtraordinaryPromotion;
            model.DecisionNumber = "";
            model.DecisionDate = "";
            model.DueDegree = null;
            model.JobId = 0;

        }

        ////////////////////تسوية وضع ///////////
        public PromotionModel PrepareSettlement()
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions_Create))
                return Null<PromotionModel>(RequestState.NoPermission);


            return new PromotionModel()
            {


                JobList = UnitOfWork.Jobs.GetAll().ToList(),
                CanEdit = ApplicationUser.Permissions.Promotions_Edit,
                CanSubmit = ApplicationUser.Permissions.Promotions_Create,
                CanPromotion = ApplicationUser.Permissions.Promotions_Create,
                CanSettlement = ApplicationUser.Permissions.Promotions_Create,
                CanDelete = ApplicationUser.Permissions.Promotions_Delete,
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
            };
        }
        public bool CreateSettlement(PromotionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var promotions = UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId);
            var LastJobId = promotions.Select(e => e.Employee.JobInfo.JobId).LastOrDefault();
            

            if (model.DecisionDate.ToDateTime() > DateTime.Today)
            {
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد من تاريخ القرار");
                return false;
            }
            if(model .SalayClassification == SalayClassification.Clamp )
            {
                if (promotions.Any(a => a.Employee.JobInfo.DegreeNow > (int)(model.ClampDegree) || a.Employee.JobInfo.Bouns >=model .Bouns ))
                 {
                     ModelState.AddError(m => model.EmployeeId, "الدرجة  المدخلة أقل من الدرجة الحالية للموظف ");
                      return false;
                  }
            }

            if (model.SalayClassification == SalayClassification.Default )
            {
                if (promotions.Any(a => a.Employee.JobInfo.DegreeNow > model.DueDegree || a.Employee.JobInfo.Bouns >= model.Bouns))
                {
                    ModelState.AddError(m => model.EmployeeId, "الدرجة  المدخلة أقل من الدرجة الحالية للموظف ");
                    return false;
                }
            }

                if (promotions.Where(e => e.DecisionNumber == model.DecisionNumber && e.PromotionStatus ==PromotionStatus.Settlement ).Any())
            {
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد من رقم القرار ");
                return false;
            }
            
            
            

            var DegreeList = UnitOfWork.SalaryUnits.GetBySalayClassification(SalayClassification.Default).ToList();
            if (model.DueDegree > (DegreeList.Select(d => d.Degree).Max()))
            {
                ModelState.AddError(m => model.EmployeeId, "الدرجة الحالية المدخلة غير موجودة في سلم الدرجات الوظيفية");
                return false;
            }


            var promotionSettenigID = UnitOfWork.PromotionSettings.GetAll().Where(h => model.DueDegree >= h.FromDegree && model.DueDegree <= h.ToDegree).Select(k => k.PromotionSettingId);

            var promotion = Promotion.New()
                .WithDegree(model.SalayClassification == SalayClassification.Clamp ? (int)(model.DueClampDegree) : model.DueDegree)
                .WithPromotionStatus(model.PromotionStatus)
                .WithDecisionNumber(model.DecisionNumber)
                .WithDecisionDate(model.DecisionDate.ToDateTime())
                .WithNote(model.Note)
                .WithBouns(model.Bouns)
                .WithJobId(model.JobId)
                .WithEmployeeId(model.EmployeeId)
                .WithPromotionSetteingId(promotionSettenigID?.Single() ?? 0)
                .WithIsDefault(false)
                .Biuld();

            UnitOfWork.Promotions.Add(promotion);

            promotion.Employee.JobInfo.Modify()
                     .DegreeNow(model.SalayClassification == SalayClassification.Clamp ? (int)(model.ClampDegree) : model.DueDegree)
                     .DateDegreeNow(model.DecisionDate.ToDateTime())
                     .Job(model.JobId)
                     .Confirm();
            promotion.Employee.SalaryInfo.Modify(model.NewBasicSalary ?? 0);
            UnitOfWork.Complete(n => n.Promotions_Create, "قام بالإضافه على بيانات غياب ");
            RefreshSettlement(model);
            ClearSettlement(model);
            return SuccessCreate();
        }
        public void RefreshSettlement(PromotionModel model)
        
            {
                if (!HavePermission(ApplicationUser.Permissions.Promotions))
                    return;
                var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId);

                if (employee == null)
                    return;
            var lastPromotion =  UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId).Where(p => p.PromotionStatus == PromotionStatus.Settlement).ToGrids();
            var lastPromotionAll = UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId).ToGrids().LastOrDefault();

            model.SettlementGrid = lastPromotion
                       .Select(s => new SettlementGridRow()
                       {
                           CANEDIT = (s.PromotionId  == lastPromotion.LastOrDefault().PromotionId && lastPromotionAll.PromotionId == lastPromotion.LastOrDefault().PromotionId) ? true:false,
                           PromotionId = s.PromotionId,
                           EmployeeId = s.EmployeeId,
                           EmployeeName = s.EmployeeName,
                           Degree = s.Degree,
                           PromotionStatus = s.PromotionStatus,
                           DecisionNumber = s.DecisionNumber,
                           DecisionDate = s.DecisionDate,
                           Jobid = s.Jobid,
                           Jobmame = s.Jobmame,
                           Note = s.Note,
                           PromotionSettingID = s.PromotionSettingID,
                           JobNunber = s.JobNunber,
                       }).ToList();


            model.EmployeeName = employee.GetFullName();
                model.DegreeNow = employee.JobInfo?.DegreeNow ?? 0;
                //model.Bouns = employee.JobInfo?.Bouns ?? 0;
                model.JobList = UnitOfWork.Jobs.GetAll().ToList();
                model.JobName = employee.JobInfo?.Job?.Name ?? "";
                model.CanDelete = ApplicationUser.Permissions.Promotions_Delete;
                model.CanSubmit = ApplicationUser.Permissions.Promotions_Create;
                model.CanEdit = ApplicationUser.Permissions.Promotions_Edit;
                model.CanPromotion = ApplicationUser.Permissions.Promotions_Create;
                model.CanSettlement = ApplicationUser.Permissions.Promotions_Create;
                model.SalayClassification = employee.JobInfo?.SalayClassification ?? 0;
                model.PromotionStatus = PromotionStatus.Settlement;
               // model.SettlementGrid = UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId).Where(p => p.PromotionStatus == PromotionStatus.Settlement).ToGrids().ToList();
       
            
            
            
            
            
            
            //////***** حساب المرتب الأساسي  *****//////
            var salaryUnits = UnitOfWork.SalaryUnits.GetAll().ToList();
            decimal basicSalary = 0;

            if (model.ClampDegree != null || model.DueDegree != null)
            {
                if (employee.JobInfo.JobType == JobType.Designation)
                {
                    var salaryUnit = employee.JobInfo.SalayClassification == SalayClassification.Clamp ?
                        salaryUnits.FirstOrDefault(s => s.Degree == (int)model.ClampDegree)
                       : salaryUnits.FirstOrDefault(s => s.Degree == model.DueDegree)
                         ;
                    var boun = model.Bouns;
                    if (boun >= 10)
                        boun = 10;
                    var bou = salaryUnit.PremiumValue * boun;
                    var extra = (salaryUnit.BeginningValue + (salaryUnit.PremiumValue * boun)) * Convert.ToDecimal(0.4);
                    if (employee.JobInfo.SalayClassification == SalayClassification.Clamp)
                        basicSalary = salaryUnit.BeginningValue + bou ?? 0;
                    if (employee.JobInfo.SalayClassification == SalayClassification.Default)
                        basicSalary = salaryUnit.BeginningValue + bou ?? 0;
                }
                model.NewBasicSalary = basicSalary;
            }
                var clampdegreelist = Enum.GetValues(typeof(ClampDegree)).Cast<ClampDegree>().ToList();


        }
        public bool SelectSettlement(PromotionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions_Edit))
                return Fail(RequestState.NoPermission);
            if (model.PromotionId <= 0)
                return Fail(RequestState.BadRequest);

            var promotion = UnitOfWork.Promotions.Find(model.PromotionId);

            if (promotion == null)
                return Fail(RequestState.NotFound);

            model.PromotionId = promotion.PromotionId;
            model.EmployeeId = promotion.EmployeeId;
            model.Note = promotion.Note;
            model.JobId = promotion.JobId;
            model.DecisionDate = promotion.DecisionDate.ToString("yyyy/MM/dd");
            model.DecisionNumber = promotion.DecisionNumber;
            model.Degree = promotion.Degree;
            model.PromotionStatus = promotion.PromotionStatus;
            model.DegreeNow = promotion.Employee?.JobInfo?.DegreeNow ?? 0;
            model.JobName = promotion.Employee?.JobInfo?.Job?.Name ?? "";
            model.DueDegree = promotion.Degree ?? 0;
            model.Bouns = promotion.Bouns ?? 0;

            return true;
        }
        public bool DeleteSettlement(PromotionModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Promotions_Delete))
                return Fail(RequestState.NoPermission);

            if (model.PromotionId <= 0)
                return Fail(RequestState.BadRequest);

            var promotion = UnitOfWork.Promotions.Find(model.PromotionId);

            if (promotion == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.Promotions.Remove(promotion);

            var lastPromotionAll = UnitOfWork.Promotions.GetPromotionByEmployeeId(promotion.EmployeeId).ToGrids().LastOrDefault();


            promotion.Employee.JobInfo.Modify()
             .DegreeNow(lastPromotionAll.Degree)
             .DateDegreeNow(lastPromotionAll.DecisionDate.ToDateTime())
             .Job(lastPromotionAll.Jobid)
             .Confirm();

            if (!UnitOfWork.TryComplete(n => n.Promotions_Delete, "قام بحذف في بيانات الغياب "))
                return Fail(UnitOfWork.Message);

            RefreshSettlement(model);
            Clear(model);
            return SuccessDelete();
        }
        public bool EditSettlement(PromotionModel model)
        {
            if (model.PromotionId <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.Promotions_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var promotione = UnitOfWork.Promotions.Find(model.PromotionId);
            var promotions = UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId);
            if (promotione == null)
                return Fail(RequestState.NotFound);

            var promotionSettenigID = UnitOfWork.PromotionSettings.GetAll().Where(h => model.DueDegree >= h.FromDegree && model.DueDegree <= h.ToDegree).Select(k => k.PromotionSettingId);


            //var promotions = UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId);
            var LastJobId = promotione.Employee.JobInfo.JobId??0;

            if ((model.DecisionDate.ToDateTime() < model.DueDecisionDate.ToDateTime()) || (model.DecisionDate.ToDateTime() > DateTime.Today))
            {
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد من تاريخ القرار");
                return false;
            }
            if (promotions.Where(e => e.DecisionNumber == model.DecisionNumber).Any())
            {
                ModelState.AddError(m => model.EmployeeId, "الرجاء التأكد من رقم القرار ");
                return false;
            }

            var DegreeList = UnitOfWork.SalaryUnits.GetBySalayClassification(SalayClassification.Default).ToList();
            if (model.DueDegree > (DegreeList.Select(d => d.Degree).Max()))
            {
                ModelState.AddError(m => model.EmployeeId, "الدرجة الحالية المدخلة غير موجودة في سلم الدرجات الوظيفية");
                return false;
            }



            promotione.Modify()
                .Degree(model.SalayClassification == SalayClassification.Clamp ? (int)(model.ClampDegree) : model.DueDegree)
                .DecisionDate(model.DecisionDate.ToDateTime())
                .DecisionNumber(model.DecisionNumber)
                .Bouns(model.Bouns)
                .Note(model.Note)
                .JobId(model.JobId == null ? LastJobId : model.JobId)
                .PromotionStatus(model.PromotionStatus)
                .Confirm();

            promotione.Employee.JobInfo.Modify()
         .DegreeNow(model.SalayClassification == SalayClassification.Clamp ? (int)(model.ClampDegree) : model.DueDegree)
         .DateDegreeNow(model.DecisionDate.ToDateTime())
         .Job(model.JobId == null ? LastJobId : model.JobId)
         .Confirm();


            promotione.Employee.SalaryInfo.Modify(model.NewBasicSalary ?? 0);
            UnitOfWork.Complete(n => n.Promotions_Edit, "قام بالتحديث على بيانات الترفيات");

            RefreshSettlement(model);
            ClearSettlement(model);
            return SuccessEdit();
        }
        private void ClearSettlement(PromotionModel model)
        {
            model.PromotionId = 0;
            model.Note = "";
            model.PromotionStatus = PromotionStatus.Settlement;
            model.DecisionNumber = "";
            model.DecisionDate = "";
            model.DueDegree = null;
            model.JobId = 0;

        }


     
    }
}