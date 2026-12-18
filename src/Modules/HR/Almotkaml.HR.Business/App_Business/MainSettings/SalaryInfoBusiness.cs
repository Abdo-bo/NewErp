using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using Almotkaml.HR.Repository;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class SalaryInfoBusiness : Business, ISalaryInfoBusiness
    {
        public SalaryInfoBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        protected bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.SalaryInfo && permission;

        public SalaryInfoIndexModel Index()
        {
            if (!HavePermission())
                return Null<SalaryInfoIndexModel>(RequestState.NoPermission);

            var grid = UnitOfWork.Employees.GetAll().ToGridEmployee().Where(s => s.Active == true).ToArray();

            return new SalaryInfoIndexModel()
            {
                SalaryInfoGrid = grid,
                CenterList = UnitOfWork.Centers.GetAll().ToList(),
                CanSubmit = ApplicationUser.Permissions.SalaryInfo_Save,
                CanTransition= ApplicationUser.Permissions.SalaryInfo_Transition,
            };
        }

        public SalaryInfoIndexModel Index(SalaryInfoIndexModel model)
        {
            throw new System.NotImplementedException();
        }

        public void Refresh(SalaryInfoFormModel model)
        {
            if (model == null)
                return;

            model.BankBranchList = model.BankId > 0
                ? UnitOfWork.BankBranches.GetBankBranchWithBank(model.BankId).ToList()
                : new HashSet<BankBranchListItem>();

        }
        public void Refresh(SalaryInfoIndexModel model)
        {
            if (model == null)
                return;

            var employeeReportDto = new EmployeeReportDto()
            {
                CenterId = model.CenterId ?? 0,
                DivisionId = model.DivisionId ?? 0,
                UnitId = model.UnitId ?? 0,
                DepartmentId = model.DepartmentId ?? 0

            }; 



 
            var List = UnitOfWork.Employees.GetEmployeeReport(employeeReportDto) 
                .ToGridEmployee()
                .Where(s => s.Active == true).ToArray();
      
           
            model.SalaryInfoGrid = List;
            
            model.CenterList = UnitOfWork.Centers.GetAll().ToList();
            model.DepartmentList = model.CenterId > 0
                ? UnitOfWork.Departments.GetDepartmentWithCenter(model.CenterId ?? 0).ToList()
                : new HashSet<DepartmentListItem>();
            model.DivisionList = model.DepartmentId > 0
                ? UnitOfWork.Divisions.GetDivisionWithDepartment(model.DepartmentId ?? 0).ToList()
                : new HashSet<DivisionListItem>();
            if (model.DepartmentId > 0 && model.DivisionId == null)
            {
                model.UnitList =
                    UnitOfWork.Units.GetUnitWithDepartmen(model.DepartmentId ?? 0).ToList();
            }
            if (model.DepartmentId > 0 && model.DivisionId > 0)
            {
                model.UnitList = UnitOfWork.Units.GetUnitWithDivision(model.DivisionId ?? 0).ToList();
            }
        }
        public SalaryInfoFormModel Find(int id)
        {
            var employee = UnitOfWork.Employees.Find(id);
            var salaryUnits = UnitOfWork.SalaryUnits.GetAll().ToList();

            //if (salaryUnits == null)
            //    return Null<SalaryInfoFormModel>(RequestState.NotFound);
            var salaryUnits2 = UnitOfWork.SalaryUnits.GetAll().ToList();


            UnitOfWork.Complete(n => n.SalaryInfo_Save);
            if (!HavePermission(ApplicationUser.Permissions.SalaryInfo_Save))
                return Null<SalaryInfoFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<SalaryInfoFormModel>(RequestState.BadRequest);



            var salary = UnitOfWork.Salaries.GetOpenedSalary().FirstOrDefault(s => s.EmployeeId == employee.EmployeeId);


            if (employee == null)
                return Null<SalaryInfoFormModel>(RequestState.NotFound);

            //var salayClassification = SalayClassification.Default;

            //if (employee.SalaryInfo != null)
            var salayClassification = employee.JobInfo.SalayClassification;
            var ClampDegreeNow = employee.JobInfo.DegreeNow;

            //  var salaryUnits = UnitOfWork.SalaryUnits.GetBySalayClassification(salayClassification ?? 0).ToList();

            //if (salaryUnits == null)
            //    return Null<SalaryInfoFormModel>(RequestState.NotFound);
            //var basicSalary = employee.GetBasicSalaryByDegree(salaryUnits, employee.JobInfo, salayClassification ?? 0, employee.JobInfo.leaderType ?? 0);
            var basicSalary = employee.GetBasicSalaryByDegree(salaryUnits, salayClassification ?? 0);

            //7 var salaryUnits2 = UnitOfWork.SalaryUnits.GetAll().ToList();


            var extraValue = employee.GetExtraValueByDegree(salaryUnits, salayClassification ?? 0);
            var extraGeneralValue = employee.GetExtraGeneralValueByDegree(salaryUnits, salayClassification ?? 0);

            var bankId = employee.SalaryInfo?.BankBranch?.BankId ?? 0;
            var courtId = employee.SalaryInfo?.Court?.CourtId ?? 0;

            if (employee.JobInfo?.CurrentSituation?.CurrentSituationId == 26)
            {
                var newSalary = basicSalary / 2;
                var newextraValue = extraValue / 2;
                var newextraGeneralValue = extraGeneralValue / 2;
                extraValue = newextraValue;
                extraGeneralValue = newextraGeneralValue;
                basicSalary = newSalary;

            }

            var advancePaymentGrid = new HashSet<SalaryAdvancePymentListItem>();
            var employees = UnitOfWork.Employees.GetEmployeeNameById(employee.EmployeeId);
            if (salary!=null)
            if (salary.AdvancePaymentDetails != null && salary.AdvancePaymentDetails.Count() > 0)
            {
                foreach (var ls in salary.Employee.AdvancePayments)
                {
                    var salaryEmp = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy((ls.DeductionDate)).Where(a => a.AdvancePaymentId == ls.AdvancePaymentId);
                    var AdvanceRepayment = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(ls.AdvancePaymentId);
                    var empSalary = salaryEmp.Select(s => s.Value).Sum() + AdvanceRepayment.Select(s => s.PaymentValue).Sum();
                    //****************************************
                    var MonthDateOpenedSalary = UnitOfWork.Salaries.GetOpenedSalary().Select(s => s.MonthDate).FirstOrDefault();
                    var empSalary2 = salaryEmp.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.Value).Sum();
                    //****************************************
                    var row = new SalaryAdvancePymentListItem()
                    {
                        PremiumId = ls.PremiumId,
                        EmployeeID = ls.EmployeeId,
                        AllValue = ls.AllValue,
                        Value = ls.InstallmentValue > (ls.AllValue - (empSalary - empSalary2)) ? (ls.AllValue - (empSalary - empSalary2)) <= 0 ? 0 : (ls.AllValue - (empSalary - empSalary2)) : ls.InstallmentValue,
                    };
                    advancePaymentGrid.Add(row);
                }
            }

            //var advancePaymentGrid = new HashSet<EmployeeAdvancePymentListItem>();
            //var advancePayments = employees.AdvancePayments.Count() != 0 ? employees.AdvancePayments?.ToGrid() : null;
            //if (advancePayments != null)
            //{
            //    foreach (var ls in advancePayments)
            //    {
            //        var salaryEmp = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy(ls.DeductionDate.ToDateTime()).Where(a => a.AdvancePaymentId == ls.AdvancePaymentId);
            //        var AdvanceRepayment = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(ls.AdvancePaymentId);
            //        var empSalary = salaryEmp?.Select(s => s.Value).Sum()??0 + AdvanceRepayment?.Select(s => s.PaymentValue).Sum()??0;
            //        var row = new EmployeeAdvancePymentListItem()
            //        {PremiumId=ls.PremiumId,
            //            EmployeeID = ls.EmployeeID,
            //            AllValue = ls.AllValue,
            //            Value = ls.InstallmentValue > (ls.AllValue - empSalary) ? (ls.AllValue - empSalary) <= 0 ? 0 : (ls.AllValue - empSalary) : ls.InstallmentValue, //ls.AllValue - empSalary, //row.Value,

            //        };

            //        advancePaymentGrid.Add(row);

            //        //UnitOfWork.Complete(n => n.AdvancePayment_Create, "قام بإضافة عنصر في السلف");


            //    }

            //}
            //**************************************************************
            var monthDate = UnitOfWork.Salaries.GetLastSalary()?.MonthDate ?? Settings.Date;
            return new SalaryInfoFormModel()
            {
                //
                ClampDegreeNow = ClampDegreeNow == null
                        ? typeof(ClampDegree).DisplayFieldName("لا توجد درجة")
                        : typeof(ClampDegree).DisplayFieldName(employee.JobInfo.DegreeNow.ToString()),
                ExtraValueBasicSalary = employee.SalaryInfo?.ExtraValueBasicSalary ?? 0,
                DiscountValueBasicSalary = employee.SalaryInfo?.DiscountValueBasicSalary ?? 0,
                Bouns = employee.JobInfo?.Bouns ?? 0,
                Bounshr = employee.JobInfo?.Bounshr ?? 0,
                DegreeNow = employee.JobInfo?.DegreeNow ?? 0,
                //
                FinancialDegree = employee.SalaryInfo ?.FinancialDegree  ?? 0,
                FinancialBouns  = employee.SalaryInfo?.FinancialBouns ?? 0,
                EmployeeId = id,
                BankBranchId = employee.SalaryInfo?.BankBranchId ?? 0,
                BankId = bankId,
                BankBranchList = UnitOfWork.BankBranches.GetBankBranchWithBank(bankId).ToList(),
                BankList = UnitOfWork.Banks.GetAll().ToList(),
                CourtId = courtId,
                CourtList = UnitOfWork.Courts.GetAll().ToList(),
                BasicSalary = employee.JobInfo.JobType == JobType.Designation ?
                                basicSalary : employee.SalaryInfo?.BasicSalary ?? 0,
                BondNumber = employee.SalaryInfo?.BondNumber,
                FinancialNumber = employee.SalaryInfo?.FinancialNumber,
                Alimony= employee.SalaryInfo?.Alimony??0,
                GuaranteeType = employee.SalaryInfo?.GuaranteeType ?? 0,
                GuaranteeTypeSafe = employee.SalaryInfo?.GuaranteeType ?? 0,
                GroupLifeChich = employee.SalaryInfo?.GroupLifeChich ?? true,
                Tadawl = employee.SalaryInfo?.Tadawl ?? 0,
                SecurityNumber = employee.SalaryInfo?.SecurityNumber,
                TemporaryPremiumListItem = UnitOfWork.Employees.GetGeneralorSingleEmployeePremium(employee.EmployeeId, monthDate).ToGTemList2().ToList(),
                //  AdvancPremiumList = advancePaymentGrid //UnitOfWork.Employees.GetEmployeeAdvanceBy(employee.EmployeeId).ToAdvanseList(),
                TemporaryList = UnitOfWork.Premiums.GetAll().Where(d => d.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance && d.IsTemporary == IsTemporary.IsNotTemporary).ToTemList()/*.ToList()*/,
                GeneralorSinglePremium = UnitOfWork.Premiums.GetAll().Where(d => d.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance && d.IsTemporary == IsTemporary.IsNotTemporary).ToGSList(),
                GeneralorSinglePremiumListItem = UnitOfWork.Employees.GetGeneralorSingleEmployeePremium(employee.EmployeeId, monthDate).ToGTemList().ToList(),
                AdvanseListItem = UnitOfWork.Premiums.GetAll().Where(s => s.ISAdvancePremmium == ISAdvancePremmium.ISAdvance).ToListAdvance(),
                SalaryAdvancPremiumList = advancePaymentGrid.OrderBy(a => a.PremiumId).ToList(),
                EmployeeName = employee.GetFullName(),
                ExtraValue = employee.JobInfo.JobType == JobType.Designation ?
                                extraValue : employee.SalaryInfo?.ExtraValue ?? 0,
                ExtraGeneralValue = employee.JobInfo.JobType == JobType.Designation ?
                                extraGeneralValue : employee.SalaryInfo?.ExtraGeneralValue ?? 0,
                //SalayClassification = typeof(SalayClassification).DisplayFieldName(employee.JobInfo.SalayClassification.ToString()),
                SalayClassification = salayClassification == null
                        ? typeof(SalayClassification).DisplayFieldName(SalayClassification.Default.ToString())
                        : typeof(SalayClassification).DisplayFieldName(employee.JobInfo.SalayClassification.ToString()),
                IsDesignation = employee.JobInfo?.JobType == JobType.Designation,
                FileNumber = employee.SalaryInfo?.FileNumber,
                CanSubmit = ApplicationUser.Permissions.SalaryInfo_Save,
                SalaryId = salary?.SalaryId??0,
            };

            
        }

        public bool Save(int id, SalaryInfoFormModel model)
        {
            if (id <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.SalaryInfo_Save))
                return Fail(RequestState.NoPermission);

            if (UnitOfWork.Employees.FinancialNumIsExistedWithEmployee(id, model.FinancialNumber))
                return ModelState.AddError(m => model.FinancialNumber, SharedMessages.FinancialNumber);

            if (!ModelState.IsValid(model))
                return false;
            var empolyee = UnitOfWork.Employees.Find(id);
            var monthDate = UnitOfWork.Salaries.GetLastSalary().MonthDate;
            var premiums = UnitOfWork.Premiums.GetAll();
            var advancePayments = UnitOfWork.AdvancePayments.GetAll();
            var premiumDto = new Collection<PremiumDto>();
            var AdvanceP = new Collection<AdvanceP>();
            foreach (var premium in premiums)
            {
                var dto = new PremiumDto()
                {
                    Premium = premium,
                    Value = model.GeneralorSinglePremiumListItem.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?.Value ?? 0,
                    AllValue = model.GeneralorSinglePremiumListItem.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?.AllValue ?? 0,
                    PartOfvalue = model.GeneralorSinglePremiumListItem.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?.PartOfvalue ?? 0,
                    IsAvance = model.GeneralorSinglePremiumListItem.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?.ISAdvance ?? 0,
                    ValueIncpect = model.GeneralorSinglePremiumListItem.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?.Valuinspect ?? 0,
                    ISAdvancePremmium = model.GeneralorSinglePremiumListItem.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?.ISAdvancePremmium ?? 0,
                    IsTemporary = model.GeneralorSinglePremiumListItem.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?.IsTemporary ?? 0,
                    MonthDate = monthDate.Date,
                };
                premiumDto.Add(dto);

            }
            var AdvancePayment = new Collection<AdvancePayment>();

            foreach (var premium in premiums)
            {
                var dto1 = new AdvanceP()
                {
                    Premium = premium,
                    Value = model.AdvancPremiumList.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?.Value ?? 0,
                    //IsFrozen = model.AdvancPremiumList.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?. ?? 0,
                    //IsSubject = model.AdvancPremiumList.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?.IsSubject ?? 0,
                    //IsTemporary = model.AdvancPremiumList.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?.IsTemporary ?? 0,
                    //ISAdvanceInside = model.AdvancPremiumList.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?.ISAdvanceInside ?? 0,
                    //ISAdvancePremmium = model.AdvancPremiumList.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?.ISAdvancePremmium ?? 0,

                };
                AdvanceP.Add(dto1);
            }
            if (empolyee.SalaryInfo == null)
            {
                var salaryInfo = SalaryInfo.New(empolyee, model.BankBranchId, model.GuaranteeType, model.BondNumber,
                    model.BasicSalary, model.SecurityNumber, model.FinancialNumber, premiumDto
                    , model.FileNumber, model.ExtraValue, model.ExtraGeneralValue, model.GuaranteeTypeSafe, model.CourtId
                    , model.Alimony, model.ExtraValueBasicSalary, model.DiscountValueBasicSalary
                    ,model .FinancialDegree??0 ,model .FinancialBouns??0 
                   );
                empolyee.JobInfo.Modify().Bouns(model.Bouns);
                UnitOfWork.Employees.AddSalaryInfo(salaryInfo);
            }
            else
            {
                empolyee.SalaryInfo.Modify(empolyee, model.BankBranchId, model.GuaranteeType, model.BondNumber
                    , model.BasicSalary, model.SecurityNumber, model.FinancialNumber, premiumDto
                    , model.FileNumber, model.ExtraValue, model.ExtraGeneralValue, model.GuaranteeTypeSafe, model.CourtId
                    , model.Alimony, model.ExtraValueBasicSalary, model.DiscountValueBasicSalary
                    , model.FinancialDegree ?? 0, model.FinancialBouns ?? 0);
                empolyee.JobInfo.Modify().Bouns(model.Bouns);
            }

            UnitOfWork.Complete(n => n.SalaryInfo_Save, "قام بتحديث البيانات المالية");

            return SuccessEdit();
        }

        public SalaryInfoIndexModel EndedSalary()
        {
            var date2 = DateTime.Now;

            if (!HavePermission())
                return Null<SalaryInfoIndexModel>(RequestState.NoPermission);

            var grid = UnitOfWork.Employees.GetEmployeeWithoutSalaries(date2, 2).ToGridEmployee().ToList();

            return new SalaryInfoIndexModel()
            {
                SalaryInfoGrid = grid,
                CanSubmit = ApplicationUser.Permissions.SalaryInfo_Save,
            };
        }
    }
}