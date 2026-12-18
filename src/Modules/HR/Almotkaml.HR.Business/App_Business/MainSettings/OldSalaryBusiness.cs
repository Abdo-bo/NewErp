using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using Almotkaml.HR.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class OldSalaryBusiness : Business, IOldSalaryBusiness
    {
        public OldSalaryBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Salary_OldSalary && permission;

        public SalaryIndexModel Index()
        {
            if (!HavePermission())
                return Null<SalaryIndexModel>(RequestState.NoPermission);
            var salaryLast = UnitOfWork.Salaries.GetLastClosedSalary();
            var year = salaryLast?.MonthDate.Year;
            var month = salaryLast?.MonthDate.Month;



            var grid = UnitOfWork.Salaries.GetClosedSalaryByMonth(year ?? 0, month ?? 0).ToGrid(Settings).ToList();

            return new SalaryIndexModel()
            {
                SalaryGrid = grid,
                Year = year,
                Month = month,


            };
        }

        public SalaryIndexModel Index(SalaryIndexModel model)
        {

            var salaries = UnitOfWork.Salaries.GetClosedSalaryByMonth(model.Year ?? 0, model.Month ?? 0).ToList();
            var holiday = UnitOfWork.Holidays.GetAll().ToList();
            foreach (var salary in salaries)
            {
                var EmpSal = new EmployeeSalary()
                {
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

                model.SalaryGrid.Add(row);

            }



            //model.SalaryGrid =
            //   UnitOfWork.Salaries.GetClosedSalaryByMonth(model.Year ?? 0, model.Month ?? 0).ToGrid(Settings).ToList();
            model.AdvancePaymentReportModel = new AdvancePaymentReportModel()
            {
                Year = model.Year ?? 0,
                Month = model.Month ?? 0,
            };
            model.SocialSecurityFundReportModel = new SocialSecurityFundReportModel()
            {
                Year = model.Year ?? 0,
                Month = model.Month ?? 0,
            };
            model.SolidarityFundReportModel = new SolidarityFundReportModel()
            {
                Year = model.Year ?? 0,
                Month = model.Month ?? 0,
            };
            model.TaxReportModel = new TaxReportModel()
            {
                Year = model.Year ?? 0,
                Month = model.Month ?? 0,
            };
            model.SalaryFormReportModel = new SalaryFormReportModel()
            {
                Year = model.Year ?? 0,
                Month = model.Month ?? 0,
                DivisionList = UnitOfWork.Divisions.GetAll().ToList(),
                JobList = UnitOfWork.Jobs.GetAll().ToList()
            };
            model.SalaryCardReportModel = new SalaryCardReportModel()
            {
                Year = model.Year ?? 0,
                Month = model.Month ?? 0,
                EmployeeList = UnitOfWork.Employees.GetAll().ToEmployeeList()
            };
            model.SalarySettlementReportModel = new SalarySettlementReportModel()
            {
                Year = model.Year ?? 0,
                Month = model.Month ?? 0,
                DivisionList = UnitOfWork.Divisions.GetAll().ToList(),
            };
            return model;
        }

        public SalaryFormModel Find(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_OldSalary))
                return Null<SalaryFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<SalaryFormModel>(RequestState.BadRequest);

            var salary = UnitOfWork.Salaries.Find(id);

            if (salary == null)
                return Null<SalaryFormModel>(RequestState.NotFound);

            return new SalaryFormModel()
            {
                SalaryId = id,
                JobNumber = salary.JobNumber,
                AbsenceDays = salary.AbsenceDays,
                //AdvancePremium = salary.AdvancePremium,
                BankBranchId = salary.BankBranchId,
                BankBranchName = salary.BankBranch?.Name,
                BasicSalary = salary.BasicSalary,
                BoundNumber = salary.BondNumber,
                CompanyShare = salary.CompanyShare(Settings),
                Date = salary.Date.FormatToString(),
                EmployeeId = salary.EmployeeId,
                EmployeeName = salary.Employee?.GetFullName(),
                EmployeeShare = salary.EmployeeShare(Settings),
                ExemptionTax = salary.ExemptionTax(Settings),
                ExtraWorkHoures = salary.ExtraWorkHoures,
                ExtraWorkVacationHoures = salary.ExtraWorkVacationHoures,
                IncomeTax = salary.IncomeTax(Settings),
                JihadTax = salary.JihadTax(Settings),
                Month = salary.Month,
                MonthDate = salary.MonthDate.ToString(),
                NetSalary = salary.NetSalary(Settings),
                PrepaidSalary = salary.PrepaidSalary,
                Sanction = salary.Sanction,
                SickVacation = salary.SickVacation(Settings),
                SolidarityFund = salary.SolidarityFund(Settings),
                StampTax = salary.StampTax(Settings),
                SubjectSalary = salary.SubjectSalary(Settings),
                FinalSalary = salary.FinalSalary(Settings),
                TotalSalary = salary.TotalSalary(Settings),
                Absence = salary.Absence(),
                ExtraWork = salary.ExtraWork(Settings),
                ExtraWorkVacation = salary.ExtraWorkVacation(Settings),
                SalaryPremiumList = UnitOfWork.Salaries.GetSalaryPremiumBy(salary.SalaryId).ToList(),
                //   PremiumList = UnitOfWork.Premiums.GetAll().ToList(),
                TemporaryPremium = new TemporaryPremiumModel()
                {
                    TemporaryPremiumGrid = UnitOfWork.Salaries.GetTemporaryPremium(salary.SalaryId).ToGrid()
                },
                CanSubmit = ApplicationUser.Permissions.Salary_OldSalary,
                SalaryCardReportModel = new SalaryCardReportModel()
                {
                    Month = salary.MonthDate.Month,
                    Year = salary.MonthDate.Year
                }
            };
        }

        public SalaryFormModel Report(SalaryFormModel model)
        {
            DateTime date = Convert.ToDateTime(model.MonthDate);
            model.SalaryCardReportModel = new SalaryCardReportModel()
            {
                Year = date.Year,

                Month = date.Month
            };
            return model;
        }


        public bool View(AdvancePaymentReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            //var salaries = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);

            //if (salaries == null)
            //    return false;

            var grid = new HashSet<AdvancePaymentReportGridRow>();

            //foreach (var salary in salaries)
            //{
            //    var row = new AdvancePaymentReportGridRow()
            //    {
            //        Name = salary.Employee?.GetFullName(),
            //        JobNumber = salary.JobNumber,///////
            //        PrepaidSalary = salary.PrepaidSalary,
            //        AdvancePaymentInside = salary.AdvancePremiumInside,//////////////////
            //        AdvancePaymentOutside = salary.AdvancePremiumOutside,//////////////////
            //        CostCenterId = salary.Employee?.JobInfo?.Unit?.Division?.Department?.CenterId ?? 0,
            //        CostCenterName = salary.Employee?.JobInfo?.Unit?.Division?.Department?.Center?.Name,
            //    };

            //    grid.Add(row);
            //}

            //model.Grid = grid;

            //return true;
            var employees = UnitOfWork.Salaries.GetEmployeeReportDate().ToList();
            var GetAdvanse = UnitOfWork.AdvancePayments.GetAll().ToGrid();
            foreach (var advancePayments in employees.Where(s => s.AdvancePayments.Count() != 0))
            {

                foreach (var row2 in GetAdvanse.Where(s => s.EmployeeID == advancePayments.EmployeeId))
                {
                    var salaryEmp = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy(row2.DeductionDate.ToDateTime()).Where(a => a.AdvancePaymentId == row2.AdvancePaymentId);
                    var AdvanceRepayment = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(row2.AdvancePaymentId);
                    var empSalary = salaryEmp.Select(s => s.Value).Sum() + AdvanceRepayment.Select(s => s.PaymentValue).Sum();
                    //****************************************
                    var MonthDateOpenedSalary = UnitOfWork.Salaries.GetOpenedSalary().Select(s => s.MonthDate).FirstOrDefault();
                    var empSalary2 = salaryEmp.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.Value).Sum();
                    //****************************************
                    grid.Add(new AdvancePaymentReportGridRow()
                    {
                        PremiumumName = row2.PremiumName,
                        EmployeeName = row2.EmployeeName,
                        JobNumber = advancePayments.JobInfo?.JobNumber .ToString(), ///////
                        Date = row2.DeductionDate,
                        Value = row2.AllValue,
                        Rest = (empSalary - empSalary2) > row2.AllValue ? row2.AllValue : (empSalary - empSalary2),
                        InstallmentValue = row2.InstallmentValue > (row2.AllValue - (empSalary - empSalary2)) ? (row2.AllValue - (empSalary - empSalary2)) <= 0 ? 0 : (row2.AllValue - (empSalary - empSalary2)) : row2.InstallmentValue,

                    });
                }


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
                    SafeShare  = salary.EmployeeShare(Settings) + salary.CompanyShare(Settings),
                    CostCenterId = salary.Employee?.JobInfo?.CenterId ?? 0,
                    CostCenterName = salary.Employee?.JobInfo?.Center?.Name,
                    SecurityNumber = salary.Employee?.SalaryInfo?.SecurityNumber,
                    NationalNumber = salary.Employee?.NationalNumber,
                    SocialSecurityFundBondNumber = salary.Employee?.SalaryInfo?.SecurityNumber,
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
                    CostCenterName = salary.Employee?.JobInfo?.Center?.Name??"",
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
                    TaxSum = salary.IncomeTax(Settings) + salary.JihadTax(Settings),///////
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
                    NetSalary = salary.NetSalary(Settings),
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
                    //PrepaidSalaryAndAdvancePremium = salary.PrepaidSalary + salary.AdvancePremium,
                    Sanction = salary.Sanction,//////////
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
                    EmployeeStat = salary.IsSuspended ? 1 : 0
                    //WithoutPay =/////////////
                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }

        public bool View(SalaryCardReportModel model, int id)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByEmployeeAndMonth(model.Year, model.Month, id).ToList();

            if (salaries == null)
                return false;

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
                    //WithoutPay = salary.w,
                    Absence = salary.Absence(),
                    SickVacation = salary.SickVacation(Settings),
                    BankBranchName = salary.BankBranch?.Name,
                    //BounName = salary.,
                    //BounValue = salary.,
                    ExemptionTax = salary.ExemptionTax(Settings),
                    FinancialNumber = salary.Employee?.SalaryInfo?.FinancialNumber,
                    GuaranteeType = salary.Employee?.SalaryInfo?.GuaranteeType ?? 0,
                    IncomeTax = salary.IncomeTax(Settings),
                    JihadTax = salary.JihadTax(Settings),
                    NetSalary = salary.NetSalary(Settings),
                    SecurityNumber = salary.Employee?.SalaryInfo?.SecurityNumber,
                    StampTax = salary.StampTax(Settings),
                    SubjectSalary = salary.SubjectSalary(Settings),
                    SalaryPremiumList = UnitOfWork.Salaries.GetSalaryPremiumBy(salary.SalaryId).ToList(),
                    //  PremiumList = UnitOfWork.Premiums.GetAll().ToList(),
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
                    NationalNumber = salary.Employee?.NationalNumber
                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }
        public bool SearchByDate(SalaryFormModel model)
        {

            var grid = new List<EmployeeReportGridRow>();
            //***************************************************************
            var PremiumSettingReportList = new List<PremiumAllListItem>();
            var PremiumSettingSalaryFormList = new List<PremiumAllSalaryFormListItem>();
            var PremiumCheckListValues = new List<PremiumCheckListItem>();
            var PremiumCheckListSalaryCertificate = new List<PremiumCheckListItem>();
            var employeePremiumList = new List<TemEmployeePremiumListItemEE>();
            var PremiumCheckListReport = new List<PremiumCheckListItemReport>();
            var PremiumCheckListReport2 = new List<PremiumCheckListItemReport>();
            //***************************************************************
            var premiumCheckBounList = new List<PremiumAllListItem>();
            var premiumCheckDiscountList = new List<PremiumAllListItem>();
            //***************************************************************
            var premiumCheckSalaryFormBounList = new List<PremiumAllSalaryFormListItem>();
            var premiumCheckSalaryFormDiscountList = new List<PremiumAllSalaryFormListItem>();

            var GetSalary = UnitOfWork.Salaries.GetSalaryByMonth(model.Year , model.Month);

            decimal _Clamp = 0; // الهيئات القضائية
            var NameSolidrty = "خصم التضامن";
            var NameJihad = "خصم الجهاد";
            var NameShara = "خصم الضمان";

         
                //*************************************
                decimal? TotalOtherBonuses = 0;
                decimal? TotalOtherAdvance = 0;
                decimal? TotalOtherDiscounts = 0;
                //*************************************
                foreach (var salary in GetSalary.Where(s=>s.EmployeeId==1111))
                {
                    if (salary.BasicSalary != 0)
                    {
                        //
                        if (salary.IsSuspended == false)
                        {
                            var GetSubsended = UnitOfWork.HistorySubsended.GetAll().Where(s => s.ISSubsended == false && s.IsClose == true && s.EmployeeId == salary?.Employee?.EmployeeId && s.MonthDate == salary.MonthDate.ToString()).ToList();

                            var Messgae = "";
                            var datesupsended = "";
                            bool issubeded = false;

                            foreach (var row2 in GetSubsended)
                            {
                                //issubeded = true;
                                //Messgae = row2.iSCloseMessage;
                                //NetSalarySum.Add(row2.NetSalray);
                                ////Absence.Add(row2.Absence);
                                //SolidarityFundBondNumber.Add(row2.SolidarityFundBond);
                                //Jihad.Add(row2.jihad);
                                ////AbsenceDay.Add(row2.AbsenceDays);
                                ////SocialSecurityFundBondNumber.Add(row2.SocialSecurityFundBondNumber);
                                //subject.Add(row2.subject);
                            }


                            //else
                            //{

                            //    NetSalarySum.Add(salary.NetSalary(Settings));
                            //}
                            //var SumNet = NetSalarySum.Sum();
                            //var SumJihad = Jihad.Sum();
                            //var SumabAbsensesDay = AbsenceDay.Sum();
                            //var SumAbsence = Absence.Sum();
                            //var SumEmployeShara = NetSalarySum.Sum();
                            //var SumSeciurety = SocialSecurityFundBondNumber.Sum();
                            //var SumSolidrty = SolidarityFundBondNumber.Sum();

                           

                                PremiumSettingSalaryFormList = Settings.PremiumAllSalaryFormListItem.ToDeserializedObject<List<PremiumAllSalaryFormListItem>>();
                                var PremiumCheckList = PremiumSettingSalaryFormList;
                                decimal? PremiumValue = 0;

                                //**********************************علاوات أخرى**************************
                                var ListTotalOtherBonuses = UnitOfWork.Premiums.GetAll().Where(d => d.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance
                                                                && d.DiscountOrBoun == DiscountOrBoun.Boun).ToTemList().ToList()
                                                                .Where(d => !PremiumCheckList.Any(p => p.PremiumId == d.PremiumId));
                                //***********************************سلف أخرى*************************
                                var ListTotalOtherAdvance = UnitOfWork.Premiums.GetAll().Where(d => d.ISAdvancePremmium == ISAdvancePremmium.ISAdvance).ToTemList().ToList()
                                                                .Where(d => !PremiumCheckList.Any(p => p.PremiumId == d.PremiumId));
                                //***********************************خصميات أخرى*************************

                                var ListTotalOtherDiscounts = UnitOfWork.Premiums.GetAll().Where(d => d.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance
                                                               && d.DiscountOrBoun == DiscountOrBoun.Discount).ToTemList().ToList()
                                                               .Where(d => !PremiumCheckList.Any(p => p.PremiumId == d.PremiumId));
                                //*************************************************************************************************
                                var PremiumValuesForSummary = new List<PremiumCheckListItem>();
                                var advancePayment = GetAdvancePayment(salary?.Employee?.AdvancePayments);// UnitOfWork.AdvancePayments.GetAll().Where(s => s.EmployeeId == salary?.Employee?.EmployeeId);
                                var employeePremium = UnitOfWork.Employees.GetTemEmployeePremiumBy(salary.EmployeeId, (new DateTime(model.Year , model.Month, 1))).ToListByDate();
                                var salaryPremium = UnitOfWork.Salaries.GetTemSalaryPremiumBy(salary.SalaryId);
                                foreach (var ep in employeePremium)//Premium--غير مؤقتة
                                {
                                    PremiumValuesForSummary.Add(new PremiumCheckListItem()
                                    {
                                        PremiumId = ep.PremiumId,
                                        EmployeeID = salary.Employee.EmployeeId,
                                        Value = ep.Value,
                                    });
                                }
                                foreach (var ep in advancePayment)//Premium--السلف
                                {
                                    PremiumValuesForSummary.Add(new PremiumCheckListItem()
                                    {
                                        PremiumId = ep.PremiumId,
                                        EmployeeID = salary.Employee.EmployeeId,
                                        Value = ep.InstallmentValue,
                                    });
                                }
                                foreach (var ep in salaryPremium)//Premium--مؤقتة
                                {
                                    PremiumValuesForSummary.Add(new PremiumCheckListItem()
                                    {
                                        PremiumId = ep.PremiumId,
                                        EmployeeID = salary.Employee.EmployeeId,
                                        Value = ep.Value,
                                    });
                                }
                                foreach (var premiumChecks in PremiumCheckList.Where(p => p.SalaryForm == 0))
                                {

                                    PremiumValue = PremiumValuesForSummary?.Where(s => s?.PremiumId == premiumChecks.PremiumId).Sum(s => s.Value) ?? 0;
                                    //PremiumValue2 = advancePayment?.Where(a => a.PremiumId == premiumChecks.PremiumId).Sum(a => a.InstallmentValue) ?? 0; //salary?.EmployeePremium?.Where(s => s?.AdvancePayment.PremiumId == premiumChecks.PremiumId).Sum(s => s.AdvancePayment.InstallmentValue) ?? 0;

                                    PremiumCheckListValues.Add(new PremiumCheckListItem()
                                    {
                                        Name = premiumChecks.Name,
                                        PremiumId = premiumChecks.PremiumId,
                                        EmployeeID = salary.Employee.EmployeeId,
                                        IsSelected = premiumChecks?.IsSelected ?? false,
                                        Location = premiumChecks?.Location ?? 0,
                                        LocationXY = premiumChecks.LocationXY,
                                        SalaryForm = premiumChecks.SalaryForm,
                                        Value = PremiumValue ?? 0,
                                        DiscountOrBoun = premiumChecks.DiscountOrBoun,
                                    });
                                }
                                foreach (var list1 in ListTotalOtherBonuses)
                                {
                                    TotalOtherBonuses = TotalOtherBonuses + PremiumValuesForSummary?.Where(s => s?.PremiumId == list1.PremiumId).Sum(s => s.Value) ?? 0;

                                }
                                foreach (var list1 in ListTotalOtherDiscounts)
                                {
                                    TotalOtherDiscounts = TotalOtherDiscounts + PremiumValuesForSummary?.Where(s => s?.PremiumId == list1.PremiumId).Sum(s => s.Value) ?? 0;

                                }
                                foreach (var list1 in ListTotalOtherAdvance)
                                {
                                    TotalOtherAdvance = TotalOtherAdvance + PremiumValuesForSummary?.Where(s => s?.PremiumId == list1.PremiumId).Sum(s => s.Value) ?? 0;

                                }
                            
                           
                            var holiday = UnitOfWork.Holidays.GetAll().ToList();

                            var EmpSal = new EmployeeSalary()
                            {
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
                            };
                            EmpSal.CalculateSalary(Settings);
                            grid.Add(new EmployeeReportGridRow()
                            {

                                Isubsended = issubeded,
                                IsclodseMessage = Messgae,
                                DateSubsended = datesupsended,

                                dateSalary = salary?.MonthDate.Month + "/" + salary?.MonthDate.Year,

                                BankName = salary?.Employee?.SalaryInfo?.BankBranch?.Bank?.Name,
                                //العلاوة
                                Boun = salary?.Employee?.JobInfo?.Bouns ?? 0,
                                //تاريخ المرتب
                                DateSalary = salary?.MonthDate.Month + "-" + salary.MonthDate.Year,

                                //  CostCenterName=salary?.Employee?.
                                //اسم الموظف
                                Name = salary?.Employee?.GetFullName(),
                                //صندوق التضامن 
                                SolidarityFund = salary?.SolidarityFundValue??0,

                                //المرتب الاساس
                                BasicSalary = salary?.BasicSalary ?? 0,
                                //هيئة قضائية
                                //Clamp = salary?.Employee.(Settings) ?? 0,
                                //قيمة الغياب
                                Absence = salary?.AbsenceValue??0,
                                //حصة الشركة من الضمان
                                CompanyShare = salary?.CompanyShareValue ?? 0,
                                //حصة الخزانة
                                SafeShare = salary?.SafeShareValue ?? 0,
                                //حصة الموظف من الضظمان
                                EmployeeShare =salary?.EmployeeShareValue ?? 0,
                                //الاعفاء الضريبي 
                                ExemptionTax = salary?.ExemptionTaxValue ?? 0,
                                //عمل اضافي
                                ExtraWork = 0,
                                //اضافي ممتاز
                                ExtraWorkVacation = 0,
                                //ضريبة الدخل
                                IncomeTax = salary?.IncomeTax(Settings) ?? 0,
                                //ضريبة الجهاد
                                JihadTax = salary?.JihadTaxValue?? 0,
                                //صافي المرتب
                                NetSalary = salary?.NetSalaryValue ?? 0,
                                //إجمالي الخصميات
                                Discound = salary?.TotalDiscountValue ?? 0,
                                // إجمالي العلاوات
                                AllBouns = (salary?.AllBouns(Settings) ?? 0),
                                //PrepaidSalaryAndAdvancePremium = row.PrepaidSalaryAndAdvancePremium,
                                //الاجزاءت
                                Sanction = salary?.Sanction ?? 0,
                                //ضريبة اجازة مرضية
                                SickVacation = salary?.SickVacationValue ?? 0,
                                //ضريبة الدمغة
                                StampTax = salary?.StampTaxValue ?? 0,
                                //المرتب الخاضع للضرائب
                                SubjectSalary = salary?.SubjectSalaryValue ?? 0,
                                //اجمالي المرتب
                                TotalSalary = salary?.TotalSalaryValue ?? 0,
                                //بدون مرتب
                                WithoutPay = salary?.WithoutPay ?? 0,
                                //سلفة داخلية
                                AdvancePremiumInside = salary?.AdvancePremiumInside ?? 0,
                                //سلفة خارجية
                                AdvancePremiumOutside = salary?.AdvancePremiumOutside ?? 0,
                                AccumulatedValue = salary?.AccumulatedValue ?? 0,
                                RewindValue = salary?.Reward ?? 0,
                                GroupLife = 0,
                                //النفقة الشرعية
                                FinalSalaryLegal = salary?.AlimonyValue ?? 0,
                                //المرتب المحول للمصرف
                                FinalySalary = salary?.FinalSalaryValue?? 0 ,


                                FinalSalaryCertified = salary?.FinalSalaryValue ?? 0,

                                EmployeeName = salary?.Employee?.GetFullName(),
                                FullName = salary?.Employee?.GetFullName(),
                                BankBranchName = salary?.Employee?.SalaryInfo?.BankBranch?.Name,
                                BankBranchId = salary?.Employee?.SalaryInfo?.BankBranchId ?? 0,
                                //رقم الحساب
                                BondNumber = salary?.Employee?.SalaryInfo?.BondNumber,

                                DateOfAppointmentDecision = salary?.Employee?.JobInfo?.EmploymentValues?.DesignationResolutionDate.Value.Year + "-" + salary?.Employee?.JobInfo?.EmploymentValues?.DesignationResolutionDate.Value.Month + "-" + salary?.Employee?.JobInfo?.EmploymentValues?.DesignationResolutionDate.Value.Day,

                                BookFamilySourceNumber = salary?.Employee?.BookFamilySourceNumber,
                                DegreeNote = salary?.Employee?.JobInfo?.DegreeNote,
                                NationaltyMother = salary?.Employee?.NationaltyMother,



                                DonorFoundation = salary?.Employee?.Qualifications?.FirstOrDefault()?.NameDonorFoundation,
                                Qualification = salary?.Employee?.Qualifications?.FirstOrDefault()?.QualificationType?.Name,
                                DateQualification = salary?.Employee?.Qualifications?.FirstOrDefault()?.Date.Date,
                                Specialty = salary?.Employee?.Qualifications?.FirstOrDefault()?.Specialty?.Name,
                                //الرقم الضماني
                                SecurityNumber = salary?.Employee?.SalaryInfo?.SecurityNumber,
                                Notes = salary?.Employee?.JobInfo?.Notes,
                                JobType = salary?.Employee?.JobInfo?.JobType ?? 0,
                                Degree = salary?.Employee?.JobInfo?.DegreeNow ?? 0,
                                CenterName = salary?.Employee?.JobInfo?.Center?.Name,
                                ClassificationOnWorkName = salary?.Employee?.JobInfo?.ClassificationOnSearching?.Name,
                                ClassificationOnSearchingName = salary?.Employee?.JobInfo?.ClassificationOnSearching?.Name,
                                JobNumber = salary?.Employee?.JobInfo? .JobNumber.ToString() ?? "",
                                Phone = salary?.Employee?.Phone,
                                NationalityName = salary?.Employee?.Nationality?.Name,
                                Address = salary?.Employee?.Address,
                                DegreeNow = salary?.Employee?.JobInfo?.DegreeNow ?? 0,
                                VacationBalance = salary?.Employee?.JobInfo?.VacationBalance ?? 0,
                                AdjectiveEmployeeName = salary?.Employee?.JobInfo?.AdjectiveEmployee?.Name,
                                AdjectiveEmployeeTypeName = salary?.Employee?.JobInfo?.AdjectiveEmployee?.AdjectiveEmployeeType?.Name,
                                AdjectiveMilitary = salary?.Employee?.MilitaryData?.AdjectiveMilitary ?? 0,
                                BirthDate = salary?.Employee?.BirthDate?.FormatToString(),
                                BirthPlace = salary?.Employee?.BirthPlace,
                                BloodType = salary?.Employee?.BloodType ?? 0,
                                BookletCivilRegistry = salary?.Employee?.Booklet?.CivilRegistry,
                                BookletFamilyNumber = salary?.Employee?.Booklet?.FamilyNumber,
                                BookletIssueDate = salary?.Employee?.Booklet?.IssueDate?.FormatToString(),
                                BookletIssuePlace = salary?.Employee?.Booklet?.IssuePlace,
                                BookletNumber = salary?.Employee?.Booklet?.Number,
                                BookletRegistrationNumber = salary?.Employee?.Booklet?.RegistrationNumber,
                                Bouns = salary?.Employee?.JobInfo?.Bouns ?? 0,
                                BranchName = salary?.Employee?.Place?.Branch?.Name,
                                ChildernCount = salary?.Employee?.ChildernCount ?? 0,
                                College = salary?.Employee?.MilitaryData?.College,
                                ContactInfoAddress = salary?.Employee?.ContactInfo?.Address,
                                ContactInfoNearKindr = salary?.Employee?.ContactInfo?.NearKindr,
                                ContactInfoNearPoint = salary?.Employee?.ContactInfo?.NearPoint,
                                ContactInfoNote = salary?.Employee?.ContactInfo?.Note,
                                ContactInfoPhone = salary?.Employee?.ContactInfo?.Phone,
                                ContactInfoRelativeRelation = salary?.Employee?.ContactInfo?.RelativeRelation,
                                ContactInfoWorkAddress = salary?.Employee?.ContactInfo?.WorkAddress,
                                CurrentSituationName = salary?.Employee?.JobInfo?.CurrentSituation?.Name,
                                DateBouns = salary?.Employee?.JobInfo?.DateBouns?.FormatToString(),
                                DateDegreeNow = salary?.Employee?.JobInfo?.DateDegreeNow?.FormatToString(),
                                DateMeritBouns = salary?.Employee?.JobInfo?.DateMeritBouns?.FormatToString(),
                                DateMeritDegreeNow = salary?.Employee?.JobInfo?.DateMeritDegreeNow?.FormatToString(),
                                //DegreeLastResolutionNumber = salary?.Employee?.JobInfo??.DegreeLastResolutionNumber ?? 0,
                                DepartmentName = salary?.Employee?.JobInfo?.Department?.Name,
                                DirectlyDate = salary?.Employee?.JobInfo?.DirectlyDate?.FormatToString(),
                                DivisionName = salary?.Employee?.JobInfo?.Division?.Name,
                                Email = salary?.Employee?.JobInfo?.Unit?.Division?.Department?.Name,
                                EnglishFatherName = salary?.Employee?.EnglishFatherName,
                                EnglishFirstName = salary?.Employee?.EnglishFirstName,
                                EnglishGrandfatherName = salary?.Employee?.EnglishGrandfatherName,
                                EnglishLastName = salary?.Employee?.EnglishLastName,
                                FatherName = salary?.Employee?.FatherName,
                                FirstName = salary?.Employee?.FirstName,
                                Gender = salary?.Employee?.Gender ?? 0,
                                //  QualificationTypeId=salary?.Employee?.Qualifications.Select(s=>s.QualificationType.Name).First(),
                                GrandfatherName = salary?.Employee?.GrandfatherName,
                                GranduationDate = salary?.Employee?.MilitaryData?.GranduationDate?.FormatToString(),
                                IdentificationCardIssueDate = salary?.Employee?.IdentificationCard?.IssueDate?.FormatToString(),
                                IdentificationCardIssuePlace = salary?.Employee?.IdentificationCard?.IssuePlace,
                                IdentificationCardNumber = salary?.Employee?.IdentificationCard?.Number,
                                JobName = salary?.Employee?.JobInfo?.Job?.Name,
                                JobInfoNotes = salary?.Employee?.JobInfo?.Notes,
                                JobNumberApproved = salary?.Employee?.JobInfo?.JobNumberApproved ?? 0,
                                LastName = salary?.Employee?.LastName,
                                LibyanOrForeigner = salary?.Employee?.LibyanOrForeigner ?? 0,
                                MilitaryNumber = salary?.Employee?.MilitaryData?.MilitaryNumber,
                                MotherName = salary?.Employee?.MotherName,
                                MotherUnit = salary?.Employee?.MilitaryData?.MotherUnit,
                                NationalNumber = salary?.Employee?.NationalNumber,
                                PassportAutoNumber = salary?.Employee?.Passport?.AutoNumber,
                                PassportIssueDate = salary?.Employee?.Passport?.IssueDate?.FormatToString(),
                                PassportIssuePlace = salary?.Employee?.Passport?.IssuePlace,
                                PassportNumber = salary?.Employee?.Passport?.Number,
                                PlaceName = salary?.Employee?.Place?.Name,
                                Rank = salary?.Employee?.MilitaryData?.Rank,
                                Religion = salary?.Employee?.Religion ?? 0,
                                SocialStatus = salary?.Employee?.SocialStatus ?? 0,
                                StaffingName = salary?.Employee?.JobInfo?.Staffing?.Name,
                                StaffingTypeName = salary?.Employee?.JobInfo?.Staffing?.StaffingType?.Name,
                                Subunit = salary?.Employee?.MilitaryData?.Subunit,
                                UnitName = salary?.Employee?.JobInfo?.Unit?.Name,
                                EmployeeID = salary?.Employee?.EmployeeId.ToString(),
                                PremiumListReport = PremiumCheckListReport,
                                TotalOtherAdvance = TotalOtherAdvance ?? 0,
                                TotalOtherBonuses = TotalOtherBonuses ?? 0,
                                TotalOtherDiscounts = TotalOtherDiscounts ?? 0,
                                Alimony = salary?.AlimonyValue ?? 0,
                                CourtName = salary?.Employee?.SalaryInfo?.Court?.CourtName ?? "",
                                TotalDiscounts = salary?.TotalDiscountValue ?? 0,
                            });

                            if (salary?.Employee?.JobInfo?.SalayClassification == SalayClassification.Clamp)
                                _Clamp += salary?.TotalSalary(Settings) ?? 0;
                          
                        }
                    }
                }
             
            
            var datasources = new List<EmployeeReportGridRow>();

            foreach (var salary in GetSalary?.Where(s => s.EmployeeId == model.EmployeeId))
            {

                datasources.Add(new EmployeeReportGridRow()
                {
                    ValueDiscountm = salary?.EmployeeShare(Settings) ?? 0,
                    DiscountName = NameShara
                });
            }
            foreach (var salary in GetSalary?.Where(s => s.EmployeeId == model.EmployeeId))
            {

                datasources.Add(new EmployeeReportGridRow()
                {
                    ValueDiscountm = salary?.SolidarityFund(Settings) ?? 0,
                    DiscountName = NameSolidrty
                });
            }
            foreach (var salary in GetSalary?.Where(s => s.EmployeeId == model.EmployeeId))
            {
                datasources.Add(new EmployeeReportGridRow()
                {
                    ValueDiscountm = salary?.JihadTax(Settings) ?? 0,
                    DiscountName = NameJihad
                });
                foreach (var salaryPremium in salary?.SalaryPremiums?.Where(s => s.Premium.DiscountOrBoun == DiscountOrBoun.Discount))
                {
                    datasources.Add(new EmployeeReportGridRow()
                    {
                        DiscountName = salaryPremium.Premium.Name,
                        ValueDiscountm = salaryPremium.Value
                    });
                }
                foreach (var Advance in salary?.Employee?.AdvancePayments?.Where(s => s.EmployeeId == model.EmployeeId))
                {
                    datasources.Add(new EmployeeReportGridRow()
                    {
                        DiscountName = Advance.Premium?.Name,
                        ValueDiscountm = Advance.RestValue
                    });
                }

                grid.AddRange(datasources);

                var datasourcesPremium = new List<EmployeeReportGridRow>();

                foreach (var salaryPremium in salary.SalaryPremiums.Where(s => s.Premium.DiscountOrBoun == DiscountOrBoun.Boun))
                {
                    datasourcesPremium.Add(new EmployeeReportGridRow()
                    {
                        ValuePremiumum = salaryPremium.Value,
                        PremiumumName = salaryPremium.Premium.Name
                    });
                }
                grid.AddRange(datasourcesPremium);

                var datasourcesClamp = new List<EmployeeReportGridRow>();

                datasourcesClamp.Add(new EmployeeReportGridRow()
                {
                    Clamp = _Clamp,
                });

                grid.AddRange(datasourcesClamp);             
            }


            //**********************************علاوات غير خاضعة و غير مؤقتة**************************
            decimal? ListBonusesIsNotSubject = UnitOfWork.Employees.GetEmployeePremium().Where(d => d.Premium.IsSubject == IsSubject.IsNotSubject
                                            && d.Premium.DiscountOrBoun == DiscountOrBoun.Boun).ToTemList().ToList().Select(d => d.Value).Sum();
            var ListBonusesIsNotSubject001 = UnitOfWork.Employees.GetEmployeePremium().Where(d => d.Premium.IsSubject == IsSubject.IsNotSubject
                                    && d.Premium.DiscountOrBoun == DiscountOrBoun.Boun).ToTemList().ToList();

            //***********************************خصميات غير خاضعة و غير مؤقتة*************************

            decimal? ListDiscountsIsNotSubject = UnitOfWork.Employees.GetEmployeePremium().Where(d => d.Premium.IsSubject == IsSubject.IsNotSubject
                                            && (d.Premium.DiscountOrBoun == DiscountOrBoun.Discount && d.Premium.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance)).ToTemList()
                                            .ToList().Select(d => d.Value).Sum();


            //*******************************************************
            model.PremiumCheckListItem = PremiumCheckListValues;
            model.PremiumListReport = PremiumCheckListReport2;
            //******************************************************
            model.PremiumCheckBounList = premiumCheckBounList;
            model.PremiumCheckDiscountList = premiumCheckDiscountList;
            model.PremiumCheckSettingReport = PremiumSettingReportList;
            //******************************************************
            model.PremiumCheckSalaryFormBounList = premiumCheckSalaryFormBounList;
            model.PremiumCheckSalaryFormDiscountList = premiumCheckSalaryFormDiscountList;
            model.PremiumCheckSettingSalaryFormReport = PremiumSettingSalaryFormList;
            model.Row = Settings.Row;
            model.Col = Settings.Col;
            //******************************************************
            model.BonusesIsNotSubject = ListBonusesIsNotSubject ?? 0;
            model.DiscountsIsNotSubject = ListDiscountsIsNotSubject ?? 0;
            //******************************************************
            model.Grid = grid;

            return true;

        }
        public List<AdvancePayment> GetAdvancePayment(ICollection<AdvancePayment> advanceP)
        {
            var advancePaymentGrid = new List<AdvancePayment>();
            foreach (var advancePayments in advanceP)
            {
                var salaryEmp = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy(advancePayments.DeductionDate).Where(a => a.AdvancePaymentId == advancePayments.AdvancePaymentId);
                var AdvanceRepayment = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(advancePayments.AdvancePaymentId);
                var empSalary = salaryEmp.Select(s => s.Value).Sum() + AdvanceRepayment.Select(s => s.PaymentValue).Sum();
                //****************************************
                var MonthDateOpenedSalary = UnitOfWork.Salaries.GetOpenedSalary().Select(s => s.MonthDate).FirstOrDefault();
                var empSalary2 = salaryEmp.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.Value).Sum();
                //****************************************

                var row = new AdvancePayment()
                {
                    PremiumId = advancePayments.PremiumId,
                    EmployeeId = advancePayments.EmployeeId,
                    AllValue = advancePayments.AllValue,
                    InstallmentValue = advancePayments.InstallmentValue > (advancePayments.AllValue - (empSalary - empSalary2)) ? (advancePayments.AllValue - (empSalary - empSalary2)) <= 0 ? 0 : (advancePayments.AllValue - (empSalary - empSalary2)) : advancePayments.InstallmentValue, //ls.AllValue - empSalary, //row.Value,                       
                };

                advancePaymentGrid.Add(row);
            }
            return advancePaymentGrid.ToList();
        }
    }
}