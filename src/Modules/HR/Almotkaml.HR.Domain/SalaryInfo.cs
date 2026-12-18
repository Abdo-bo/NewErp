
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Almotkaml.HR.Domain
{
    public class SalaryInfo
    {
        private SalaryInfo()
        {

        }

        public SalaryInfo(BankBranch bankBranch, GuaranteeType guaranteeType,Court court, string bondNumber
            , decimal basicSalary, string securityNumber, string financialNumber
            , string fileNumber, decimal extraValue, decimal extraGeneralValue, decimal alimony, decimal extraValueBasicSalary,decimal discountValueBasicSalary,int financialDegree, int financialBouns)
        {
            ExtraValueBasicSalary = extraValueBasicSalary;
            DiscountValueBasicSalary = discountValueBasicSalary;
            BankBranchId = bankBranch.BankBranchId;
            BankBranch = bankBranch;
            GuaranteeType = guaranteeType;
            Court = court;
            BondNumber = bondNumber;
            BasicSalary = basicSalary;
            //ExtraWorkFixed = extraWorkFixed;
            SecurityNumber = securityNumber;
            FinancialNumber = financialNumber;
            FileNumber = fileNumber;
            ExtraValue = extraValue;
            ExtraGeneralValue = extraGeneralValue;
            Alimony  = alimony ;
            FinancialDegree = financialDegree;
            FinancialBouns = financialBouns;
        }

        public SalaryInfo(Employee employee)
        {
            Employee = employee;
        }
        public Employee Employee { get; set; }
        public int BankBranchId { get; set; }
        public BankBranch BankBranch { get; set; }
        public int? CourtId { get; set; }
        public Court Court { get; set; }
        public GuaranteeType GuaranteeType { get; set; }
        public GuaranteeType SafeType { get; set; }
        public string BondNumber { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal BasicSalary { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Tadawl { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal ExtraValue { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal ExtraValueBasicSalary { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal DiscountValueBasicSalary { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal ExtraGeneralValue { get; set; }
        public string SecurityNumber { get; set; }
        public string FileNumber { get; set; }
        public string FinancialNumber { get; set; }
        public string NameSecutry { get; set; }
        public bool GroupLifeChich { get; set; }
        public bool AdvancePremiumFreezeState { get;  set; }
        public bool FinancialImportState { get; set; }
        public bool PremiumIsActive { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal PremiumActive { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Differences { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Alimony { get; set; }
        public int? FinancialDegree { get; set; }
        public int? FinancialBouns { get; set; }

        public void ActivePremium(bool active)
            
        {
            PremiumIsActive = active;
        }

        //builder
        public void Modify(Employee employee, int bankBranchId, GuaranteeType guaranteeType, string bondNumber
            , decimal basicSalary, string securityNumber, string financialNumber, IEnumerable<PremiumDto> premiumDtos
            , string fileNumber, decimal extraValue, decimal extraGeneralValue,
            GuaranteeType safeType, int? courtId, decimal alimony, decimal extraValueBasicSalary, decimal discountValueBasicSalary
            , int financialDegree, int financialBouns)
        {
            SafeType = safeType;
            Employee = employee;
            BankBranchId = bankBranchId;
            GuaranteeType = guaranteeType;
            BondNumber = bondNumber;
            BasicSalary = basicSalary;
            SecurityNumber = securityNumber;
            FinancialNumber = financialNumber;
            FileNumber = fileNumber;
            ExtraValue = extraValue;
            ExtraGeneralValue = extraGeneralValue;
            CourtId  = courtId ;
            Alimony = alimony ;
            ExtraValueBasicSalary = extraValueBasicSalary;
            DiscountValueBasicSalary = discountValueBasicSalary;
            FinancialDegree = financialDegree;
            FinancialBouns = financialBouns;
            foreach (var dto in premiumDtos.ToList())
            {
                var employeePremium = employee.Premiums.FirstOrDefault(e => e.PremiumId == dto.Premium.PremiumId
                                       && e.EmployeeId == employee.EmployeeId && e.MonthDate.Date == dto.MonthDate.Date);
                if (employeePremium == null)
                {
                    Employee.Premiums.Add(new EmployeePremium()
                    {
                        Employee = employee,
                        Premium = dto.Premium,
                        PremiumId = dto.Premium.PremiumId,
                        EmployeeId = Employee.EmployeeId,
                        ISAdvancePremmium = dto.ISAdvancePremmium,
                        Value = dto.Value,
                        MonthDate = dto.MonthDate,
                    });
                }
                else
                {
                    employeePremium.Modify(dto.Value, dto.IsAvance, dto.ISAdvancePremmium);
                }
            }


        }
        public void Modify(decimal basicSalary)
                {
                    BasicSalary = basicSalary;       
                }  


        public static SalaryInfo New(Employee employee, int bankBranchId, GuaranteeType guaranteeType, string bondNumber
            , decimal basicSalary, string securityNumber, string financialNumber, IEnumerable<PremiumDto> premiumDtos
            , string fileNumber, decimal extraValue, decimal extraGeneralValue, GuaranteeType safeType
            , int? courtId, decimal alimony, decimal extraValueBasicSalary, decimal discountValueBasicSalary
            , int financialDegree, int financialBouns)
        {
            var salaryInfo = new SalaryInfo()
            {
                SafeType = safeType,
                Employee = employee,
                BankBranchId = bankBranchId,
                GuaranteeType = guaranteeType,
                BondNumber = bondNumber,
                BasicSalary = basicSalary,
                //ExtraWorkFixed = extraWorkFixed,
                SecurityNumber = securityNumber,
                FinancialNumber = financialNumber,
                FileNumber = fileNumber,
                ExtraValue = extraValue,
                ExtraGeneralValue = extraGeneralValue,
                CourtId = courtId,
                Alimony = alimony ,
                ExtraValueBasicSalary = extraValueBasicSalary,
                DiscountValueBasicSalary = discountValueBasicSalary,
                FinancialDegree = financialDegree,
                FinancialBouns = financialBouns,
        };

            foreach (var dto in premiumDtos.ToList())
            {
                var employeePremium = employee.Premiums.FirstOrDefault(e => e.PremiumId == dto.Premium.PremiumId
                                       && e.EmployeeId == employee.EmployeeId);
                if (employeePremium == null)
                {
                    salaryInfo.Employee.Premiums.Add(new EmployeePremium()
                    {
                        Employee = employee,
                        Premium = dto.Premium,
                        PremiumId = dto.Premium.PremiumId,
                        EmployeeId = salaryInfo.Employee.EmployeeId,
                        IsAdvansePremmium = dto.IsAvance,
                        Value = dto.Value,
                        MonthDate= dto.MonthDate,
                    });
                }
                else
                {
                    employeePremium.Modify(dto.Value, dto.IsAvance, dto.ISAdvancePremmium);
                }
            }
            return salaryInfo;
        }
        public void GetSalary(DateTime monthDate, DateTime monthdate2, DateTime date, IList<Holiday> holidays, IList<Salary> salarySubsended, ISettings settings,
              IList<SalaryUnit> salaryUnits)
        {


            var year = monthDate.Year;
            decimal extraWorkHoure = 0;
            decimal extraWorkVacationHoure = 0;
            decimal valueAdvancePremiumInside = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                                    && a.IsInside).Sum(a => a.RestValue);
            decimal installmentValueInside = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                    && a.DeductionDate < monthDate && a.IsInside).Sum(a => a.InstallmentValue);

            decimal valueAdvancePremiumOutside = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                                    && a.IsInside == false).Sum(a => a.RestValue);
            decimal installmentValueOutside = Employee.AdvancePayments.Where(a => a.EmployeeId == Employee.EmployeeId
                                    && a.DeductionDate < monthDate && a.IsInside == false).Sum(a => a.InstallmentValue);

            decimal sumAdvancePremiumInside = Employee.Salaries.Where(s => s.IsClose && s.MonthDate < monthDate)
                            .Sum(s => s.AdvancePremiumInside);

            decimal sumAdvancePremiumOutside = Employee.Salaries.Where(s => s.IsClose && s.MonthDate < monthDate)
                            .Sum(s => s.AdvancePremiumOutside);

            if (sumAdvancePremiumInside >= valueAdvancePremiumInside)
                installmentValueInside = 0;
            else if (sumAdvancePremiumInside + installmentValueInside > valueAdvancePremiumInside)
                installmentValueInside = valueAdvancePremiumInside - sumAdvancePremiumInside;

            if (sumAdvancePremiumOutside >= valueAdvancePremiumOutside)
                installmentValueOutside = 0;
            else if (sumAdvancePremiumOutside + installmentValueOutside > valueAdvancePremiumOutside)
                installmentValueOutside = valueAdvancePremiumOutside - sumAdvancePremiumOutside;

            var extraworks = Employee.Extraworks.Where(e => (e.DateFrom.Year == monthDate.Year
                                                             && e.DateFrom.Date.Month == monthDate.Month)
                                                            || (e.DateTo.Year == monthDate.Year &&
                                                                e.DateTo.Month == monthDate.Month));

            foreach (var extrawork in extraworks)
            {
                var calculatedDate = extrawork.DateFrom.Date;

                while (calculatedDate.Day <= extrawork.DateTo.Day)
                {
                    if (holidays.Any(h => h.DateFrom(year) <= calculatedDate && h.DateTo(year) >= calculatedDate))
                    {
                        extraWorkVacationHoure += extrawork.HoursCount ;
                        calculatedDate = calculatedDate.AddDays(1);
                        continue;
                    }

                    switch (calculatedDate.DayOfWeek)
                    {
                        case DayOfWeek.Friday:
                            if (settings.Friday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Monday:
                            if (settings.Monday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Saturday:
                            if (settings.Saturday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Sunday:
                            if (settings.Sunday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Thursday:
                            if (settings.Thursday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;
                            
                        case DayOfWeek.Tuesday:
                            if (settings.Tuesday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        case DayOfWeek.Wednesday:
                            if (settings.Wednesday)
                                extraWorkVacationHoure += extrawork.HoursCount;
                            else
                                extraWorkHoure += extrawork.HoursCount;
                            break;

                        default:
                            throw new ArgumentOutOfRangeException(nameof(calculatedDate));
                    }

                    calculatedDate = calculatedDate.AddDays(1);
                }
            }
            
            if (Employee?.SalaryInfo?.BasicSalary != 0 && Employee?.JobInfo?.CurrentSituationId == 26)
            {
                var salary = new Salary()
                {
                    Employee = Employee,
                    //BasicSalary = (Employee.JobInfo.JobType == JobType.Designation
                    //                             ? Employee.GetBasicSalaryByDegree(salaryUnits, Employee.JobInfo, Employee.JobInfo.SalayClassification ?? 0, Employee.JobInfo.leaderType ?? 0) / 2
                    //                             : BasicSalary) + ExtraValueBasicSalary - DiscountValueBasicSalary,
                    BasicSalary = Employee.JobInfo.JobType == JobType.Designation
                                                 ? Employee.GetBasicSalaryByDegree(salaryUnits, Employee.JobInfo.SalayClassification ?? 0)
                                                 : BasicSalary,
                    AbsenceDays = Employee.Absences.Count(a => a.Date.Month == monthDate.Month && a.Date.Year == monthDate.Year),
                    BankBranchId = BankBranchId,
                    BankBranch = BankBranch,
                    BondNumber = BondNumber,
                    Date = date,
                    MonthDate = monthDate,
                    ////حسبة الايام من غير العطل
                    //ExtraWorkHoures = extraWorkHoure,
                    // حسبة ايام العطل
                    //ExtraWorkVacationHoures = extraWorkVacationHoure,
                    //Month = month,
                    JobNumber = Employee.JobInfo.JobNumber.ToString(),
                    // حسبة السلفة
                    AdvancePremiumInside = installmentValueInside,
                    AdvancePremiumOutside = installmentValueOutside,
                    ExtraValue = Employee.JobInfo.JobType == JobType.Designation
                                                 ? Employee.GetExtraValueByDegree(salaryUnits, Employee.JobInfo.SalayClassification ?? 0) / 2
                                                 : ExtraValue,
                    ExtraGeneralValue = Employee.JobInfo.JobType == JobType.Designation
                                                 ? Employee.GetExtraGeneralValueByDegree(salaryUnits
                                                        , Employee.JobInfo.SalayClassification ?? 0) / 2
                                                 : ExtraGeneralValue,
                    FileNumber = FileNumber,
                    //***********************************
            };
                if (Employee.AdvancePayments.Count() > 0)
                {

                    foreach (var premium in Employee.AdvancePayments)
                    {
                        if (!(premium.Repayment))
                        {
                            var advancePaymentDetails = premium.AdvancePaymentDetails?.FirstOrDefault(e => e.SalaryId == salary.SalaryId);
                            var salaryEmp = premium.AdvancePaymentDetails?.Where(a => a.MonthDate >= (new DateTime(premium.DeductionDate.Year, premium.DeductionDate.Month, 1))).Where(a => a.AdvancePaymentId == premium.AdvancePaymentId && a.Repayment == false);// ls.AdvancePaymentDetails.Where(a=>a.MonthDate >= ls.DeductionDate);
                            var AdvanceRepayment = premium.AdvancePaymentDetails?.Where(a => a.MonthDate >= (new DateTime(premium.DeductionDate.Year, premium.DeductionDate.Month, 1))).Where(a => a.AdvancePaymentId == premium.AdvancePaymentId && a.Repayment == true);
                            var empSalary = (salaryEmp?.Select(s => s.Value).Sum() ?? 0) + (AdvanceRepayment?.Select(s => s.PaymentValue).Sum() ?? 0);//- advancePaymentDetails.Value;

                            decimal APDetails = premium.InstallmentValue > (premium.AllValue - empSalary) ? (premium.AllValue - empSalary) <= 0 ? 0 : (premium.AllValue - empSalary) : premium.InstallmentValue;

                            if (!((premium.AllValue - empSalary) <= 0))
                            {
                                if (advancePaymentDetails == null)
                                {
                                    salary.AdvancePaymentDetails.Add(new AdvancePaymentDetails()
                                    {
                                        AdvancePaymentId = premium.AdvancePaymentId,
                                        SalaryId = salary.SalaryId,
                                        Value = APDetails,//premium.InstallmentValue,
                                        MonthDate = monthDate,
                                        IsTemporary = premium.Premium?.IsTemporary ?? 0,
                                        IsFrozen = IsFrozen.IsNotFrozen,
                                    });

                                }
                                else
                                {
                                    advancePaymentDetails.Modify(premium.AdvancePaymentId
                                        , APDetails, monthDate,
                                        premium.Premium?.IsTemporary ?? 0,
                                        IsFrozen.IsNotFrozen, salary.SalaryId);

                                }

                            }
                            else
                            {
                                premium.Repayment = (premium.AllValue - empSalary) <= 0 ? true : false;
                            }
                        }
                    }
                }
                Employee.Salaries.Add(salary);

                //*********اضافة علاوة مالية***********************************
                DateTime directlyDate = Employee.JobInfo.DirectlyDate ?? DateTime.MinValue.Date;
                if (monthDate.Month == directlyDate.Month && monthDate.Day == directlyDate.Day && (directlyDate.Year != DateTime.MinValue.Date.Year))
                {

                    var modify = Employee.JobInfo?.Modify();
                    modify?.DateBouns(Employee.JobInfo?.DateBouns?.AddYears(1))
                          .Bouns(Employee.JobInfo?.Bouns + 1)
                          .Confirm();
                }
            }
            if (Employee?.SalaryInfo?.BasicSalary != 0 && Employee?.JobInfo?.CurrentSituationId != 26)
            {
                var salary = new Salary()
                {
                    Employee = Employee,

                    BasicSalary = Employee.JobInfo.JobType == JobType.Designation
                                                 ? Employee.GetBasicSalaryByDegree(salaryUnits, Employee.JobInfo.SalayClassification ?? 0)
                                                 : BasicSalary,

                    IsSuspended = Employee.JobInfo.JobType == JobType.Designation
                                    ? Employee.GetSubsended(salarySubsended, monthdate2)
                                    : false,

                    SuspendedNote = Employee.JobInfo.JobType == JobType.Designation
                                    ? Employee.GetSubsendedNote(salarySubsended, monthdate2)
                                    : "",
                    // SuspendedNote = getFiltersubsnded?.FirstOrDefault().SuspendedNote,

                    AbsenceDays = Employee.Absences.Count(a => a.Date.Month == monthDate.Month && a.Date.Year == monthDate.Year),
                    BankBranchId = BankBranchId,
                    BankBranch = BankBranch,
                    BondNumber = BondNumber,
                    Date = date,
                    MonthDate = monthDate,
                    ////حسبة الايام من غير العطل
                    //ExtraWorkHoures = extraWorkHoure,
                    // حسبة ايام العطل
                    //ExtraWorkVacationHoures = extraWorkVacationHoure,
                    //Month = month,
                    JobNumber = Employee.JobInfo.JobNumber.ToString(),
                    // حسبة السلفة
                    AdvancePremiumInside = installmentValueInside,
                    AdvancePremiumOutside = installmentValueOutside,
                    ExtraValue = Employee.JobInfo.JobType == JobType.Designation
                                    ? Employee.GetExtraValueByDegree(salaryUnits, Employee.JobInfo.SalayClassification ?? 0)
                                    : ExtraValue,
                    ExtraGeneralValue = Employee.JobInfo.JobType == JobType.Designation
                                    ? Employee.GetExtraGeneralValueByDegree(salaryUnits
                                           , Employee.JobInfo.SalayClassification ?? 0)
                                    : ExtraGeneralValue,
                    FileNumber = FileNumber
                    //WithoutPay = // معادلة الاجازة بدون مرتب
                };
                if (Employee.AdvancePayments.Count() > 0)
                {

                    foreach (var premium in Employee.AdvancePayments)
                    {
                        if (!(premium.Repayment))
                        {
                            var advancePaymentDetails = premium.AdvancePaymentDetails?.FirstOrDefault(e => e.SalaryId == salary.SalaryId);
                            var salaryEmp = premium.AdvancePaymentDetails?.Where(a => a.MonthDate >= (new DateTime(premium.DeductionDate.Year, premium.DeductionDate.Month, 1))).Where(a => a.AdvancePaymentId == premium.AdvancePaymentId && a.Repayment == false);// ls.AdvancePaymentDetails.Where(a=>a.MonthDate >= ls.DeductionDate);
                            var AdvanceRepayment = premium.AdvancePaymentDetails?.Where(a => a.MonthDate >= (new DateTime(premium.DeductionDate.Year, premium.DeductionDate.Month, 1))).Where(a => a.AdvancePaymentId == premium.AdvancePaymentId && a.Repayment == true);
                            var empSalary = (salaryEmp?.Select(s => s.Value).Sum() ?? 0) + (AdvanceRepayment?.Select(s => s.PaymentValue).Sum() ?? 0);//- advancePaymentDetails.Value;

                            decimal APDetails = premium.InstallmentValue > (premium.AllValue - empSalary) ? (premium.AllValue - empSalary) <= 0 ? 0 : (premium.AllValue - empSalary) : premium.InstallmentValue;

                            if (!((premium.AllValue - empSalary) <= 0))
                            {
                                if (advancePaymentDetails == null)
                                {
                                    salary.AdvancePaymentDetails.Add(new AdvancePaymentDetails()
                                    {
                                        AdvancePaymentId = premium.AdvancePaymentId,
                                        SalaryId = salary.SalaryId,
                                        Value = APDetails,//premium.InstallmentValue,
                                        MonthDate = monthDate,
                                        IsTemporary = premium.Premium?.IsTemporary ?? 0,
                                        IsFrozen = IsFrozen.IsNotFrozen,
                                    });

                                }
                                else
                                {
                                    advancePaymentDetails.Modify(premium.AdvancePaymentId
                                        , APDetails, monthDate,
                                        premium.Premium?.IsTemporary ?? 0,
                                        IsFrozen.IsNotFrozen, salary.SalaryId);

                                }

                            }
                            else
                            {
                                premium.Repayment = (premium.AllValue - empSalary) <= 0 ? true : false;
                            }
                        }
                    }
                }
                Employee.Salaries.Add(salary);
                //*********اضافة علاوة مالية***********************************
                DateTime directlyDate = Employee.JobInfo.DirectlyDate ?? DateTime.MinValue.Date;
                if (monthDate.Month == directlyDate.Month && monthDate.Day == directlyDate.Day && (directlyDate.Year != DateTime.MinValue.Date.Year))
                {
                    var modify = Employee.JobInfo?.Modify();
                    modify?.DateBouns(Employee.JobInfo?.DateBouns?.AddYears(1))
                          .Bouns(Employee.JobInfo?.Bouns + 1)
                          .Confirm();
                }
            }
        }
        public void AdvancePremiumFreeze(bool active)
        {
            AdvancePremiumFreezeState = active;
        }
        public void FinancialImport(bool active)
        {
            FinancialImportState = active;
        }

    }
}
