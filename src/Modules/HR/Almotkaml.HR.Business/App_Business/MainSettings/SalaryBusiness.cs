using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using Almotkaml.HR.Repository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class SalaryBusiness : Business, ISalaryBusiness
    {
        public SalaryBusiness(HumanResource humanResource)
            : base(humanResource)
        {

        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Salary && permission;

        public SalaryIndexModel ClipordIndex(SalaryIndexModel model)
        {
            var salary = UnitOfWork.Salaries.GetOpenedSalary().ToList();
            return new SalaryIndexModel()
            {

            };
        }

        public SalaryIndexModel Index()
        {
            if (!HavePermission())
                return Null<SalaryIndexModel>(RequestState.NoPermission);

            var salaryGrid = new List<SalaryGridRow>();
            var sal = UnitOfWork.Salaries.GetOpenedSalary();
            //****************************************************************


            //var employees = UnitOfWork.Employees.GetAll().ToList ();


            var salaries = UnitOfWork.Salaries.GetOpenedSalary().ToList();
            if (UnitOfWork.Salaries.FinancialImport())
            {
                salaries = salaries.Where(s => (s.IsImportExcel == true) && (s.IsRealSalary == false)).ToList();
            }

            var holiday = UnitOfWork.Holidays.GetAll().ToList();
            foreach (var salary in salaries)
            {
                var employees = salary.Employee;

                var DaysWithoutPayMonths = employees.Vacations.Any(e => e.VacationType.VacationEssential == VacationEssential.WithoutPay) ? 
                    employees.Vacations?.Where(e => e.VacationType.VacationEssential == VacationEssential.WithoutPay)?.Select(v => v.WithoutPayMonths)?.Single().ToDeserializedObject<List<SalaryMonthsListItem>>():null;
                var SalaryDays = DaysWithoutPayMonths?.Where(g => g.Year == salary.MonthDate.Year && g.Month == salary.MonthDate.Month).Sum(m => m.CountDays) ?? 30;

                if ((employees.JobInfo ? .JobType==JobType.Contract && employees.JobInfo?.EmploymentValues!=null && employees.JobInfo? .EmploymentValues.ContractDateTo < salary.MonthDate)|| (employees.JobInfo?.JobType == JobType.Designation && SalaryDays > 0 && employees.EndedServices == null)
                    ||(employees.EndedServices != null && (employees.EndedServices.LastSalaryMonth .Year >1&& employees.EndedServices .LastSalaryMonth > salary.MonthDate)))
                { 

                var EmpSal = new EmployeeSalary()
                {
                    Subsistence =salary?.Subsistence(Settings)??0,
                    SalaryDays= SalaryDays,
                    BasicSalary = salary?.BasicSalary ?? 0,
                    ExtraValue = salary?.ExtraValue ?? 0,
                    ExtraGeneralValue = salary?.ExtraGeneralValue ?? 0,
                    AbsenceDays = salary?.AbsenceDayEmployee(salary.MonthDate) ?? 0,
                    SanctionDays = salary?.SanctionDayEmployee(salary.MonthDate) ?? 0,
                    ExemptionTax = salary?.ExemptionTax(Settings) ?? 0,
                    Tadawel = decimal.Parse(string.Format("{0:0.000}", salary?.Employee.SalaryInfo.Tadawl * 1000 / 1000)),
                    AdvancePeymentNOtFreez = salary?.AdvancePeymentNOtFreez() ?? 0,
                    AdvancePeymentFreez = salary?.AdvancePeymentFreez() ?? 0,
                    DiscountPrimuimm = salary?.DiscountPrimuimm() ?? 0,
                    VacationDaysSick = salary?._VacationDaysSick() ?? 0,
                    GuaranteeType = salary?.Employee?.SalaryInfo?.GuaranteeType ?? 0,
                    GroupLifeChich = salary?.Employee?.SalaryInfo?.GroupLifeChich ?? false,
                    ExtraWorkHoures = salary?.ExtraWorksDays(Settings, holiday) ?? 0,
                    ExtraWorkVacationHoures = salary?.ExtraWorkVacationDays(Settings, holiday) ?? 0,
                    EmpPremium = salary?.EmpPremium() ?? 0,
                    EmpDiscount = salary?.EmpDiscountByMonthDate() ?? 0,
                    Advance = salary?.EmpAdvance() ?? 0,
                    SanctionDiscount=salary?.SanctionDiscount()??0,
                   
                };
                EmpSal.CalculateSalary(Settings);
                

                var row = new SalaryGridRow()
                {
                    SalaryId = salary.SalaryId,
                    EmloyeeId = salary.EmployeeId,
                    EmployeeName = salary.Employee?.GetFullName(),
                    BasicSalary = EmpSal.BasicSalary,
                    FinalSalary = EmpSal.FinalSalary,
                    TotalSalary = EmpSal.TotalSalary,
                    IsSuspended = salary.IsSuspended,
                    SuspendedNote = salary.SuspendedNote,
                    JobNumber = salary.Employee?.JobInfo?.JobNumber.ToString() ?? "",
                    MonthDate = salary.MonthDate.FormatToString(),
                    TotalDiscount = EmpSal.TotalDiscount,
                    NetSalary = EmpSal.NetSalary,
                };

                salaryGrid.Add(row);
                }
            }
            //****************************************************************
            var grid1 = UnitOfWork.Salaries.GetHistorySubsended().ToGridSubsended().ToList();
            var singleSalaryGrid = UnitOfWork.HistorySubsended.GetAll().Where(d => d.ISSubsended == true).ToGridSingleSalary(Settings).ToList();
            var grid = salaryGrid.ToList();

            var salaryLast = UnitOfWork.Salaries.GetLastSalary();
            //قيمة صافي كل المرتبات
            decimal sumFinalSalary = grid.Where(a => a.IsSuspended = false).Select(s => s.FinalSalary).Sum();
            string sumFinalSalaryString = string.Format("{0:#,#.00}", sumFinalSalary);


            //مجموع الخصميات
            var sumTotalDiscount = grid.Where(a => a.IsSuspended = false).Select(s => s.TotalDiscount).Sum();
            string sumTotalDiscountString = string.Format("{0:#,#.00}", sumTotalDiscount);

            //مجموع اجمالي المرتبات
            var sumTotalSalary = grid.Where(a => a.IsSuspended = false).Select(s => s.TotalSalary).Sum();
            string sumTotalSalaryString = string.Format("{0:#,#.00}", sumTotalSalary);
            //
            DateTime monthDate;
            monthDate = salaryLast?.MonthDate ?? Settings.Date;

            return new SalaryIndexModel()
            {
                SubsendedSalaryGrid = grid1,
                SingleSalaryGrid = singleSalaryGrid,

                SalaryGrid = grid,
                SumFinalSalary = sumFinalSalaryString,
                SumTotalDiscount = sumTotalDiscountString,
                SumTotalSalary = sumTotalSalaryString,
                MonthDate = monthDate.FormatToString(),
                totalGridRow = new TotalGrid()
                {

                },
                AdvancePaymentReportModel = new AdvancePaymentReportModel()
                {
                    Month = monthDate.Month,
                    Year = monthDate.Year
                },
                SocialSecurityFundReportModel = new SocialSecurityFundReportModel()
                {
                    Month = monthDate.Month,
                    Year = monthDate.Year
                },
                SolidarityFundReportModel = new SolidarityFundReportModel()
                {
                    Month = monthDate.Month,
                    Year = monthDate.Year
                },
                TaxReportModel = new TaxReportModel()
                {
                    Month = monthDate.Month,
                    Year = monthDate.Year
                },
                SalaryFormReportModel = new SalaryFormReportModel()
                {
                    Month = monthDate.Month,
                    Year = monthDate.Year,
                    JobList = UnitOfWork.Jobs.GetAll().ToList(),
                    DivisionList = UnitOfWork.Divisions.GetAll().ToList()
                },
                SalaryCardReportModel = new SalaryCardReportModel()
                {
                    Month = monthDate.Month,
                    Year = monthDate.Year
                },
                ClipboardBankingReportModel = new ClipboardBankingReportModel()
                {
                    Month = monthDate.Month,
                    Year = monthDate.Year,
                    BankList = UnitOfWork.Banks.GetAll().ToList(),
                },
                SalariesTotalReportModel = new SalariesTotalReportModel()
                {
                    Month = monthDate.Month,
                    Year = monthDate.Year,
                },
                SocialSecurityFundBondNumber = salaryLast?.SocialSecurityFundBondNumber,
                SolidarityFundBondNumber = salaryLast?.SolidarityFundBondNumber,
                TaxBondNumber = salaryLast?.TaxBondNumber,
                CanSpent = ApplicationUser.Permissions.Salary_Spent,
                CanEdit = ApplicationUser.Permissions.Salary_Edit,
                CanSuspended = ApplicationUser.Permissions.Salary_Suspend,
                CanClose = ApplicationUser.Permissions.Salary_Close,
                CanUpdate = ApplicationUser.Permissions.Salary_Update,
                CanFreeze = ApplicationUser.Permissions.Salary_Freeze,
                CanAllow = ApplicationUser.Permissions.Salary_Allow,
                AdvancePremiumFreezeState = UnitOfWork.Salaries.AdvancePremiumFreeze1(),
                FinancialImportState = UnitOfWork.Salaries.FinancialImport()

            };
        }

        public bool AdvancePremiumFreeze(bool IsActive)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Allow))
                return Fail(RequestState.NoPermission);

            var salaries = UnitOfWork.Salaries.GetOpenedSalary();

            foreach (var salary in salaries)
            {
                salary.Employee.SalaryInfo.AdvancePremiumFreeze(IsActive);
            }

            if (IsActive)
                UnitOfWork.Complete(n => n.AdvancePremium_FreezeState, "تم تجميد سلفه داخلية ");
            else
                UnitOfWork.Complete(n => n.DEAdvancePremium_FreezeState, " تم تجميد سلفه خارجيه ");
            return true;
        }

        public bool FinancialImport(bool IsActive)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Allow))
                return Fail(RequestState.NoPermission);

            var salaries = UnitOfWork.Salaries.GetOpenedSalary();

            foreach (var salary in salaries)
            {
                salary.Employee.SalaryInfo.FinancialImport(IsActive);
                salary.Modify()

            .IsImportExcel(false)
               .IsRealSalary(true)
                 .Confirm();
            }
            if (IsActive)
                UnitOfWork.Complete(n => n.RealSalary_State, "احتساب المرتبات الفعلية ");
            else
                UnitOfWork.Complete(n => n.FinancialImport_State, " استراد المرتبات مدعومة من الخزانة العامة ");
            return true;


        }

        public bool Create(SalaryFormModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var employee = UnitOfWork.Employees.Find(model.EmployeeId);

            var salary = Salary.New()
                .WithMonthDate(model.MonthDate.ToDateTime())
                .WithEmployee(model.EmployeeId)
                .WithJobNumber(model.JobNumber)
                .WithAbsenceDays(model.AbsenceDays)
                .WithExtraValue(model.ExtraValue)
                .WithExtraGeneralValue(model.ExtraGeneralValue)
                .WithBankBranch(model.BankBranchId)
                .WithBondNumber(model.BoundNumber)
                .WithFileNumber(model.FileNumber)
                .WithBasicSalary(model.BasicSalary)
                .WithAdvancePremiumInside(model.AdvancePremiumInside)
                .WithAdvancePremiumOutside(model.AdvancePremiumOutside)
                .WithSanction(model.Sanction)
                .WithAccumulatedValue(model.AccumulatedValue)
                .WithRewindValue(model.RewindValue)
                .WithSalaryPremium(employee)
                .WithIAdvancePaymentDetailsHolder(employee)
                .WithsickVacation(model.SickVacation)
                .WithsickLeave(model.SickLeave)
                .WithsolidarityFund(model.SolidarityFund)
                .Withsubsistence(model.Subsistence)
                .WithcompanyShare(model.CompanyShare)
                .WithemployeeShare(model.EmployeeShare)
                .WithsafeShare(model.SafeShare)
                .WithsubjectSalary(model.SubjectSalary)
                .WithstampTax(model.StampTax)
                .WithjihadTax(model.JihadTax)
                .WithtotalDiscount(model.TotalDiscount)
                .WithincomeTax(model.IncomeTax)
                .WithexemptionTax(model.ExemptionTax)
                .WithnetSalary(model.NetSalary)
                .WithtotalSalary(model.TotalSalary)
                .WithextraWork(model.ExtraWork)
                .Withabsence(model.Absence)
                .WithextraWorkVacationy(model.ExtraWorkVacation)
                .WithfinalSalary(model.FinalSalary)
                .WithrewardValue(model.RewardValue)
                .WithalimonyValue(model.Absence)
                .WithClampExtraValue (employee.JobInfo?.SalayClassification == SalayClassification.Clamp ? (model.BasicSalary) * Convert.ToDecimal(0.4): 0)
                .Biuld();
            //(model.BasicSalary) * Convert.ToDecimal(0.4)
            UnitOfWork.Salaries.Add(salary);

            UnitOfWork.Complete(n => n.Salary_Close, "تم اغلاق الشهر " + " ");

            return SuccessCreate();

        }

        public SalaryFormModel Find(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Edit))
                return Null<SalaryFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<SalaryFormModel>(RequestState.BadRequest);

            var salary = UnitOfWork.Salaries.Find(id);
            var employee = UnitOfWork.Employees.Find(salary.EmployeeId);


            var salaryLast = UnitOfWork.Salaries.GetLastSalary();
            if (salary == null)
                return Null<SalaryFormModel>(RequestState.NotFound);

            //*********************************
            var employees = UnitOfWork.Employees.GetEmployeeNameById(employee.EmployeeId);


            var DaysWithoutPayMonths = employees.Vacations.Any(e => e.VacationType.VacationEssential == VacationEssential.WithoutPay) ?
                    employees.Vacations?.Where(e => e.VacationType.VacationEssential == VacationEssential.WithoutPay)?.Select(v => v.WithoutPayMonths)?.Single().ToDeserializedObject<List<SalaryMonthsListItem>>()
                    : null;
            var SalaryDays = DaysWithoutPayMonths?.Where(g => g.Year == salary.MonthDate.Year && g.Month == salary.MonthDate.Month).Sum(m => m.CountDays) ?? 30;

            var advancePaymentGrid = new HashSet<SalaryAdvancePymentListItem>();
            if (salary.AdvancePaymentDetails != null && salary.AdvancePaymentDetails.Count() > 0)
            {
                foreach (var ls in salary.Employee.AdvancePayments)
                {
                    var salaryEmp = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy(ls.DeductionDate).Where(a => a.AdvancePaymentId == ls.AdvancePaymentId);
                    var AdvanceRepayment = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(ls.AdvancePaymentId);
                    var empSalary = salaryEmp.Select(s => s.Value).Sum() + AdvanceRepayment.Select(s => s.PaymentValue).Sum();
                    var empSalary2 = salary.AdvancePaymentDetails?.Where(a => a.AdvancePaymentId == ls.AdvancePaymentId).FirstOrDefault();
                  
                    var row = new SalaryAdvancePymentListItem()
                    {
                        PremiumId = ls.PremiumId,
                        EmployeeID = ls.EmployeeId,
                        AllValue = ls.AllValue,
                        Value = empSalary2?.Value ?? 0,
                    };
                    advancePaymentGrid.Add(row);
                }

            }
            var holiday = UnitOfWork.Holidays.GetAll().ToList();
            var EmpSal = new EmployeeSalary()
            {//ClampExtra=salary.ClampValue(Settings),
                BasicSalary = salary?.BasicSalary?? 0,
                ExtraValue = salary?.ExtraValue ?? 0,
                SalaryDays= SalaryDays,
                ExtraGeneralValue = salary?.ExtraGeneralValue ?? 0,
                AbsenceDays = salary?.AbsenceDayEmployee(salary.MonthDate) ?? 0,
                SanctionDays = salary?.SanctionDayEmployee(salary.MonthDate) ?? 0,
                ExemptionTax = salary?.ExemptionTax(Settings) ?? 0,
                Tadawel = decimal.Parse(string.Format("{0:0.000}", salary?.Employee.SalaryInfo.Tadawl * 1000 / 1000)),
                AdvancePeymentNOtFreez = salary?.AdvancePeymentNOtFreez() ?? 0,
                AdvancePeymentFreez = salary?.AdvancePeymentFreez() ?? 0,
                DiscountPrimuimm = salary?.DiscountPrimuimm() ?? 0,
                VacationDaysSick = salary?._VacationDaysSick() ?? 0,
                VacationDaysSickLeave= salary?._VacationDaysLeave()??0,
                GuaranteeType = salary?.Employee?.SalaryInfo?.GuaranteeType ?? 0,
                GroupLifeChich = salary?.Employee?.SalaryInfo?.GroupLifeChich ?? false,
                ExtraWorkHoures = salary?.ExtraWorksDays(Settings, holiday) ?? 0,
                ExtraWorkVacationHoures = salary?.ExtraWorkVacationDays(Settings, holiday) ?? 0,
                EmpPremium = salary?.EmpPremium() ?? 0,
                EmpDiscount = salary?.EmpDiscount() ?? 0,
                Advance = salary?.EmpAdvance() ?? 0,
                AlimonyValue=salary?.AlimonyValue??0,
                Subsistence=salary?. Subsistence(Settings)??0,

                
            };

            EmpSal.CalculateSalary(Settings);
            //*********************************
            var monthDate = UnitOfWork.Salaries.GetLastSalary()?.MonthDate ?? Settings.Date;
            return new SalaryFormModel()
            {
                
                Subsistence = EmpSal?.Subsistence ?? 0,
                RewardValue = salary?.RewardValue() ?? 0,
                SafeShare = EmpSal.SafeShare,
                TotalDiscount = EmpSal.TotalDiscount,
                SalaryId = id,
                JobNumber = salary.JobNumber,
                AdvancePremiumInside = salary.InstallmentValueAdvancePremiumInside(),
                AdvancePremiumOutside = salary.InstallmentValueAdvancePremiumOutside(),
                BankBranchId = salary.BankBranchId,
                BankBranchName = salary.BankBranch?.Name,
                BankId = salary.BankBranch?.BankId ?? 0,
                BankName = salary.BankBranch?.Bank?.Name,
                BasicSalary = EmpSal.BasicSalary,
                BoundNumber = salary.BondNumber,
                CompanyShare = EmpSal.CompanyShare,
                Date = salary.Date.FormatToString(),
                EmployeeId = salary.EmployeeId,
                EmployeeName = salary.Employee?.GetFullName(),
                EmployeeShare = EmpSal.EmpShare,
                ExemptionTax = EmpSal.ExemptionTax,
                ExtraWorkHoures = EmpSal.ExtraWorkHoures,
                ExtraWorkVacationHoures = EmpSal.ExtraWorkVacationHoures,
                IncomeTax = EmpSal.IncomeTax,
                JihadTax = EmpSal.JihadTax,
                GroupLife = EmpSal.Grouplife,
                Month = salary.Month,
                NetSalary = EmpSal.NetSalary,
                PrepaidSalary = salary.PrepaidSalary,
                Sanction = EmpSal.SanctionDiscount,
                SickVacation = salary.SickVacation(Settings),
                SickLeave = salary.SickLeave(Settings),
                SolidarityFund = EmpSal.SolidarityFund,
                StampTax = EmpSal.StampTax,
                SubjectSalary = salary.SubjectSalary1(Settings),
                Subject = EmpSal.SubjectSalary,
                FinalSalary = EmpSal.FinalSalary,
                TotalSalary = EmpSal.TotalSalary,
                Absence = EmpSal.Absence,
                ExtraWork = EmpSal?.ExtraWork ?? 0,
                ExtraWorkVacation = EmpSal.ExtraWorkVacation,
                MonthDate = salary.MonthDate.ToString("yyyy-MM"),
                ExtraValue = salary.ExtraValue,
                ExtraGeneralValue = salary.ExtraGeneralValue,
                AccumulatedValue = salary.accumulatedValue(),
                RewindValue = salary.rewindValue(),
                Tadawl = salary.Tadawel(),
                Alimony=EmpSal?.AlimonyValue??0,
                SalaryPremiumList = UnitOfWork.Salaries.GetSalaryPremiumBy(salary.SalaryId).ToList(),
                SalaryAdvancPremiumList = advancePaymentGrid.OrderBy(a => a.PremiumId).ToList(),
                TemporaryList = UnitOfWork.Premiums.GetAll().Where(d => d.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance && d.IsTemporary == IsTemporary.IsTemporary && d.GeneralorSingle == GeneralorSingle.Single).ToTemList().ToList(),
                GeneralorSinglePremium = UnitOfWork.Premiums.GetAll().Where(d => d.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance && d.IsTemporary == IsTemporary.IsNotTemporary && d.GeneralorSingle == GeneralorSingle.General).ToGSList(),
                GeneralorSinglePremiumListItem = UnitOfWork.Employees.GetGeneralorSingleEmployeePremium(employee.EmployeeId, monthDate).ToGTemList().ToList(),
                TemporaryPremiumList = UnitOfWork.Salaries.GetTemSalaryPremiumBy(salary.SalaryId).ToTemList().ToList(),
                NotTemporaryList = UnitOfWork.Premiums.GetAll().Where(d => d.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance && d.IsTemporary == IsTemporary.IsNotTemporary).ToTemList().ToList(),
                AdvanseListItem = UnitOfWork.Premiums.GetAll().Where(s => s.ISAdvancePremmium == ISAdvancePremmium.ISAdvance).ToListAdvance(),
                NotTemporaryPremiumList = UnitOfWork.Employees.GetTemEmployeePremiumBy(salary.EmployeeId, salary.MonthDate).ToTemList().ToList(),
                NotTemporaryPremiumList1 = UnitOfWork.Employees.GetTemEmployeePremiumBy(salary.EmployeeId, salary.MonthDate).ToTemList1().ToList(),
                PremiumList = UnitOfWork.Premiums.GetAll().ToList(),
             
                TemporaryPremium = new TemporaryPremiumModel()
                {
                    TemporaryPremiumGrid = UnitOfWork.Salaries.GetTemporaryPremium(salary.SalaryId).ToGrid()
                },
                CanSubmit = ApplicationUser.Permissions.Salary_Edit,
            };
        }

        public SalaryFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Spent))
                return Null<SalaryFormModel>(RequestState.NoPermission);

            var salaryLast = UnitOfWork.Salaries.GetLastSalary();

            DateTime monthDate;
            monthDate = salaryLast?.MonthDate.AddMonths(1) ?? Settings.Date;

            return new SalaryFormModel()
            {
                MonthDate = monthDate.FormatToString(),
            };
        }
        public string GetMonthDate()
        {

            var salaryLast = UnitOfWork.Salaries.GetLastSalary();

            DateTime monthDate;
            monthDate = salaryLast?.MonthDate ?? Settings.Date;


            return monthDate.FormatToString();
        }

        public bool Spent(SalaryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Spent))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var employees = UnitOfWork.Employees.GetAll();

            if (employees == null)
                return false;

            var salaryLast = UnitOfWork.Salaries.GetLastSalary();

            if (salaryLast != null && !salaryLast.IsClose)
                return false;

            DateTime monthDate;
            monthDate = salaryLast?.MonthDate.AddMonths(1) ?? Settings.Date;

            var holiday = UnitOfWork.Holidays.GetAll().ToList();

            var salaryUnits = UnitOfWork.SalaryUnits.GetAll().ToList();
            var salaryISsubsended = UnitOfWork.Salaries.GetAll().Where(s => s.IsSuspended == true).ToList();


            DateTime monthDate2;
            monthDate2 = salaryLast?.MonthDate ?? Settings.Date;
            foreach (var employee in employees)
            {
                employee.SalaryInfo?.GetSalary(monthDate, monthDate2, model.Date.ToDateTime(), holiday, salaryISsubsended, Settings
                       , salaryUnits.Where(s => s.SalayClassification == employee.JobInfo.SalayClassification).ToList());
            }

            UnitOfWork.Complete(n => n.Salary_Spent, "تم اضافة Salary Spent");

            return SuccessCreate();
        }

        public bool ImportData(SalaryIndexModel model)
        {
            var salaries1 = UnitOfWork.Salaries.GetAll().Where(f => f.IsClose == false);
            foreach (var salary in salaries1)
            {
                salary.Employee.SalaryInfo.FinancialImport(false);
                salary.Modify()

            .IsImportExcel(false)
               .IsRealSalary(true)
                 .Confirm();
            }
            UnitOfWork.Complete(n => n.Salary_Update, "تم تعديل في المرتبات");
            return SuccessEdit();

        }
        public bool Update(SalaryIndexModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Update))
                return Fail(RequestState.NoPermission);
            var salaries = UnitOfWork.Salaries.GetOpenedSalary().ToList();



            var monthDate = salaries?.FirstOrDefault()?.MonthDate != null ? salaries.FirstOrDefault().MonthDate : Settings.Date;

            var employees = UnitOfWork.Employees.GetEmployeeWithoutSaraies(monthDate).ToList();
           
            if (!employees.Any() && !salaries.Any())
                return false;

            var holiday = UnitOfWork.Holidays.GetAll().ToList();
            var salaryUnits = UnitOfWork.SalaryUnits.GetAll().ToList();
            var salaryLast = UnitOfWork.Salaries.GetLastSalary();

            DateTime monthDate2;
            monthDate2 = salaryLast?.MonthDate ?? Settings.Date;
            //************************************************************
            foreach (var salary in salaries)
            {
                var EmpSal = new EmployeeSalary()
                {Subsistence=salary?.Subsistence(Settings)??0,
                    BasicSalary = salary?.BasicSalary ?? 0,
                    ExtraValue = salary?.ExtraValue ?? 0,
                    ExtraGeneralValue = salary?.ExtraGeneralValue ?? 0,
                    AbsenceDays = salary?.AbsenceDayEmployee(salary.MonthDate) ?? 0,
                    SanctionDays = salary?.SanctionDayEmployee(salary.MonthDate) ?? 0,
                    ExemptionTax = salary?.ExemptionTax(Settings) ?? 0,
                    Tadawel = decimal.Parse(string.Format("{0:0.000}", salary?.Employee.SalaryInfo.Tadawl * 1000 / 1000)),
                    AdvancePeymentNOtFreez = salary?.AdvancePeymentNOtFreez() ?? 0,
                    AdvancePeymentFreez = salary?.AdvancePeymentFreez() ?? 0,
                    DiscountPrimuimm = salary?.DiscountPrimuimm() ?? 0,
                    VacationDaysSick = salary?._VacationDaysSick() ?? 0,
                    GuaranteeType = salary?.Employee?.SalaryInfo?.GuaranteeType ?? 0,
                    GroupLifeChich = salary?.Employee?.SalaryInfo?.GroupLifeChich ?? false,
                    ExtraWorkHoures = salary?.ExtraWorksDays(Settings, holiday) ?? 0,
                    ExtraWorkVacationHoures = salary?.ExtraWorkVacationDays(Settings, holiday) ?? 0,
                    EmpPremium = salary?.EmpPremiumByMonthDate() ?? 0,
                    EmpDiscount = salary?.EmpDiscountByMonthDate() ?? 0,
                    Advance = salary?.EmpAdvance() ?? 0,
                    AlimonyValue = salary?.Employee?.SalaryInfo?.Alimony ?? 0,
                    
                };
                EmpSal.CalculateSalary(Settings);

                //************************************************************
                salary.Update(holiday, employees, Settings, salaryUnits.ToList(), EmpSal, salary);
            }

            //*****************************************************************
            var lastSal = UnitOfWork.Salaries.GetSalaryByMonth(monthDate.Year, monthDate.Month).ToList();        
            var filter = UnitOfWork.Salaries.GetSalaryByMonth(monthDate.Year, monthDate.Month);
            if (filter.Select(p => p.IsImportExcel).First() == true)
            {
                lastSal = lastSal.Where(s => (s.IsImportExcel == true) && (s.IsRealSalary == false) && (s.IsSuspended == false)).ToList();
            }
            else
            {
                lastSal = lastSal.Where(s => (s.IsImportExcel == false) && (s.IsRealSalary == true) && (s.IsSuspended == false)).ToList();
            }
            var salaryImprovements = UnitOfWork.SalariesImprovements.GetAll().Where(s => s.MonthDate == monthDate).FirstOrDefault();
            if (salaryImprovements == null)
            { 
                var salaryImprovement = new SalaryImprovement()
                {
                    MonthDate = monthDate,
                    Year = monthDate.Year,
                    Month = monthDate.Month,
                    AbsenceValue = lastSal.Sum(s => s.AbsenceValue),
                    Sanction = lastSal.Sum(s => s.Sanction),
                    AccumulatedValue = lastSal.Sum(s => s.AccumulatedValue),
                    SickVacationValue = lastSal.Sum(s => s.SickVacationValue),
                    SickLeaveValue = lastSal.Sum(s => s.SickLeaveValue),
                    SubsistenceValue = lastSal.Sum(s => s.SubsistenceValue),
                    Reward = lastSal.Sum(s => s.Reward),
                    CompanyShareValue = lastSal.Sum(s => s.CompanyShareValue),
                    EmployeeShareValue = lastSal.Sum(s => s.EmployeeShareValue),
                    SafeShareValue = lastSal.Sum(s => s.SafeShareValue),
                    SubjectSalaryValue = lastSal.Sum(s => s.SubjectSalaryValue),
                    StampTaxValue = lastSal.Sum(s => s.StampTaxValue),
                    JihadTaxValue = lastSal.Sum(s => s.JihadTaxValue),
                    TotalDiscountValue = lastSal.Sum(s => s.TotalDiscountValue),
                    IncomeTaxValue = lastSal.Sum(s => s.IncomeTaxValue),
                    ExemptionTaxValue = lastSal.Sum(s => s.ExemptionTaxValue),
                    NetSalaryValue = lastSal.Sum(s => s.NetSalaryValue),
                    TotalSalaryValue = lastSal.Sum(s => s.TotalSalaryValue),
                    ExtraWorkValue = lastSal.Sum(s => s.ExtraWorkValue),
                    ExtraWorkVacationValue = lastSal.Sum(s => s.ExtraWorkVacationValue),
                    FinalSalaryValue = lastSal.Sum(s => s.FinalSalaryValue),
                    AlimonyValue = lastSal.Sum(s => s.AlimonyValue),
                    ClampExtraValue = lastSal.Sum(s => s.ClampExtraValue),
                    BasicSalary = lastSal.Sum(s => s.BasicSalary),
                    DifrancessSetting = lastSal.Sum(s => s.DifrancessSetting),
                    Tadawel = lastSal.Sum(s => s.tadawel),
                    RewindValue = lastSal.Sum(s => s.RewindValue),
                    SolidarityFundValue = lastSal.Sum(s => s.SolidarityFundValue),
                    ExtraGeneralValue= lastSal.Sum(s => s.ExtraGeneralValue),
                    ExtraValue= lastSal.Sum(s => s.ExtraValue),
                    WithoutPay= lastSal.Sum(s => s.WithoutPay),
                    PremiumBounList = PremiumBounOrkDiscountList(lastSal, monthDate, DiscountOrBoun.Boun).ToSerializedObject(),
                    PremiumDiscountList = PremiumBounOrkDiscountList(lastSal, monthDate, DiscountOrBoun.Discount).ToSerializedObject(),
                };

                UnitOfWork.SalariesImprovements.Add(salaryImprovement);
            }else
            {
                salaryImprovements.Modify()
                    .absence(lastSal.Sum(s => s.AbsenceValue) ?? 0)
                    .Sanction(lastSal.Sum(s => s.Sanction))
                    .AccumulatedValue(lastSal.Sum(s => s.AccumulatedValue))
                    .sickVacation(lastSal.Sum(s => s.SickVacationValue) ?? 0)
                    .sickLeave(lastSal.Sum(s => s.SickLeaveValue) ?? 0)
                    .subsistence(lastSal.Sum(s => s.SubsistenceValue) ?? 0)
                    .rewardValue(lastSal.Sum(s => s.Reward) ?? 0)
                    .companyShare(lastSal.Sum(s => s.CompanyShareValue) ?? 0)
                    .employeeShare(lastSal.Sum(s => s.EmployeeShareValue) ?? 0)
                    .safeShare(lastSal.Sum(s => s.SafeShareValue) ?? 0)
                    .subjectSalary(lastSal.Sum(s => s.SubjectSalaryValue) ?? 0)
                    .stampTax(lastSal.Sum(s => s.StampTaxValue) ?? 0)
                    .jihadTax(lastSal.Sum(s => s.JihadTaxValue) ?? 0)
                    .totalDiscount(lastSal.Sum(s => s.TotalDiscountValue) ?? 0)
                    .incomeTax(lastSal.Sum(s => s.IncomeTaxValue) ?? 0)
                    .exemptionTax(lastSal.Sum(s => s.ExemptionTaxValue) ?? 0)
                    .netSalary(lastSal.Sum(s => s.NetSalaryValue) ?? 0)
                    .totalSalary(lastSal.Sum(s => s.TotalSalaryValue) ?? 0)
                    .alimonyValue(lastSal.Sum(s => s.AlimonyValue) ?? 0)
                    .finalSalary(lastSal.Sum(s => s.FinalSalaryValue) ?? 0)
                    .solidarityFund(lastSal.Sum(s => s.SolidarityFundValue) ?? 0)
                    .BasicSalary(lastSal.Sum(s => s.BasicSalary))
                    .extraWork(lastSal.Sum(s => s.ExtraWorkValue) ?? 0)
                    .extraWorkVacation(lastSal.Sum(s => s.ExtraWorkVacationValue) ?? 0)
                    .ClampExtraValue(lastSal.Sum(s => s.ClampExtraValue) ?? 0)
                    .tadawel(lastSal.Sum(s => s. tadawel))  
                    .PremiumBounList(PremiumBounOrkDiscountList(lastSal, monthDate, DiscountOrBoun.Boun).ToSerializedObject())
                    .PremiumDiscountList(PremiumBounOrkDiscountList(lastSal, monthDate, DiscountOrBoun.Discount).ToSerializedObject())
                    .Confirm();

            }
            UnitOfWork.Complete(n => n.Salary_Update);

            //*****************************************************************

            var salaryISsubsended = UnitOfWork.Salaries.GetAll().Where(s => s.IsSuspended == true).ToList();

            foreach (var employee in employees)
            {
                employee.SalaryInfo?.GetSalary(monthDate, monthDate2, DateTime.Now, holiday, salaryISsubsended, Settings
                    , salaryUnits.ToList());

            }

            UnitOfWork.Complete(n => n.Salary_Update, "تم تعديل في المرتبات");

            var historey = UnitOfWork.HistorySubsended.GetAll().ToList()
            .Where(s => s.MonthDate.ToDateTime().Date.Year >= monthDate.Year &&
                       s.MonthDate.ToDateTime().Date.Year <= monthDate.Year &&
                       s.MonthDate.ToDateTime().Date.Month >= monthDate.Month &&
                       s.MonthDate.ToDateTime().Date.Month <= monthDate.Month);

            foreach (var row in salaries.Where(s => s.MonthDate.Year >= monthDate.Year && s.MonthDate.Year <= monthDate.Year && s.MonthDate.Month >= monthDate.Month && s.MonthDate.Month <= monthDate.Month && s.IsSuspended == true))
            {
                foreach (var row2 in historey.Where(s => s.SalaryId == row.SalaryId))
                {
                    row2.Modify()
                 .ISSubsended(false)
                 .Confirm();
                }
            }
            UnitOfWork.Complete(n => n.AddSupsended);
            model.SalaryGrid = UnitOfWork.Salaries.GetOpenedSalary().ToGrid(Settings).ToList();
            model.AdvancePaymentFrozenListItem = GetEmployeeWithPremium(monthDate);
            model.AdvancePaymentFrozenListItemG = UnitOfWork.Premiums.GetAll().Where(s => s.ISAdvancePremmium == ISAdvancePremmium.ISAdvance && s.IsFrozen == IsFrozen.IsFrozen).ToCheckList();

            return true;
        }

        public bool Close(SalaryIndexModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Close))
                return Fail(RequestState.NoPermission);

            var salaries = UnitOfWork.Salaries.GetOpenedSalary();

            foreach (var row in salaries)
            {
                row.Closed();
            }
            //======
            var employees = UnitOfWork.Employees.GetAll().ToList();/////////get without endservices

            if (employees == null)
                return false;

            var salaryLast = UnitOfWork.Salaries.GetLastSalary();


            if (salaryLast != null && !salaryLast.IsClose)
                return false;

            DateTime monthDate;
            monthDate = salaryLast?.MonthDate.AddMonths(1) ?? Settings.Date;


            DateTime monthDate2;
            monthDate2 = salaryLast?.MonthDate ?? Settings.Date;
            var holiday = UnitOfWork.Holidays.GetAll().ToList();

            var salaryUnits = UnitOfWork.SalaryUnits.GetAll().ToList();
            var salaryISsubsended = UnitOfWork.Salaries.GetAll().Where(s => s.IsSuspended == true && s.MonthDate == monthDate2).ToList();


            foreach (var employee in employees)
            {
                var employeeSalary = UnitOfWork.Employees.GetAllNew(monthDate).ToList();
                var employeePremium = new List<EmployeePremium>();
                var premiums = UnitOfWork.Premiums.GetAll();
                var employeePremiumList = UnitOfWork.Employees.GetTemEmployeePremiumBy(employee.EmployeeId, monthDate2).ToNotTemList().ToList();
                employeePremium.AddRange(
                                 employeePremiumList.Select(
                                     ep => new EmployeePremium()
                                     {
                                         PremiumId = ep.PremiumId,
                                         EmployeeId = ep.EmployeeId,
                                         Value = ep?.Value ?? 0,
                                         ISAdvancePremmium = ep?.ISAdvancePremmium ?? 0,
                                         IsTemporary = ep?.IsTemporary ?? 0,
                                         MonthDate = monthDate,
                                     })
                                  );
                employee.SalaryInfo?.GetSalary(monthDate, monthDate2, DateTime.Now, holiday, salaryISsubsended
                    , Settings, salaryUnits.ToList());

                employee.Update(employeePremium);
            }
            //======

            UnitOfWork.Complete(n => n.Salary_Close);
            //*****************************************************************
            var lastSal = UnitOfWork.Salaries.GetSalaryByMonth(monthDate.Year, monthDate.Month).ToList();
            var filter = UnitOfWork.Salaries.GetSalaryByMonth(monthDate.Year, monthDate.Month);
            if (filter.Select(p => p.IsImportExcel).First() == true)
            {
                lastSal = lastSal.Where(s => (s.IsImportExcel == true) && (s.IsRealSalary == false) && (s.IsSuspended == false)).ToList();
            }
            else
            {
                lastSal = lastSal.Where(s => (s.IsImportExcel == false) && (s.IsRealSalary == true) && (s.IsSuspended == false)).ToList();
            }
            var salaryImprovements = UnitOfWork.SalariesImprovements.GetAll().Where(s => s.MonthDate == monthDate).FirstOrDefault();
            if (salaryImprovements == null)
            {
                var salaryImprovement = new SalaryImprovement()
                {
                    MonthDate = monthDate,
                    Year = monthDate.Year,
                    Month = monthDate.Month,
                    AbsenceValue = lastSal.Sum(s => s.AbsenceValue),
                    Sanction = lastSal.Sum(s => s.Sanction),
                    AccumulatedValue = lastSal.Sum(s => s.AccumulatedValue),
                    SickVacationValue = lastSal.Sum(s => s.SickVacationValue),
                    SickLeaveValue = lastSal.Sum(s => s.SickLeaveValue),
                    SubsistenceValue = lastSal.Sum(s => s.SubsistenceValue),
                    Reward = lastSal.Sum(s => s.Reward),
                    CompanyShareValue = lastSal.Sum(s => s.CompanyShareValue),
                    EmployeeShareValue = lastSal.Sum(s => s.EmployeeShareValue),
                    SafeShareValue = lastSal.Sum(s => s.SafeShareValue),
                    SubjectSalaryValue = lastSal.Sum(s => s.SubjectSalaryValue),
                    StampTaxValue = lastSal.Sum(s => s.StampTaxValue),
                    JihadTaxValue = lastSal.Sum(s => s.JihadTaxValue),
                    TotalDiscountValue = lastSal.Sum(s => s.TotalDiscountValue),
                    IncomeTaxValue = lastSal.Sum(s => s.IncomeTaxValue),
                    ExemptionTaxValue = lastSal.Sum(s => s.ExemptionTaxValue),
                    NetSalaryValue = lastSal.Sum(s => s.NetSalaryValue),
                    TotalSalaryValue = lastSal.Sum(s => s.TotalSalaryValue),
                    ExtraWorkValue = lastSal.Sum(s => s.ExtraWorkValue),
                    ExtraWorkVacationValue = lastSal.Sum(s => s.ExtraWorkVacationValue),
                    FinalSalaryValue = lastSal.Sum(s => s.FinalSalaryValue),
                    AlimonyValue = lastSal.Sum(s => s.AlimonyValue),
                    ClampExtraValue = lastSal.Sum(s => s.ClampExtraValue),
                    BasicSalary = lastSal.Sum(s => s.BasicSalary),
                    DifrancessSetting = lastSal.Sum(s => s.DifrancessSetting),
                    Tadawel = lastSal.Sum(s => s.tadawel),
                    RewindValue = lastSal.Sum(s => s.RewindValue),
                    SolidarityFundValue = lastSal.Sum(s => s.SolidarityFundValue),
                    ExtraGeneralValue = lastSal.Sum(s => s.ExtraGeneralValue),
                    ExtraValue = lastSal.Sum(s => s.ExtraValue),
                    WithoutPay = lastSal.Sum(s => s.WithoutPay),
                    PremiumBounList = PremiumBounOrkDiscountList(lastSal, monthDate, DiscountOrBoun.Boun).ToSerializedObject(),
                    PremiumDiscountList = PremiumBounOrkDiscountList(lastSal, monthDate, DiscountOrBoun.Discount).ToSerializedObject(),
                };

                UnitOfWork.SalariesImprovements.Add(salaryImprovement);
            }
            else
            {
                salaryImprovements.Modify()
                    .absence(lastSal.Sum(s => s.AbsenceValue) ?? 0)
                    .Sanction(lastSal.Sum(s => s.Sanction))
                    .AccumulatedValue(lastSal.Sum(s => s.AccumulatedValue))
                    .sickVacation(lastSal.Sum(s => s.SickVacationValue) ?? 0)
                    .sickLeave(lastSal.Sum(s => s.SickLeaveValue) ?? 0)
                    .subsistence(lastSal.Sum(s => s.SubsistenceValue) ?? 0)
                    .rewardValue(lastSal.Sum(s => s.Reward) ?? 0)
                    .companyShare(lastSal.Sum(s => s.CompanyShareValue) ?? 0)
                    .employeeShare(lastSal.Sum(s => s.EmployeeShareValue) ?? 0)
                    .safeShare(lastSal.Sum(s => s.SafeShareValue) ?? 0)
                    .subjectSalary(lastSal.Sum(s => s.SubjectSalaryValue) ?? 0)
                    .stampTax(lastSal.Sum(s => s.StampTaxValue) ?? 0)
                    .jihadTax(lastSal.Sum(s => s.JihadTaxValue) ?? 0)
                    .totalDiscount(lastSal.Sum(s => s.TotalDiscountValue) ?? 0)
                    .incomeTax(lastSal.Sum(s => s.IncomeTaxValue) ?? 0)
                    .exemptionTax(lastSal.Sum(s => s.ExemptionTaxValue) ?? 0)
                    .netSalary(lastSal.Sum(s => s.NetSalaryValue) ?? 0)
                    .totalSalary(lastSal.Sum(s => s.TotalSalaryValue) ?? 0)
                    .alimonyValue(lastSal.Sum(s => s.AlimonyValue) ?? 0)
                    .finalSalary(lastSal.Sum(s => s.FinalSalaryValue) ?? 0)
                    .solidarityFund(lastSal.Sum(s => s.SolidarityFundValue) ?? 0)
                    .BasicSalary(lastSal.Sum(s => s.BasicSalary))
                    .extraWork(lastSal.Sum(s => s.ExtraWorkValue) ?? 0)
                    .extraWorkVacation(lastSal.Sum(s => s.ExtraWorkVacationValue) ?? 0)
                    .PremiumBounList(PremiumBounOrkDiscountList(lastSal, monthDate, DiscountOrBoun.Boun).ToSerializedObject())
                    .PremiumDiscountList(PremiumBounOrkDiscountList(lastSal, monthDate, DiscountOrBoun.Discount).ToSerializedObject())
                    .Confirm();

            }
            UnitOfWork.Complete(n => n.Salary_Update);

            //*****************************************************************

            var getHistorey = UnitOfWork.HistorySubsended.GetAll().Where(s => s.ISSubsended == false && s.IsClose == true).ToList();

            foreach (var row in salaryISsubsended)
            {

                var salaryLast2 = UnitOfWork.Salaries.GetAll().Where(s => s.EmployeeId == row.EmployeeId).OrderByDescending(m => m.MonthDate).FirstOrDefault();

                var getEmID = UnitOfWork.Salaries.GetAll().FirstOrDefault(s => s.SalaryId == row.SalaryId).EmployeeId;
                var getJobNumber = UnitOfWork.Salaries.GetAll().FirstOrDefault(s => s.SalaryId == row.SalaryId).JobNumber;
                var getSaID = UnitOfWork.Salaries.GetAll().FirstOrDefault(s => s.EmployeeId == row.EmployeeId).SalaryId;
                //var salary = UnitOfWork.Salaries.GetAll().Where(s => s.EmployeeId == getEmID && s.MonthDate.Year >= DateTime.Parse(model.DateFrom).Year && s.MonthDate.Year <= DateTime.Parse(model.DateTo).Year && s.MonthDate.Month >= DateTime.Parse(model.DateFrom).Month && s.MonthDate.Month <= DateTime.Parse(model.DateTo).Month && s.IsSuspended == true).ToList();

                var getHistoreyNew = UnitOfWork.HistorySubsended.GetAll().Where(s => s.ISSubsended == true && s.IsClose == false && s.EmployeeId == row.EmployeeId && s.IsClipord == false).ToList();

                var historySubsended = HistorySubsended.New()
             .WithCalculationcase(Calculationcase.singleSalary)
             .WithemployeSharea(salaryLast2.EmployeeShare(Settings))
             .Withjihad(salaryLast2.JihadTax(Settings))
             .WithTotalSalary(salaryLast2.TotalSalary(Settings))
             .WithFinalSalary(salaryLast2.FinalSalary(Settings))
             .Withsubject(salaryLast2.SubjectSalary(Settings))
             .WithSolidarityFundBond(salaryLast2.SolidarityFund(Settings))
             .WithIncomeTax(salaryLast2.EmployeeShare(Settings))
             .WithHistorySubsendedNote(model.SuspendedNote)
             .WithiSCloseMessage("")
             .WithJoubNumber(salaryLast2.JobNumber)
             .WithISSubsended(true)
             .WithIsClose(false)
             .WithNetSalray(salaryLast2.NetSalary(Settings))
             .WithMonthDate(salaryLast2.MonthDate.ToString())
             .WithIsClipord(true)
             .WithDateSubsended(salaryLast2.MonthDate.ToString())
             .WithEmployeeId(getEmID)
             .WithSalaryID(getSaID)
             .WithStampTax(salaryLast2.StampTax(Settings))
             .WithBondNumber("")
             .Biuld();


                UnitOfWork.HistorySubsended.Add(historySubsended);


                UnitOfWork.Complete(n => n.AddSupsended);
            }
            model.SalaryGrid = UnitOfWork.Salaries.GetOpenedSalary().ToGrid(Settings).ToList();
            model.MonthDate = monthDate.FormatToString();
            model.AdvancePaymentFrozenListItem = GetEmployeeWithPremium(monthDate);
            model.AdvancePaymentFrozenListItemG = UnitOfWork.Premiums.GetAll().Where(s => s.ISAdvancePremmium == ISAdvancePremmium.ISAdvance && s.IsFrozen == IsFrozen.IsFrozen).ToCheckList();
            return true;
        }

        public bool InsideAdvancePremiumFreeze(SalaryIndexModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Freeze))
                return Fail(RequestState.NoPermission);

            var salaries = UnitOfWork.Salaries.GetOpenedSalary();

            foreach (var salary in salaries)
            {
                salary.InsideAdvancePremiumFreeze();
            }

            UnitOfWork.Complete(n => n.Salary_Freeze, "تم تجميد مرتب داخلي");

            return true;
        }

        public bool OutsideAdvancePremiumFreeze(SalaryIndexModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Freeze))
                return Fail(RequestState.NoPermission);

            var salaries = UnitOfWork.Salaries.GetOpenedSalary();

            foreach (var salary in salaries)
            {
                salary.OutsideAdvancePremiumFreeze();
            }

            UnitOfWork.Complete(n => n.Salary_Freeze, " تم تجميد مرتب خارجي ");
            return true;
        }

        public bool InsideAdvancePremiumAllow(SalaryIndexModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Allow))
                return Fail(RequestState.NoPermission);

            var salaries = UnitOfWork.Salaries.GetOpenedSalary();

            foreach (var salary in salaries)
            {
                salary.InsideAdvancePremiumAllow();
            }

            UnitOfWork.Complete(n => n.Salary_Allow);

            return true;
        }

        public bool OutsideAdvancePremiumAllow(SalaryIndexModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Allow))
                return Fail(RequestState.NoPermission);

            var salaries = UnitOfWork.Salaries.GetOpenedSalary();

            foreach (var salary in salaries)
            {
                salary.OutsideAdvancePremiumAllow();
            }

            UnitOfWork.Complete(n => n.Salary_Allow);

            return true;
        }

        public bool SaveBondNumber(SalaryIndexModel model)
        {
            var salaries = UnitOfWork.Salaries.GetOpenedSalary();

            if (salaries == null)
                return false;

            foreach (var salary in salaries)
            {
                salary.Modify(model.TaxBondNumber, model.SolidarityFundBondNumber, model.SocialSecurityFundBondNumber);
            }

            UnitOfWork.Complete(null);

            return true;
        }

        public bool SuspendedTrue(SalaryIndexModel model, long id, string note)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Suspend))
                return false;

            if (id <= 0)
                return false;
            var getEmID = UnitOfWork.Salaries.GetAll().FirstOrDefault(s => s.SalaryId == id).EmployeeId;
            var getJobNumber = UnitOfWork.Salaries.GetAll().FirstOrDefault(s => s.SalaryId == id).JobNumber;
            var salary = UnitOfWork.Salaries.Find(id);

            var salaryLast = UnitOfWork.Salaries.GetAll().Where(s => s.SalaryId == id).FirstOrDefault();


            if (salary == null)
                return false;

            var historySubsended = HistorySubsended.New()
                         .WithCalculationcase(Calculationcase.singleSalary)
                         .WithemployeSharea(salaryLast.EmployeeShare(Settings))
                         .Withjihad(salaryLast.JihadTax(Settings))
                         .WithTotalSalary(salaryLast.TotalSalary(Settings))
                         .WithFinalSalary(salaryLast.FinalSalary(Settings))
                         .Withsubject(salaryLast.SubjectSalary(Settings))
                         .WithSolidarityFundBond(salaryLast.SolidarityFund(Settings))
                         .WithIncomeTax(salaryLast.EmployeeShare(Settings))
                         .WithHistorySubsendedNote(model.SuspendedNote)
                         .WithiSCloseMessage(note)
                         .WithJoubNumber(salaryLast.JobNumber)
                         .WithISSubsended(true)
                         .WithIsClose(false)
                         .WithNetSalray(salaryLast.NetSalary(Settings))
                         .WithMonthDate(salaryLast.MonthDate.Date.ToString())
                         .WithIsClipord(true)
                         .WithDateSubsended(salaryLast.MonthDate.Date.ToString())
                         .WithEmployeeId(getEmID)
                         .WithSalaryID(salaryLast.SalaryId)
                         .WithStampTax(salaryLast.StampTax(Settings))
                         .WithBondNumber(salaryLast.Employee.GetFullName())
                         .Biuld();

            salary.SuspendedTrue(note);
            UnitOfWork.HistorySubsended.Add(historySubsended);
            model.SingleSalaryGrid = UnitOfWork.HistorySubsended.GetAll().Where(r => r.ISSubsended == true).ToGridSingleSalary(Settings).ToList();
            UnitOfWork.Complete(n => n.Salary_Suspend);
            model.SubsendedSalaryGrid = UnitOfWork.Salaries.GetHistorySubsended().Where(r => r.EmployeeId == getEmID).ToGridSubsended().ToList();
            model.SalaryGrid = UnitOfWork.Salaries.GetOpenedSalary().ToGrid(Settings).ToList();
            model.MonthDate = salary.MonthDate.FormatToString();
            model.AdvancePaymentFrozenListItem = GetEmployeeWithPremium(salary.MonthDate);
            model.AdvancePaymentFrozenListItemG = UnitOfWork.Premiums.GetAll().Where(s => s.ISAdvancePremmium == ISAdvancePremmium.ISAdvance && s.IsFrozen == IsFrozen.IsFrozen).ToCheckList();

            return true;
        }

        public bool SuspendedFalse(SalaryIndexModel model, long id)
        {

            if (!HavePermission(ApplicationUser.Permissions.Salary_Unsuspend))
                return false;

            //if (id <= 0)
            //    return false;
            var salary = UnitOfWork.Salaries.GetAll().Where(s => model.SingleSalaryGrid.Any(s2 => s2.EmloyeeId == s.EmployeeId) && s.IsSuspended == true).ToList();

            var historey = UnitOfWork.HistorySubsended.GetAll().Where(s => model.SingleSalaryGrid.Any(s2 => s2.EmloyeeId == s.EmployeeId) && s.ISSubsended == true).ToList();
            if (salary == null)
                return false;

            foreach (var row2 in historey)
            {

                row2.Modify()
             .ISSubsended(false)
                  .Confirm();

            }


            foreach (var row in salary)
            {
                row.SuspendedFalse();
                row.SuspendedSalary();
                row.Modify().IsClose(false)
                .Confirm();
            }
            UnitOfWork.Complete(n => n.Salary_Unsuspend);

            var monthdateSalary = UnitOfWork.Salaries.GetAll().Where(d => d.IsClose == false && d.IsSubsendedSalary == false).FirstOrDefault().MonthDate;
            model.SalaryGrid = UnitOfWork.Salaries.GetOpenedSalary().ToGrid(Settings).ToList();
            model.MonthDate = monthdateSalary.FormatToString();
            model.AdvancePaymentFrozenListItem = GetEmployeeWithPremium(monthdateSalary);
            model.AdvancePaymentFrozenListItemG = UnitOfWork.Premiums.GetAll().Where(s => s.ISAdvancePremmium == ISAdvancePremmium.ISAdvance && s.IsFrozen == IsFrozen.IsFrozen).ToCheckList();

            return true;
        }

        public void Refresh(SalaryFormModel model)
        {
        }

        public bool Edit(SalaryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var salary = UnitOfWork.Salaries.Find(model.SalaryId);

            if (salary == null)
                return Fail(RequestState.NotFound);

            if (model.SalaryId <= 0)
                return Fail(RequestState.BadRequest);

            var premiums = UnitOfWork.Premiums.GetAll();//////////

            var premiumDto = new Collection<PremiumDto>();//////////////

            foreach (var premium in premiums)
            {
                var dto = new PremiumDto()

                {
                    Premium = premium,
                    Value = model.TemporaryPremiumList.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?.Value ?? 0,
                    AllValue = model.TemporaryPremiumList.FirstOrDefault(e => e.PremiumId == premium.PremiumId)?.alllValue ?? 0,

                };
                premiumDto.Add(dto);

            }

            salary.Modify(model.ExtraWork, model.ExtraWorkVacation, model.AbsenceDays,model.SanctionDays, model.PrepaidSalary
                , model.Sanction, model.AdvancePremiumInside, model.AdvancePremiumOutside, model.AccumulatedValue, model.RewindValue, premiumDto);

            UnitOfWork.Complete(n => n.Salary_Edit, "تم التعديل على المرتبات");
            model.CanSubmit = ApplicationUser.Permissions.Salary_Edit;

            return SuccessEdit();
        }

        private void UpdateGrid(SalaryFormModel model) => model.TemporaryPremium = new TemporaryPremiumModel()
        {
            TemporaryPremiumGrid = UnitOfWork.Salaries.GetTemporaryPremium(model.SalaryId).ToGrid()
        };
        public bool SelectPremium(SalaryFormModel model)
        {

            if (!HavePermission(ApplicationUser.Permissions.Salary_Edit))
                return Fail(RequestState.NoPermission);

            if (model.TemporaryPremium.TemporaryPremiumId <= 0)
                return Fail(RequestState.BadRequest);

            var temporaryPremium = UnitOfWork.Salaries.FindTemporaryPremium(model.TemporaryPremium.TemporaryPremiumId);

            if (temporaryPremium == null)
                return Fail(RequestState.NotFound);

            model.TemporaryPremium.Name = temporaryPremium.Name;
            model.TemporaryPremium.Value = temporaryPremium.Value;
            model.TemporaryPremium.IsSubject = temporaryPremium.IsSubject;

            return true;
        }
        public bool CreatePremium(SalaryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Edit))
                return Fail(RequestState.NoPermission);

            var salary = UnitOfWork.Salaries.Find(model.SalaryId);

            if (salary == null)
                return Fail(RequestState.NotFound);

            var temporaryPremium = TemporaryPremium.New(model.TemporaryPremium.Name, model.TemporaryPremium.IsSubject,
                        model.TemporaryPremium.SalaryId, model.TemporaryPremium.Value);

            salary.TemporaryPremiums.Add(temporaryPremium);

            UnitOfWork.Complete(n => n.Salary_Edit, "تم تعديل في المرتبات " + " " + model.TemporaryPremium.Name);
            UpdateGrid(model);
            Clear(model);
            return true;
        }

        public bool EditPremium(SalaryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Edit))
                return Fail(RequestState.NoPermission);

            var temporaryPremium = UnitOfWork.Salaries.FindTemporaryPremium(model.TemporaryPremium.TemporaryPremiumId);

            if (temporaryPremium == null)
                return Fail(RequestState.NotFound);

            temporaryPremium.Modify(model.TemporaryPremium.Name, model.TemporaryPremium.IsSubject
                , model.TemporaryPremium.Value);

            UnitOfWork.Complete(n => n.Salary_Edit, "تم تعديل في المرتبات " + " " + model.TemporaryPremium.Name);
            UpdateGrid(model);
            Find(temporaryPremium.SalaryId);
            Clear(model);
            return true;
        }
        public bool DeletePremium(int id, SalaryFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Edit))
                return Fail(RequestState.NoPermission);

            if (model.TemporaryPremium.TemporaryPremiumId <= 0)
                return Fail(RequestState.BadRequest);

            var temporaryPremium = UnitOfWork.Salaries.FindTemporaryPremium(model.TemporaryPremium.TemporaryPremiumId);

            if (temporaryPremium == null)
                return Fail(RequestState.NotFound);

            var salaryId = temporaryPremium.SalaryId;

            UnitOfWork.Salaries.RemoveTemporaryPremium(temporaryPremium);

            if (!UnitOfWork.TryComplete(n => n.Salary_Edit, "تم حذف من المرتبات " + " " + model.TemporaryPremium.Name))
                return Fail(UnitOfWork.Message);

            UpdateGrid(model);
            Find(salaryId);

            return SuccessDelete();
        }
        public bool View(AdvancePaymentReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);

            if (salaries == null)
                return false;

            var grid = new HashSet<AdvancePaymentReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new AdvancePaymentReportGridRow()
                {
                    Name = salary.Employee?.GetFullName(),
                    JobNumber = salary.JobNumber,///////
                    PrepaidSalary = salary.PrepaidSalary,
                    AdvancePaymentInside = salary.AdvancePremiumInside,
                    AdvancePaymentOutside = salary.AdvancePremiumOutside,
                    CostCenterId = salary.Employee?.JobInfo?.CenterId ?? 0,
                    CostCenterName = salary.Employee?.JobInfo?.Center?.Name,
                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }

        public bool View(SocialSecurityFundReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);

            if (salaries == null)
                return false;

            var grid = new HashSet<SocialSecurityFundReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new SocialSecurityFundReportGridRow()
                {
                    Name = salary.Employee?.GetFullName(),
                    JobNumber = salary.JobNumber,///////
                    CompanyShare = salary.CompanyShare(Settings),
                    EmployeeShare = salary.EmployeeShare(Settings),
                    GuaranteeType = salary.Employee?.SalaryInfo?.GuaranteeType ?? 0,
                    TotalSalary = salary.TotalSalary(Settings),
                    SafeShare = salary.EmployeeShare(Settings) + salary.CompanyShare(Settings),
                    CostCenterId = salary.Employee?.JobInfo?.CenterId ?? 0,
                    CostCenterName = salary.Employee?.JobInfo?.Center?.Name,

                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }

        public bool View(SolidarityFundReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);

            if (salaries == null)
                return false;

            var grid = new HashSet<SolidarityFundReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new SolidarityFundReportGridRow()
                {
                    Name = salary.Employee?.GetFullName(),
                    JobNumber = salary.JobNumber,///////
                    TotalSalary = salary.TotalSalary(Settings),
                    SolidarityFund = salary.SolidarityFund(Settings),//////////////////
                    CostCenterId = salary.Employee?.JobInfo?.CenterId ?? 0,
                    CostCenterName = salary.Employee?.JobInfo?.Center?.Name,
                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }

        public bool View(TaxReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);

            if (salaries == null)
                return false;

            var grid = new HashSet<TaxReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new TaxReportGridRow()
                {
                    Name = salary.Employee?.GetFullName(),
                    JobNumber = salary.JobNumber,///////
                    TotalSalary = salary.TotalSalary(Settings),
                    ExemptionTax = salary.ExemptionTax(Settings),
                    IncomeTax = salary.IncomeTax(Settings),
                    JihadTax = salary.JihadTax(Settings),
                    NetSalary = salary.NetSalary(Settings),
                    StampTax = salary.StampTax(Settings),
                    SubjectSalary = salary.SubjectSalary(Settings),
                    TaxSum = salary.IncomeTax(Settings) + salary.JihadTax(Settings),
                    CostCenterId = salary.Employee?.JobInfo?.CenterId ?? 0,
                    CostCenterName = salary.Employee?.JobInfo?.Center?.Name,
                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }

        public bool View(SalaryFormReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);

            if (salaries == null)
                return false;

            var grid = new HashSet<SalaryFormReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new SalaryFormReportGridRow()
                {
                    Name = salary.Employee?.GetFullName(),
                    JobNumber = salary.JobNumber,///////
                    TotalSalary = salary.TotalSalary(Settings),
                    ExemptionTax = salary.ExemptionTax(Settings),
                    IncomeTax = salary.IncomeTax(Settings),
                    JihadTax = salary.JihadTax(Settings),
                    NetSalary = salary.FinalSalary(Settings),
                    StampTax = salary.StampTax(Settings),
                    SubjectSalary = salary.SubjectSalary(Settings),
                    BasicSalary = salary.BasicSalary,
                    Absence = salary.Absence(),
                    CompanyShare = salary.CompanyShare(Settings),
                    EmployeeShare = salary.EmployeeShare(Settings),
                    ExtraWork = salary.ExtraWork(Settings),
                    ExtraValue = salary.ExtraValue,
                    ExtraGeneralValue = salary.ExtraGeneralValue,
                    ExtraWorkVacation = salary.ExtraWorkVacation(Settings),
                    Sanction = salary.Sanction1(),
                    SickVacation = salary.SickVacation(Settings),
                    SituationOnNet = salary.SalaryPremiums.Where(p => p.Premium.IsSubject == IsSubject.IsNotSubject).Sum(p => p.Value),///////////
                    SituationOnTotal = salary.SalaryPremiums.Where(p => p.Premium.IsSubject == IsSubject.IsSubject).Sum(p => p.Value),//////////
                    SolidarityFund = salary.SolidarityFund(Settings),
                    FinalSalary = salary.FinalSalary(Settings),
                    AdvancePremiumInside = salary.AdvancePremiumInside,
                    AdvancePremiumOutside = salary.AdvancePremiumOutside,
                    PrepaidSalary = salary.PrepaidSalary,
                    CostCenterId = salary.Employee?.JobInfo?.CenterId ?? 0,
                    CostCenterName = salary.Employee?.JobInfo?.Center?.Name,
                    EmployeeStat = salary.IsSuspended ? 1 : 0,
                    BankId = salary.BankBranch.BankId,
                    BranchId = salary.BankBranchId,
                    AccumulatedValue = salary.AccumulatedValue,
                    RewindValue = salary.RewindValue

                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }

        public bool View(SalaryCardReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month).ToList();

            var grid = new HashSet<SalaryCardReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new SalaryCardReportGridRow()
                {
                    EmployeeName = salary.Employee?.GetFullName(),
                    JobNumber = salary.JobNumber,///////
                    BondNumber = salary.BondNumber,
                    BasicSalary = salary.BasicSalary,
                    SolidarityFund = salary.SolidarityFund(Settings),
                    ExtraValue = salary.ExtraValue,
                    ExtraGeneralValue = salary.ExtraGeneralValue,
                    TotalSalary = salary.TotalSalary(Settings),
                    CompanyShare = salary.CompanyShare(Settings),
                    EmployeeShare = salary.EmployeeShare(Settings),
                    ExtraWork = salary.ExtraWork(Settings),
                    Sanction = salary.Sanction,
                    ExtraWorkVacation = salary.ExtraWorkVacation(Settings),
                    AdvancePremiumOutside = salary.AdvancePremiumOutside,
                    AdvancePremiumInside = salary.AdvancePremiumInside,
                    PrepaidSalary = salary.PrepaidSalary,
                    Absence = salary.Absence(),
                    SickVacation = salary.SickVacation(Settings),
                    BankBranchName = salary.BankBranch?.Name,
                    ExemptionTax = salary.ExemptionTax(Settings),
                    FinancialNumber = salary.Employee?.SalaryInfo?.FinancialNumber,
                    GuaranteeType = salary.Employee?.SalaryInfo?.GuaranteeType ?? 0,
                    IncomeTax = salary.IncomeTax(Settings),
                    JihadTax = salary.JihadTax(Settings),
                    NetSalary = salary.NetSalary(Settings),
                    SecurityNumber = salary.Employee?.SalaryInfo?.SecurityNumber,
                    StampTax = salary.StampTax(Settings),
                    SubjectSalary = salary.SubjectSalary(Settings),
                    SalaryPremiumList = UnitOfWork.Salaries.GetSalaryPremiumBy(salary.SalaryId).ToList().ToList(),
                    PremiumList = UnitOfWork.Premiums.GetAll().ToList(),
                    CostCenterId = salary.Employee?.JobInfo?.CenterId ?? 0,
                    CostCenterName = salary.Employee?.JobInfo?.Center?.Name,
                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }

        public bool View(ClipboardBankingReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);

            if (salaries == null)
                return false;

            var grid = new HashSet<ClipboardBankingReportGridRow>();

            foreach (var salary in salaries.Where(s => s.IsSuspended == false))
            {
                var row = new ClipboardBankingReportGridRow()
                {
                    EmployeeName = salary.Employee?.GetFullName(),
                    JobNumber = salary.JobNumber,///////
                    BankBranchId = salary.BankBranchId,
                    BankBranchName = salary.BankBranch?.Bank?.Name + " " + salary.BankBranch?.Name,
                    BondNumber = salary.BondNumber,
                    FinalySalary = salary.FinalSalary(Settings),
                    NationalNumber = salary.Employee?.NationalNumber,
                    BankId = salary.BankBranch?.Bank?.BankId ?? 0

                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }

        public bool View(SalariesTotalReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);

            if (salaries == null)
                return false;

            var grid = new HashSet<SalariesTotalReportGridRow>();
            var count = 1;
            var row = new SalariesTotalReportGridRow();
            foreach (var salary in salaries.Where(s => s.IsSuspended == false))
            {
                row.BasicSalaries += salary.BasicSalary;
                row.CompanyShareSocialSecurity += salary.CompanyShare(Settings);
                row.ContributionInSecurity += salary.CompanyShare(Settings) + 0;
                row.JihadTax += salary.JihadTax(Settings);
                row.SalariesNet += salary.NetSalary(Settings);
                row.SalariesNumber = count;
                row.SalariesTotal += salary.TotalSalary(Settings);
                row.SocialSecurityFund += salary.EmployeeShare(Settings);
                row.SolidarityFund += salary.SolidarityFund(Settings);
                row.StampTax += salary.StampTax(Settings);
                count += 1;
            }
            grid.Add(row);

            model.Grid = grid;

            return true;
        }

        private void Clear(SalaryFormModel model)
        {
            model.TemporaryPremium.Value = 0;
            model.TemporaryPremium.IsSubject = false;
            model.TemporaryPremium.Name = "";

        }

        public bool View(DifrancesModel model)
        {
            throw new NotImplementedException();
        }

        public bool View(SummaryReportModel model)
        {


            return true;
        }

        public SalaryIndexModel SearchSummary(SalaryIndexModel model)
        {

            var grid = UnitOfWork.Salaries.GetSerchSalarySummary(model.Year ?? 0, model.Month ?? 0).ToGridSerch(Settings).ToList();

            return new SalaryIndexModel()
            {
                Month = model.Month,
                Year = model.Year,

                SalaryGrid = grid,

            };
        }
        public void GetBranch(SalaryIndexModel model)
        {

            model.BankBranchList = model.BankId > 0
           ? UnitOfWork.BankBranches.GetBankBranchWithBank(model.BankId).ToList()
           : new HashSet<BankBranchListItem>();


        }

        public SalaryIndexModel Search(SalaryIndexModel model)
        {

            var grid = UnitOfWork.Salaries.GetSerchSalary(model.BankId, model.BankBranchId ?? 0, model.Year ?? 0, model.Month ?? 0).ToGridSerch(Settings).ToList();

            return new SalaryIndexModel()
            {
                Month = model.Month,
                Year = model.Year,
                BankList = UnitOfWork.Banks.GetAll().ToList(),
                BankId = model.BankId,
                BankBranchList = UnitOfWork.BankBranches?.GetBankBranchWithBank(model.BankId).ToList(),
                BankBranchId = model.BankBranchId,
                SalaryGrid = grid,

            };
        }

        public SalaryIndexModel SearchSalaryAdvPayement(SalaryIndexModel model)
        {

            var grid = UnitOfWork.Salaries.GetSerchSalaryAdvPayement(model.BankId, model.BankBranchId ?? 0, model.Year ?? 0, model.Month ?? 0).ToGridSerch(Settings).ToList();

            return new SalaryIndexModel()
            {
                Month = model.Month,
                Year = model.Year,
                BankList = UnitOfWork.Banks.GetAll().ToList(),
                BankId = model.BankId,
                BankBranchList = UnitOfWork.BankBranches?.GetBankBranchWithBank(model.BankId).ToList(),
                BankBranchId = model.BankBranchId,
                SalaryGrid = grid,

            };

        }
        public SalaryIndexModel SearchDifrancess(SalaryIndexModel model)
        {

            var grid = UnitOfWork.Salaries.GetSerchSalaryDifrancess(model.BankId, model.BankBranchId ?? 0, model.Year ?? 0, model.Month ?? 0).ToGridSerch(Settings).ToList();

            return new SalaryIndexModel()
            {
                Month = model.Month,
                Year = model.Year,
                BankList = UnitOfWork.Banks.GetAll().ToList(),
                BankId = model.BankId,
                BankBranchList = UnitOfWork.BankBranches?.GetBankBranchWithBank(model.BankId).ToList(),
                BankBranchId = model.BankBranchId,
                SalaryGrid = grid,

            };

        }
        public SalaryReportModel IndexSalaryReport()
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary))
                return Null<SalaryReportModel>(RequestState.NoPermission);

            return new SalaryReportModel()
            {
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
                BankList = UnitOfWork.Banks.GetAll().ToList(),
            };
        }
        public void Refresh(SalaryReportModel model)
        {

            model.BankList = UnitOfWork.Banks.GetAll().ToList();
            model.BankBranchList = model.BankId > 0
            ? UnitOfWork.BankBranches.GetBankBranchWithBank(model.BankId ?? 0).ToList()
            : new HashSet<BankBranchListItem>();
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId ?? 0);
            if (employee == null)
                return;
            model.EmployeeName = employee.GetFullName();
        }

     public   IEnumerable<Employee> test()
        {
            var employeeReportDto = new EmployeeReportDto()
            {
                CenterId =  0,
                UnitId =  0,
                DepartmentId =0,
                DivisionId =  0,
                Year =2021 ,
                Month = 12,
                JobNumberInt = 0,
            };

            var employees = UnitOfWork.Salaries.GetEmployeeReportDate(employeeReportDto).ToList();
           return employees;
        }

     public IEnumerable<PremiumAllListItem> PremiumBounOrkDiscountList(IEnumerable<Salary> GetSalary,DateTime monthDate, DiscountOrBoun _DiscountOrBoun)
        {
            var premiumBounOrkDiscountList = new List<PremiumAllListItem>();
            
            var PremiumCheckList = Settings.PremiumAllListItem.ToDeserializedObject<List<PremiumAllListItem>>();

            var PremiumValuesForSummary = new List<PremiumCheckListItem>();
            var advancePayment = GetAdvancePaymentSummary(GetSalary?.SelectMany(s => s.AdvancePaymentDetails).ToList()).Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId));
            var employeePremium = UnitOfWork.Employees.GetTemEmployeePremiumBy((new DateTime(monthDate.Year, monthDate.Month, 1))).Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId));
            var salaryPremium = UnitOfWork.Salaries.GetTemSalaryPremium().Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId));

            employeePremium = employeePremium.Where(s => GetSalary.Any(d => d.EmployeeId == s.EmployeeId && d.IsSuspended == false));

            PremiumValuesForSummary.AddRange(
                    employeePremium.Select(
                        ep => new PremiumCheckListItem()
                        {
                            EmployeeID = ep.EmployeeId,
                            PremiumId = ep.PremiumId,
                            Value = ep.Value,
                            DiscountOrBoun = ep.Premium.DiscountOrBoun,
                            ISAdvancePremmium = ep.Premium.ISAdvancePremmium,
                            Name = ep.Premium.Name,
                        })
                     );
            PremiumValuesForSummary.AddRange(
               salaryPremium.Select(
                   ep => new PremiumCheckListItem()
                   {
                       EmployeeID = ep.Salary.EmployeeId,
                       PremiumId = ep.PremiumId,
                       Value = ep.Value,
                       DiscountOrBoun = ep.Premium.DiscountOrBoun,
                       ISAdvancePremmium = ep.Premium.ISAdvancePremmium,
                       Name = ep.Premium.Name,
                   })
                );
            PremiumValuesForSummary.AddRange(
               advancePayment.Select(
                   ep => new PremiumCheckListItem()
                   {
                       EmployeeID = ep.EmployeeId,
                       PremiumId = ep.PremiumId,
                       Value = ep.InstallmentValue,
                       ISAdvancePremmium = ISAdvancePremmium.ISAdvance,
                       Name = ep.Premium.Name,
                   })
                );
            if (_DiscountOrBoun== DiscountOrBoun.Boun)
            {
                premiumBounOrkDiscountList.AddRange(
                       PremiumValuesForSummary
                       .Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId && s.DiscountOrBoun == DiscountOrBoun.Boun))
                       .Select(
                           ep => new PremiumAllListItem()
                           {
                               EmployeeID = ep.EmployeeID,
                               PremiumId = ep.PremiumId,
                               Value = ep.Value,
                               Name = ep.Name,
                           })
                        );
            }
            if (_DiscountOrBoun == DiscountOrBoun.Discount)
            {
                premiumBounOrkDiscountList.AddRange(
                      PremiumValuesForSummary
                      .Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId && (s.DiscountOrBoun == DiscountOrBoun.Discount || s.ISAdvancePremmium == ISAdvancePremmium.ISAdvance)))
                      .Select(
                          ep => new PremiumAllListItem()
                          {
                              EmployeeID = ep.EmployeeID,
                              PremiumId = ep.PremiumId,
                              Value = ep.Value,
                              Name = ep.Name,
                          })
                       );
            }

            return premiumBounOrkDiscountList;
        }
        public List<AdvancePayment> GetAdvancePaymentSummary(ICollection<AdvancePaymentDetails> advancePD)
        {
            var advancePaymentGrid = new List<AdvancePayment>();
            foreach (var advancePDetails in advancePD.GroupBy(a => a.AdvancePayment.PremiumId))
            {

                var row = new AdvancePayment()
                {
                    PremiumId = advancePDetails.FirstOrDefault().AdvancePayment.PremiumId,
                    InstallmentValue = advancePDetails.Sum(a => a.Value),
                    Premium = advancePDetails.FirstOrDefault().AdvancePayment.Premium,
                };

                advancePaymentGrid.Add(row);
            }
            return advancePaymentGrid.ToList();
        }
        public bool AdvancePaymentFrozenS(SalaryIndexModel model, long id)
        {

            if (!HavePermission(ApplicationUser.Permissions.Salary_Spent))
                return false;
            DateTime monthDate;

            var salary = UnitOfWork.Salaries.Find(id);
            monthDate = salary.MonthDate;
            var advancePaymentFrozenListItem = GetEmployeeWithPremium(monthDate, salary.EmployeeId);
            if (salary.AdvancePaymentDetails != null && salary.AdvancePaymentDetails.Count() > 0)
            {
                foreach (var ls in advancePaymentFrozenListItem)
                {
                    var aPDetails = salary.AdvancePaymentDetails.FirstOrDefault(a => a.Repayment == false && a.AdvancePayment.PremiumId == ls.PremiumId);
                    if (aPDetails != null) aPDetails.Modify(IsFrozen.IsFrozen);
                }
                foreach (var ls in advancePaymentFrozenListItem)
                {
                    var aPDetails = salary.AdvancePaymentDetails.FirstOrDefault(a => a.Repayment == false && a.AdvancePayment.PremiumId == ls.PremiumId);
                    if (aPDetails != null) aPDetails.Modify(IsFrozen.IsNotFrozen);
                }
            }
            UnitOfWork.Complete(n => n.Salary_Spent);

            var monthdateSalary = UnitOfWork.Salaries.GetAll().Where(d => d.IsClose == false && d.IsSubsendedSalary == false).FirstOrDefault().MonthDate;
            model.SalaryGrid = UnitOfWork.Salaries.GetOpenedSalary().ToGrid(Settings).ToList();
            model.MonthDate = monthdateSalary.FormatToString();
            model.AdvancePaymentFrozenListItem = GetEmployeeWithPremium(monthDate);
            model.AdvancePaymentFrozenListItemG = UnitOfWork.Premiums.GetAll().Where(s => s.ISAdvancePremmium == ISAdvancePremmium.ISAdvance && s.IsFrozen == IsFrozen.IsFrozen).ToCheckList();
            return true;
        }
        public bool AdvancePaymentFrozenG(SalaryIndexModel model)
        {

            if (!HavePermission(ApplicationUser.Permissions.Salary_Spent))
                return false;

            DateTime monthDate;
            monthDate = UnitOfWork.Salaries?.GetMonthDateOpenedSalary() ?? Settings.Date;

            var advancePaymentDetails = UnitOfWork.Salaries.GetOpenedSalary().SelectMany(s => s.AdvancePaymentDetails.Where(a => a.AdvancePayment.Repayment == false && a.Repayment == false));
            if (advancePaymentDetails != null && advancePaymentDetails.Count() > 0)
            {
                foreach (var ls in model.AdvancePaymentFrozenListItemG.Where(p => p.IsSelected))
                {
                    foreach (var aPaymentDetails in advancePaymentDetails.Where(a => a.AdvancePayment.PremiumId == ls.PremiumId))
                    {
                        var aPDetails = aPaymentDetails;
                        if (aPDetails != null) aPDetails.Modify(IsFrozen.IsFrozen);
                    }
                }
                foreach (var ls in model.AdvancePaymentFrozenListItemG.Where(p => !p.IsSelected))
                {
                    foreach (var aPaymentDetails in advancePaymentDetails.Where(a => a.AdvancePayment.PremiumId == ls.PremiumId))
                    {
                        var aPDetails = aPaymentDetails;
                        if (aPDetails != null) aPDetails.Modify(IsFrozen.IsNotFrozen);
                    }
                }
            }
            UnitOfWork.Complete(n => n.Salary_Spent);

            var monthdateSalary = UnitOfWork.Salaries.GetAll().Where(d => d.IsClose == false && d.IsSubsendedSalary == false).FirstOrDefault().MonthDate;
            model.SalaryGrid = UnitOfWork.Salaries.GetOpenedSalary().ToGrid(Settings).ToList();
            model.MonthDate = monthdateSalary.FormatToString();
            model.AdvancePaymentFrozenListItem = GetEmployeeWithPremium(monthDate);
            model.AdvancePaymentFrozenListItemG = UnitOfWork.Premiums.GetAll().Where(s => s.ISAdvancePremmium == ISAdvancePremmium.ISAdvance && s.IsFrozen == IsFrozen.IsFrozen).ToCheckList();

            return true;
        }
        public List<PremiumCheckListItem> GetEmployeeWithPremium(DateTime monthDate)
        {

            var grid = new HashSet<PremiumCheckListItem>();
            var advancePaymentDetails = UnitOfWork.AdvancePaymentDetails.GetAllByMonthDate(monthDate.Year, monthDate.Month).Where(s => s.AdvancePayment.Premium.IsFrozen == IsFrozen.IsFrozen).ToList();
            if (advancePaymentDetails.Count() == 0)
                return grid.ToList();

            foreach (var advancePDetails in advancePaymentDetails.GroupBy(a => a.AdvancePayment.EmployeeId))
            {
                foreach (var adv in advancePDetails)
                {

                    var row = new PremiumCheckListItem()
                    {

                        EmployeeID = adv.AdvancePayment.EmployeeId,
                        Name = adv.AdvancePayment.Premium?.Name,
                        PremiumId = adv.AdvancePayment.Premium?.PremiumId ?? 0,
                        IsSelected = adv.IsFrozen == IsFrozen.IsFrozen ? true : false,
                    };
                    grid.Add(row);
                }

            }



            return grid.ToList();
        }
        public List<PremiumCheckListItem> GetEmployeeWithPremium(DateTime monthDate, int id)
        {

            var grid = new HashSet<PremiumCheckListItem>();
            var advancePaymentDetails = UnitOfWork.AdvancePaymentDetails.GetAllByMonthDate(monthDate.Year, monthDate.Month).Where(s => s.AdvancePayment.Premium.IsFrozen == IsFrozen.IsFrozen && s.AdvancePayment.EmployeeId == id).ToList();
            if (advancePaymentDetails.Count() == 0)
                return grid.ToList();

            foreach (var advancePDetails in advancePaymentDetails.GroupBy(a => a.AdvancePayment.EmployeeId))
            {
                foreach (var adv in advancePDetails)
                {

                    var row = new PremiumCheckListItem()
                    {

                        EmployeeID = adv.AdvancePayment.EmployeeId,
                        Name = adv.AdvancePayment.Premium?.Name,
                        PremiumId = adv.AdvancePayment.Premium?.PremiumId ?? 0,
                        IsSelected = adv.IsFrozen == IsFrozen.IsFrozen ? true : false,
                    };
                    grid.Add(row);
                }

            }



            return grid.ToList();
        }

    }
}
