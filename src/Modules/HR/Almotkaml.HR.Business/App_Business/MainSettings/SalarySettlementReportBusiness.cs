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
    public class SalarySettlementReportBusiness : Business, ISalarySettlementReportBusiness
    {
        IList<decimal> NetSalarySum = new List<decimal>();
        IList<decimal> EmployeSahra = new List<decimal>();
        IList<decimal> Jihad = new List<decimal>();
        IList<int> AbsenceDay = new List<int>();
        IList<decimal> Absence = new List<decimal>();
        IList<decimal> SolidarityFundBondNumber = new List<decimal>();
        decimal xxx = 0;
        IList<decimal> subject = new List<decimal>();
        IList<decimal> Total = new List<decimal>();
        IList<decimal> Final = new List<decimal>();
        IList<decimal> SocialSecurityFundBondNumber = new List<decimal>();


        public SalarySettlementReportBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.SalarySettlementReport && permission;

        public SalarySettlementReportModel Prepare()
        {
            var ddd = UnitOfWork.Centers.GetAll().ToList().ToList();

            if (!HavePermission(ApplicationUser.Permissions.SalarySettlementReport))
                return Null<SalarySettlementReportModel>(RequestState.NoPermission);

            return new SalarySettlementReportModel()
            {
                AdvanseNameList = UnitOfWork.Premiums.GetAll().ToListPremiumums(),
                PremiumListRE = UnitOfWork.Premiums.GetAll().ToListRE(),
                DateFrom = DateTime.Now.Date.FormatToString(),
                DateTo = DateTime.Now.Date.FormatToString(),
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
                BankList = UnitOfWork.Banks.GetAll().ToList(),
                CenterList = UnitOfWork.Centers.GetAll().ToList(),
                PremiumCheckListItem = UnitOfWork.Premiums.GetAll().ToCheckList(),
            };
        }

        public void Refresh(SalarySettlementReportModel model)
        {
            model.AdvanseNameList = UnitOfWork.Premiums.GetAll().ToListPremiumums();
            model.PremiumListRE = UnitOfWork.Premiums.GetAll().ToListRE();
            model.BankList = UnitOfWork.Banks.GetAll().ToList();

            model.BankBranchList = model.BankId > 0
            ? UnitOfWork.BankBranches.GetBankBranchWithBank(model.BankId ?? 0).ToList()
            : new HashSet<BankBranchListItem>();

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

            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId ?? 0);
            if (!model.PremiumCheckListItem.Any())
                model.PremiumCheckListItem = UnitOfWork.Premiums.GetAll().ToCheckList();


            if (employee == null)
                return;

            model.EmployeeName = employee.GetFullName();


        }

        public bool ViewPledge(SalarySettlementReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var employee = UnitOfWork.Employees.Find(model.EmployeeId);

            if (employee == null)
                return false;

            var grid = new List<PledgeReportGridRow>();

            var row = new PledgeReportGridRow()
            {
                NationalNumber = employee.NationalNumber,
                BankName = employee.SalaryInfo?.BankBranch?.Bank?.Name + "-" + employee.SalaryInfo?.BankBranch?.Name,
                BondNumber = employee.SalaryInfo?.BondNumber,
                EmployeeName = employee.GetFullName()
            };

            grid.Add(row);
            model.PledgeReportGrid = grid;

            return true;
        }

        public bool ViewSalaryCertificate(SalarySettlementReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var salary = UnitOfWork.Salaries.GetSalaryBy(model.EmployeeId ?? 0, model.DateFrom.ToDateTime());

            if (salary == null)
                return false;

            var grid = new List<SalaryCertificateReportGridRow>();

            var row = new SalaryCertificateReportGridRow()
            {
                NationalNumber = salary.Employee?.NationalNumber,
                EmployeeName = salary.Employee?.GetFullName(),
                //MawadaFund = salary.,
                BasicSalary = salary.BasicSalary,
                SolidarityFund = salary.SolidarityFund(Settings),
                SocialSecurityFund = salary.EmployeeShare(Settings),
                JihadTax = salary.JihadTax(Settings),
                NetSalary = salary.NetSalary(Settings),
                //AdvancePaymentName = salary.ad,
                //AdvancePaymentValue = salary.,
                Boun = salary.Employee?.JobInfo?.Bouns ?? 0,
                Degree = salary.Employee?.JobInfo?.DegreeNow.ToString(),
                //DiscountTotal = ,
                //SalaryTotal =
            };

            grid.Add(row);
            model.SalaryCertificateReportGrid = grid;

            return true;
        }

        public bool ViewPensionFund(SalarySettlementReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryBy(model.EmployeeId ?? 0
                        , model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());

            if (salaries == null)
                return false;

            var grid = new List<PensionFundReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new PensionFundReportGridRow()
                {
                    EmployeeName = salary.Employee?.GetFullName(),
                    BasicSalary = salary.BasicSalary,
                    DateFrom = model.DateFrom,
                    DateTo = model.DateTo,
                    Month = salary.MonthDate.Year + "-" + salary.MonthDate.Month,
                    ExtraGeneralValue = salary.ExtraGeneralValue + salary.ExtraValue,
                    //Reward = ,
                    SecurityNumber = salary.Employee?.SalaryInfo?.SecurityNumber,
                    Total = salary.BasicSalary + salary.ExtraGeneralValue + salary.ExtraValue
                };
                grid.Add(row);
            }

            model.PensionFundReportGrid = grid;

            return true;
        }

        public bool Search(SalarySettlementReportModel model)
        {
            //if (!ModelState.IsValid(model))
            //    return false;

            var employeeReportDto = new EmployeeReportDto()
            {

                //DateOfAppointmentDecision=model.dateo


                JobNumberInt = model.JobNumber,

                BranchId = model.BankBranchId ?? 0,
                BankID = model.BankId ?? 0,
                DepartmentId = model.DepartmentId ?? 0,

                DivisionId = model.DivisionId ?? 0,


                UnitId = model.UnitId ?? 0
            };
            var employees = UnitOfWork.Salaries.GetEmployeeReport(employeeReportDto).ToList();

            if (employees == null)
                return false;

            var grid = new List<EmployeeReportGridRow>();


            foreach (var employee in employees)
            {
                grid.Add(new EmployeeReportGridRow()
                {
                    EmployeeName = employee?.GetFullName(),
                    BankBranchName = employee?.SalaryInfo?.BankBranch?.Name,
                    BankBranchId = employee?.SalaryInfo?.BankBranch?.BankBranchId ?? 0,
                    BondNumber = employee?.SalaryInfo?.BondNumber,
                    DateOfAppointmentDecision = employee?.JobInfo?.EmploymentValues?.DesignationResolutionDate.Value.Year + "-" + employee?.JobInfo?.EmploymentValues?.DesignationResolutionDate.Value.Month + "-" + employee?.JobInfo?.EmploymentValues?.DesignationResolutionDate.Value.Day,

                    BookFamilySourceNumber = employee?.BookFamilySourceNumber,
                    DegreeNote = employee?.JobInfo?.DegreeNote,
                    NationaltyMother = employee?.NationaltyMother,


                    FullName = employee?.GetFullName(),
                    DonorFoundation = employee?.Qualifications?.FirstOrDefault()?.NameDonorFoundation,
                    Qualification = employee?.Qualifications?.FirstOrDefault()?.QualificationType?.Name,
                    DateQualification = employee?.Qualifications?.FirstOrDefault()?.Date.Date,
                    Specialty = employee?.Qualifications?.FirstOrDefault()?.Specialty?.Name,
                    SecurityNumber = employee?.SalaryInfo?.SecurityNumber,
                    Notes = employee?.JobInfo?.Notes,
                    JobType = employee?.JobInfo?.JobType ?? 0,
                    Degree = employee?.JobInfo?.Degree ?? 0,
                    CenterName = employee?.JobInfo?.Center?.Name,
                    ClassificationOnWorkName = employee?.JobInfo?.ClassificationOnSearching?.Name,
                    ClassificationOnSearchingName = employee?.JobInfo?.ClassificationOnSearching?.Name,
                    JobNumber = employee?.JobInfo?. JobNumber.ToString() ?? "",
                    Phone = employee?.Phone,
                    NationalityName = employee?.Nationality?.Name,
                    Address = employee?.Address,
                    DegreeNow = employee?.JobInfo?.DegreeNow ?? 0,
                    VacationBalance = employee?.JobInfo?.VacationBalance ?? 0,
                    AdjectiveEmployeeName = employee?.JobInfo?.AdjectiveEmployee?.Name,
                    AdjectiveEmployeeTypeName = employee?.JobInfo?.AdjectiveEmployee?.AdjectiveEmployeeType?.Name,
                    AdjectiveMilitary = employee?.MilitaryData?.AdjectiveMilitary ?? 0,
                    BirthDate = employee?.BirthDate?.FormatToString(),
                    BirthPlace = employee?.BirthPlace,
                    BloodType = employee?.BloodType ?? 0,
                    BookletCivilRegistry = employee?.Booklet?.CivilRegistry,
                    BookletFamilyNumber = employee?.Booklet?.FamilyNumber,
                    BookletIssueDate = employee?.Booklet?.IssueDate?.FormatToString(),
                    BookletIssuePlace = employee?.Booklet?.IssuePlace,
                    BookletNumber = employee?.Booklet?.Number,
                    BookletRegistrationNumber = employee?.Booklet?.RegistrationNumber,
                    Bouns = employee?.JobInfo?.Bouns ?? 0,
                    BranchName = employee?.Place?.Branch?.Name,
                    ChildernCount = employee?.ChildernCount ?? 0,
                    College = employee?.MilitaryData?.College,
                    ContactInfoAddress = employee?.ContactInfo?.Address,
                    ContactInfoNearKindr = employee?.ContactInfo?.NearKindr,
                    ContactInfoNearPoint = employee?.ContactInfo?.NearPoint,
                    ContactInfoNote = employee?.ContactInfo?.Note,
                    ContactInfoPhone = employee?.ContactInfo?.Phone,
                    ContactInfoRelativeRelation = employee?.ContactInfo?.RelativeRelation,
                    ContactInfoWorkAddress = employee?.ContactInfo?.WorkAddress,
                    CurrentSituationName = employee?.JobInfo?.CurrentSituation?.Name,
                    DateBouns = employee?.JobInfo?.DateBouns?.FormatToString(),
                    DateDegreeNow = employee?.JobInfo?.DateDegreeNow?.FormatToString(),
                    DateMeritBouns = employee?.JobInfo?.DateMeritBouns?.FormatToString(),
                    DateMeritDegreeNow = employee?.JobInfo?.DateMeritDegreeNow?.FormatToString(),
                    //DegreeLastResolutionNumber = employee?.JobInfo??.DegreeLastResolutionNumber ?? 0,
                    DepartmentName = employee?.JobInfo?.Department?.Name,
                    DirectlyDate = employee?.JobInfo?.DirectlyDate?.FormatToString(),
                    DivisionName = employee?.JobInfo?.Division?.Name,
                    Email = employee?.JobInfo?.Unit?.Division?.Department?.Name,
                    EnglishFatherName = employee?.EnglishFatherName,
                    EnglishFirstName = employee?.EnglishFirstName,
                    EnglishGrandfatherName = employee?.EnglishGrandfatherName,
                    EnglishLastName = employee?.EnglishLastName,
                    FatherName = employee?.FatherName,
                    FirstName = employee?.FirstName,
                    Gender = employee?.Gender ?? 0,
                    //  QualificationTypeId=employee.Qualifications.Select(s=>s.QualificationType.Name).First(),
                    GrandfatherName = employee?.GrandfatherName,
                    GranduationDate = employee?.MilitaryData?.GranduationDate?.FormatToString(),
                    IdentificationCardIssueDate = employee?.IdentificationCard?.IssueDate?.FormatToString(),
                    IdentificationCardIssuePlace = employee?.IdentificationCard?.IssuePlace,
                    IdentificationCardNumber = employee?.IdentificationCard?.Number,
                    JobName = employee?.JobInfo?.Job?.Name,
                    JobInfoNotes = employee?.JobInfo?.Notes,
                    JobNumberApproved = employee?.JobInfo?.JobNumberApproved ?? 0,
                    LastName = employee?.LastName,
                    LibyanOrForeigner = employee?.LibyanOrForeigner ?? 0,
                    MilitaryNumber = employee?.MilitaryData?.MilitaryNumber,
                    MotherName = employee?.MotherName,
                    MotherUnit = employee?.MilitaryData?.MotherUnit,
                    NationalNumber = employee?.NationalNumber,
                    PassportAutoNumber = employee?.Passport?.AutoNumber,
                    PassportIssueDate = employee?.Passport?.IssueDate?.FormatToString(),
                    PassportIssuePlace = employee?.Passport?.IssuePlace,
                    PassportNumber = employee?.Passport?.Number,
                    PlaceName = employee?.Place?.Name,
                    Rank = employee?.MilitaryData?.Rank,
                    Religion = employee?.Religion ?? 0,
                    SocialStatus = employee?.SocialStatus ?? 0,
                    StaffingName = employee?.JobInfo?.Staffing?.Name,
                    StaffingTypeName = employee?.JobInfo?.Staffing?.StaffingType?.Name,
                    Subunit = employee?.MilitaryData?.Subunit,
                    UnitName = employee?.JobInfo?.Unit?.Name,

                });
            }

            model.Grid = grid;
            return true;
        }
        public bool SearchByDate(SalarySettlementReportModel model)
        {
            var employeeReportDto = new EmployeeReportDto()
            {
                ISadvanse = model.ISadvanse,
                ISsubsended = model.IsSubsended,
                IsEndJob = model.IsEndJob,
                Islegal = model.IsLegal,
                JobNumberInt = model.EmployeeId ?? 0,
                BranchId = model.BankBranchId ?? 0,
                BankID = model.BankId ?? 0,
                DepartmentId = model.DepartmentId ?? 0,
                DivisionId = model.DivisionId ?? 0,
                Year = model.Year ?? 0,
                Month = model.Month ?? 0,
                UnitId = model.UnitId ?? 0,
            };

            var employees = UnitOfWork.Salaries.GetEmployeeReportDate(employeeReportDto).ToList();
            if (employees == null)
                return false;
            var GetSalary = UnitOfWork.Salaries.GetSalaryByMonth(model.Year ?? 0, model.Month ?? 0);

            var banks = UnitOfWork.BankBranches.GetAll().ToList();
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
            //***************************************************************

            var advancePaymentGrid = new HashSet<SalaryAdvancePymentListItem>();
            if (model.ISadvanse == 1)//تقرير السلف
            {

                var GetAdvanse = model.AdvanseNameID > 0 ? UnitOfWork.AdvancePayments.GetAll().Where(s => s.PremiumId == model.AdvanseNameID).ToGrid() : UnitOfWork.AdvancePayments.GetAll().ToGrid();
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
                        grid.Add(new EmployeeReportGridRow()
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
            else if (model.ISadvanse == 2)
            {
                foreach (var employee in employees)
                {
                    foreach (var salary in GetSalary?.Where(s => s.EmployeeId == employee.EmployeeId))
                    {
                        var Employeepremiums = model.PremiumNameID > 0 ? UnitOfWork.Salaries.GetNotTemEmployeePremiumBy(employee.EmployeeId).Where(p => p.PremiumId == model.PremiumNameID)
                            : UnitOfWork.Salaries.GetNotTemEmployeePremiumBy(employee.EmployeeId);
                        var salaryPremium = model.PremiumNameID > 0 ? UnitOfWork.Salaries.GetTemSalaryPremiumBy(salary.SalaryId).Where(s => s.PremiumId == model.PremiumNameID)
                            : UnitOfWork.Salaries.GetTemSalaryPremiumBy(salary.SalaryId);

                        foreach (var row in Employeepremiums?.Where(p => p.Value > 0))
                        {

                            grid.Add(new EmployeeReportGridRow()
                            {
                                PremiumumName = row.Premium?.Name,
                                EmployeeName = employee.GetFullName(),
                                JobNumber = employee.JobInfo?.JobNumber.ToString() ?? "",
                                Value = row.Value,
                                InstallmentValue = row.Value,
                                //Date = row2.DeductionDate,

                                Rest = 0,// row2.AllValue - row2.Value + advancePayments.Salaries.Sum(s => s.AdvancePremiumInside)
                                financialnumberMinistry = employee.JobInfo.JobNumber.ToString(),
                            });
                        }
                        foreach (var row in salaryPremium?.Where(p => p.Value > 0))
                        {

                            grid.Add(new EmployeeReportGridRow()
                            {
                                PremiumumName = row.Premium?.Name,
                                EmployeeName = employee.GetFullName(),
                                JobNumber = employee.JobInfo?.JobNumber.ToString() ?? "",
                                Value = row.Value,
                                InstallmentValue = row.Value,
                                //Date = row2.DeductionDate,

                                Rest = 0,// row2.AllValue - row2.Value + advancePayments.Salaries.Sum(s => s.AdvancePremiumInside)
                                financialnumberMinistry = employee.SalaryInfo?.FinancialNumber,
                            });
                        }
                    }
                }

                model.Grid = grid;

                return true;

            }
            var resultSalary = GetSalary?.Where(p => employees.Any(p2 => p2.EmployeeId == p.EmployeeId)).ToList();


            if (model.IsLegal == 1 && model.IsEndJob != 1)
            {
                var Employeepremiums = UnitOfWork.Salaries.GettAllSalaryPremmium();//////////

                var result = resultSalary?.Where(p => Employeepremiums.Any(p2 => p2.SalaryId == p.SalaryId)).ToList();
                GetSalary = resultSalary?.Where(p => result.Any(p2 => p2.SalaryId == p.SalaryId)).ToList();

                employees = employees?.Where(p => result.Any(p2 => p2.EmployeeId == p.EmployeeId)).ToList();

            }
            if (model.IsEndJob == 1 && model.IsLegal != 1)
            {
                var GetSalaryBydate = UnitOfWork.Salaries.GetSalaryByDateEndJob(model.DateFrom2, model.DateTo2);//////////

                var result = resultSalary?.Where(p => GetSalaryBydate.Any(p2 => p2.SalaryId == p.SalaryId)).ToList();
                GetSalary = resultSalary?.Where(p => result.Any(p2 => p2.SalaryId == p.SalaryId)).ToList();

                employees = employees?.Where(p => GetSalaryBydate.Any(p2 => p2.EmployeeId == p.EmployeeId)).ToList();
                GetSalary = GetSalaryBydate;
            }
            else
            {
                GetSalary.ToList().Clear();
                GetSalary = resultSalary.ToList();

            }

            decimal _Clamp = 0; // الهيئات القضائية
            var NameSolidrty = "خصم التضامن";
            var NameJihad = "خصم الجهاد";
            var NameShara = "خصم الضمان";

            foreach (var employee in employees)
            {
                //*************************************
                decimal? TotalOtherBonuses = 0;
                decimal? TotalOtherAdvance = 0;
                decimal? TotalOtherDiscounts = 0;
                //*************************************
                foreach (var salary in GetSalary?.Where(s => s.EmployeeId == employee.EmployeeId))
                {
                    if (salary.BasicSalary != 0)
                    {
                        //
                        if (salary.IsSuspended == false)
                        {
                            var GetSubsended = UnitOfWork.HistorySubsended.GetAll().Where(s => s.ISSubsended == false && s.IsClose == true && s.EmployeeId == employee.EmployeeId && s.MonthDate == salary.MonthDate.ToString()).ToList();

                            var Messgae = "";
                            var datesupsended = "";
                            bool issubeded = false;

                            foreach (var row2 in GetSubsended)
                            {
                                issubeded = true;
                                Messgae = row2.iSCloseMessage;
                                NetSalarySum.Add(row2.NetSalray);
                                //Absence.Add(row2.Absence);
                                SolidarityFundBondNumber.Add(row2.SolidarityFundBond);
                                Jihad.Add(row2.jihad);
                                //AbsenceDay.Add(row2.AbsenceDays);
                                //SocialSecurityFundBondNumber.Add(row2.SocialSecurityFundBondNumber);
                                subject.Add(row2.subject);
                            }


                            //else
                            //{

                            //    NetSalarySum.Add(salary.NetSalary(Settings));
                            //}
                            var SumNet = NetSalarySum.Sum();
                            var SumJihad = Jihad.Sum();
                            var SumabAbsensesDay = AbsenceDay.Sum();
                            var SumAbsence = Absence.Sum();
                            var SumEmployeShara = NetSalarySum.Sum();
                            var SumSeciurety = SocialSecurityFundBondNumber.Sum();
                            var SumSolidrty = SolidarityFundBondNumber.Sum();

                            //***************************************************************
                            if (model.SalarySettlement == SalarySettlement.Summary)
                            {

                                PremiumSettingReportList = Settings.PremiumAllListItem.ToDeserializedObject<List<PremiumAllListItem>>();
                                var PremiumCheckList = PremiumSettingReportList; //model.PremiumCheckListItem.Where(p => p.IsSelected == true);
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
                                var advancePayment = GetAdvancePayment(employee.AdvancePayments);//UnitOfWork.AdvancePayments.GetAll().Where(s => s.EmployeeId == employee.EmployeeId);
                                var employeePremium = UnitOfWork.Employees.GetTemEmployeePremiumBy(salary.EmployeeId, (new DateTime(model.Year ?? 0, model.Month ?? 0, 1))).ToListByDate();
                                var employeePremium2 = UnitOfWork.Employees.GetEmployeePremium().Where(e => e.EmployeeId == employee.EmployeeId);
                                var salaryPremium = UnitOfWork.Salaries.GetTemSalaryPremiumBy(salary.SalaryId);
                                foreach (var ep in employeePremium)//Premium--غير مؤقتة
                                {
                                    PremiumValuesForSummary.Add(new PremiumCheckListItem()
                                    {
                                        PremiumId = ep.PremiumId,
                                        EmployeeID = employee.EmployeeId,
                                        Value = ep.Value,
                                    });
                                }
                                foreach (var ep in advancePayment)//Premium--السلف
                                {
                                    PremiumValuesForSummary.Add(new PremiumCheckListItem()
                                    {
                                        PremiumId = ep.PremiumId,
                                        EmployeeID = employee.EmployeeId,
                                        Value = ep.InstallmentValue,
                                    });
                                }
                                foreach (var ep in salaryPremium)//Premium--مؤقتة
                                {
                                    PremiumValuesForSummary.Add(new PremiumCheckListItem()
                                    {
                                        PremiumId = ep.PremiumId,
                                        EmployeeID = employee.EmployeeId,
                                        Value = ep.Value,
                                    });
                                }

                                foreach (var premiumChecks in PremiumCheckList.Where(p => p.DiscountOrBoun == DiscountOrBoun.Boun))
                                {

                                    PremiumValue = PremiumValuesForSummary?.Where(s => s?.PremiumId == premiumChecks.PremiumId).Sum(s => s.Value) ?? 0;
                                    //PremiumValue2 = advancePayment?.Where(a => a.PremiumId == premiumChecks.PremiumId).Sum(a => a.InstallmentValue) ?? 0; //salary?.EmployeePremium?.Where(s => s?.AdvancePayment.PremiumId == premiumChecks.PremiumId).Sum(s => s.AdvancePayment.InstallmentValue) ?? 0;
                                    //PremiumValue3= salaryPremium?.Where(a => a.PremiumId == premiumChecks.PremiumId).Sum(a => a.Value) ?? 0; //salary?.EmployeePremium?.Where(s => s?.AdvancePayment.PremiumId == premiumChecks.PremiumId).Sum(s => s.AdvancePayment.InstallmentValue) ?? 0;

                                    PremiumCheckListValues.Add(new PremiumCheckListItem()
                                    {
                                        Name = premiumChecks.Name,
                                        PremiumId = premiumChecks.PremiumId,
                                        EmployeeID = employee.EmployeeId,
                                        IsSelected = premiumChecks?.IsSelected ?? false
                                    });
                                    if (PremiumValuesForSummary.Any(s => s?.PremiumId == premiumChecks.PremiumId))
                                        premiumCheckBounList.Add(new PremiumAllListItem()
                                        {
                                            EmployeeID = employee.EmployeeId,
                                            PremiumId = premiumChecks.PremiumId,
                                            Value = PremiumValue ?? 0,
                                            Name = premiumChecks.Name,
                                            DiscountOrBoun = premiumChecks.DiscountOrBoun,
                                        });
                                }
                                foreach (var premiumChecks in PremiumCheckList.Where(p => p.DiscountOrBoun == DiscountOrBoun.Discount || p.ISAdvancePremmium == ISAdvancePremmium.ISAdvance))
                                {

                                    PremiumValue = PremiumValuesForSummary?.Where(s => s?.PremiumId == premiumChecks.PremiumId).Sum(s => s.Value) ?? 0;
                                    //PremiumValue2 = advancePayment?.Where(a => a.PremiumId == premiumChecks.PremiumId).Sum(a => a.InstallmentValue) ?? 0; //salary?.EmployeePremium?.Where(s => s?.AdvancePayment.PremiumId == premiumChecks.PremiumId).Sum(s => s.AdvancePayment.InstallmentValue) ?? 0;
                                    //PremiumValue3 = salaryPremium?.Where(a => a.PremiumId == premiumChecks.PremiumId).Sum(a => a.Value) ?? 0; //salary?.EmployeePremium?.Where(s => s?.AdvancePayment.PremiumId == premiumChecks.PremiumId).Sum(s => s.AdvancePayment.InstallmentValue) ?? 0;

                                    PremiumCheckListValues.Add(new PremiumCheckListItem()
                                    {
                                        Name = premiumChecks.Name,
                                        PremiumId = premiumChecks.PremiumId,
                                        EmployeeID = employee.EmployeeId,
                                        IsSelected = premiumChecks?.IsSelected ?? false
                                    });
                                    if (PremiumValuesForSummary.Any(s => s?.PremiumId == premiumChecks.PremiumId))
                                        premiumCheckDiscountList.Add(new PremiumAllListItem()
                                        {
                                            EmployeeID = employee.EmployeeId,
                                            PremiumId = premiumChecks.PremiumId,
                                            Value = PremiumValue ?? 0,
                                            Name = premiumChecks.Name,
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
                            }
                            else if (model.SalarySettlement == SalarySettlement.SalaryForm)
                            {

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
                                var advancePayment = GetAdvancePayment(employee.AdvancePayments);// UnitOfWork.AdvancePayments.GetAll().Where(s => s.EmployeeId == employee.EmployeeId);
                                var employeePremium = UnitOfWork.Employees.GetTemEmployeePremiumBy(salary.EmployeeId, (new DateTime(model.Year ?? 0, model.Month ?? 0, 1))).ToListByDate();
                                var salaryPremium = UnitOfWork.Salaries.GetTemSalaryPremiumBy(salary.SalaryId);
                                foreach (var ep in employeePremium)//Premium--غير مؤقتة
                                {
                                    PremiumValuesForSummary.Add(new PremiumCheckListItem()
                                    {
                                        PremiumId = ep.PremiumId,
                                        EmployeeID = employee.EmployeeId,
                                        Value = ep.Value,
                                    });
                                }
                                foreach (var ep in advancePayment)//Premium--السلف
                                {
                                    PremiumValuesForSummary.Add(new PremiumCheckListItem()
                                    {
                                        PremiumId = ep.PremiumId,
                                        EmployeeID = employee.EmployeeId,
                                        Value = ep.InstallmentValue,
                                    });
                                }
                                foreach (var ep in salaryPremium)//Premium--مؤقتة
                                {
                                    PremiumValuesForSummary.Add(new PremiumCheckListItem()
                                    {
                                        PremiumId = ep.PremiumId,
                                        EmployeeID = employee.EmployeeId,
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
                                        EmployeeID = employee.EmployeeId,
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
                            }
                            else if (model.SalarySettlement == SalarySettlement.SalaryCertificate)
                            {
                                var PremiumCheckList = UnitOfWork.Premiums.GetAll();// model.PremiumCheckListItem.Where(p => p.IsSelected == true);
                                decimal? PremiumValue = 0;
                                foreach (var ep in PremiumCheckList)//Premium--غير مؤقتة
                                {
                                    PremiumCheckListSalaryCertificate.Add(new PremiumCheckListItem()
                                    {
                                        PremiumId = ep.PremiumId,
                                        Name = ep.Name,
                                        DiscountOrBoun = ep.DiscountOrBoun,
                                        ISAdvancePremmium = ep.ISAdvancePremmium,
                                    });
                                }
                                var PremiumValuesForSummary = new List<PremiumCheckListItem>();
                                var advancePayment = GetAdvancePayment(employee.AdvancePayments);//UnitOfWork.AdvancePayments.GetAll().Where(s => s.EmployeeId == employee.EmployeeId);
                                var employeePremium = UnitOfWork.Employees.GetTemEmployeePremiumBy(salary.EmployeeId, (new DateTime(model.Year ?? 0, model.Month ?? 0, 1))).ToListByDate();
                                var salaryPremium = UnitOfWork.Salaries.GetTemSalaryPremiumBy(salary.SalaryId);
                                foreach (var ep in employeePremium)//Premium--غير مؤقتة
                                {
                                    PremiumValuesForSummary.Add(new PremiumCheckListItem()
                                    {
                                        PremiumId = ep.PremiumId,
                                        EmployeeID = employee.EmployeeId,
                                        Value = ep.Value,
                                    });
                                }
                                foreach (var ep in advancePayment)//Premium--السلف
                                {
                                    PremiumValuesForSummary.Add(new PremiumCheckListItem()
                                    {
                                        PremiumId = ep.PremiumId,
                                        EmployeeID = employee.EmployeeId,
                                        Value = ep.InstallmentValue,
                                    });
                                }
                                foreach (var ep in salaryPremium)//Premium--مؤقتة
                                {
                                    PremiumValuesForSummary.Add(new PremiumCheckListItem()
                                    {
                                        PremiumId = ep.PremiumId,
                                        EmployeeID = employee.EmployeeId,
                                        Value = ep.Value,
                                    });
                                }

                                foreach (var premiumChecks in PremiumCheckList.Where(p => p.DiscountOrBoun == DiscountOrBoun.Boun))
                                {

                                    PremiumValue = PremiumValuesForSummary?.Where(s => s?.PremiumId == premiumChecks.PremiumId).Sum(s => s.Value) ?? 0;

                                    if (PremiumValuesForSummary.Any(s => s?.PremiumId == premiumChecks.PremiumId))
                                        premiumCheckBounList.Add(new PremiumAllListItem()
                                        {
                                            EmployeeID = employee.EmployeeId,
                                            PremiumId = premiumChecks.PremiumId,
                                            Value = PremiumValue ?? 0,
                                            Name = premiumChecks.Name,
                                        });
                                }
                                foreach (var premiumChecks in PremiumCheckList.Where(p => p.DiscountOrBoun == DiscountOrBoun.Discount || p.ISAdvancePremmium == ISAdvancePremmium.ISAdvance))
                                {

                                    PremiumValue = PremiumValuesForSummary?.Where(s => s?.PremiumId == premiumChecks.PremiumId).Sum(s => s.Value) ?? 0;
                                    if (PremiumValuesForSummary.Any(s => s?.PremiumId == premiumChecks.PremiumId))
                                        premiumCheckDiscountList.Add(new PremiumAllListItem()
                                        {
                                            EmployeeID = employee.EmployeeId,
                                            PremiumId = premiumChecks.PremiumId,
                                            Value = PremiumValue ?? 0,
                                            Name = premiumChecks.Name,
                                        });
                                }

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

                                BankName = employee?.SalaryInfo?.BankBranch?.Bank?.Name,
                                //العلاوة
                                Boun = salary?.Employee?.JobInfo?.Bouns ?? 0,
                                //تاريخ المرتب
                                DateSalary = salary?.MonthDate.Month + "-" + salary.MonthDate.Year,

                                //  CostCenterName=employee?.
                                //اسم الموظف
                                Name = employee?.GetFullName(),
                                //صندوق التضامن 
                                SolidarityFund = salary?.IsSubsendedSalary == false ? salary?.SolidarityFund(Settings) + SumSolidrty ?? 0 : SumSolidrty,

                                //المرتب الاساس
                                BasicSalary = EmpSal?.BasicSalary ?? 0,
                                //هيئة قضائية
                                //Clamp = salary?.Employee.(Settings) ?? 0,
                                //قيمة الغياب
                                Absence = salary?.IsSubsendedSalary == false ? salary?.Absence() + SumAbsence ?? 0 : SumAbsence,
                                //حصة الشركة من الضمان
                                CompanyShare = EmpSal?.CompanyShare ?? 0,
                                //حصة الخزانة
                                SafeShare = salary?.SafeShare(Settings) ?? 0,
                                //حصة الموظف من الضظمان
                                EmployeeShare = salary?.IsSubsendedSalary == false ? salary?.EmployeeShare(Settings) + SumSeciurety ?? 0 : SumSeciurety,
                                //الاعفاء الضريبي 
                                ExemptionTax = salary?.ExemptionTax(Settings) ?? 0,
                                //عمل اضافي
                                ExtraWork = 0,
                                //اضافي ممتاز
                                ExtraWorkVacation = 0,
                                //ضريبة الدخل
                                IncomeTax = salary?.IncomeTax(Settings) ?? 0,
                                //ضريبة الجهاد
                                JihadTax = salary?.IsSubsendedSalary == false ? salary?.JihadTax(Settings) + SumJihad ?? 0 : SumJihad,
                                //صافي المرتب
                                NetSalary = salary?.NetSalary(Settings) ?? 0,
                                //إجمالي الخصميات
                                Discound = salary?.TotalDiscount(Settings) ?? 0,
                                // إجمالي العلاوات
                                AllBouns = (salary?.AllBouns(Settings) ?? 0),
                                //PrepaidSalaryAndAdvancePremium = row.PrepaidSalaryAndAdvancePremium,
                                //الاجزاءت
                                Sanction = salary?.SanctionDiscount() ?? 0,
                                //ضريبة اجازة مرضية
                                SickVacation = salary?.SickVacation(Settings) ?? 0,
                                //ضريبة الدمغة
                                StampTax = salary?.StampTax(Settings) ?? 0,
                                //المرتب الخاضع للضرائب
                                SubjectSalary = salary?.Subject(Settings) ?? 0,
                                //اجمالي المرتب
                                TotalSalary = EmpSal?.TotalSalary ?? 0,
                                //بدون مرتب
                                WithoutPay = salary?.WithoutPay ?? 0,
                                //سلفة داخلية
                                AdvancePremiumInside = salary?.AdvancePremiumInside ?? 0,
                                //سلفة خارجية
                                AdvancePremiumOutside = salary?.AdvancePremiumOutside ?? 0,
                                AccumulatedValue = salary?.AccumulatedValue ?? 0,
                                RewindValue = salary?.RewindValue ?? 0,
                                GroupLife = salary?.Grouplife(Settings) ?? 0,
                                //النفقة الشرعية
                                FinalSalaryLegal = salary?.SalaryPremiums?.Where(s => s.PremiumId == 1).FirstOrDefault()?.Value ?? 0,
                                //المرتب المحول للمصرف
                                FinalySalary = salary?.IsSubsendedSalary == false ? salary?.FinalSalary(Settings) + SumNet ?? 0 : SumNet,


                                FinalSalaryCertified = salary?.FinalSalary(Settings) ?? 0,

                                EmployeeName = employee?.GetFullName(),
                                FullName = employee?.GetFullName(),
                                BankBranchName = employee?.SalaryInfo?.BankBranch?.Name,
                                BankBranchId = employee?.SalaryInfo?.BankBranchId ?? 0,
                                //رقم الحساب
                                BondNumber = employee?.SalaryInfo?.BondNumber,

                                DateOfAppointmentDecision = employee?.JobInfo?.EmploymentValues?.DesignationResolutionDate.Value.Year + "-" + employee?.JobInfo?.EmploymentValues?.DesignationResolutionDate.Value.Month + "-" + employee?.JobInfo?.EmploymentValues?.DesignationResolutionDate.Value.Day,

                                BookFamilySourceNumber = employee?.BookFamilySourceNumber,
                                DegreeNote = employee?.JobInfo?.DegreeNote,
                                NationaltyMother = employee?.NationaltyMother,



                                DonorFoundation = employee?.Qualifications?.FirstOrDefault()?.NameDonorFoundation,
                                Qualification = employee?.Qualifications?.FirstOrDefault()?.QualificationType?.Name,
                                DateQualification = employee?.Qualifications?.FirstOrDefault()?.Date.Date,
                                Specialty = employee?.Qualifications?.FirstOrDefault()?.Specialty?.Name,
                                //الرقم الضماني
                                SecurityNumber = employee?.SalaryInfo?.SecurityNumber,
                                Notes = employee?.JobInfo?.Notes,
                                JobType = employee?.JobInfo?.JobType ?? 0,
                                Degree = employee?.JobInfo?.DegreeNow ?? 0,
                                CenterName = employee?.JobInfo?.Center?.Name,
                                ClassificationOnWorkName = employee?.JobInfo?.ClassificationOnSearching?.Name,
                                ClassificationOnSearchingName = employee?.JobInfo?.ClassificationOnSearching?.Name,
                                JobNumber = employee?.JobInfo?. JobNumber.ToString() ?? "",
                                Phone = employee?.Phone,
                                NationalityName = employee?.Nationality?.Name,
                                Address = employee?.Address,
                                DegreeNow = employee?.JobInfo?.DegreeNow ?? 0,
                                VacationBalance = employee?.JobInfo?.VacationBalance ?? 0,
                                AdjectiveEmployeeName = employee?.JobInfo?.AdjectiveEmployee?.Name,
                                AdjectiveEmployeeTypeName = employee?.JobInfo?.AdjectiveEmployee?.AdjectiveEmployeeType?.Name,
                                AdjectiveMilitary = employee?.MilitaryData?.AdjectiveMilitary ?? 0,
                                BirthDate = employee?.BirthDate?.FormatToString(),
                                BirthPlace = employee?.BirthPlace,
                                BloodType = employee?.BloodType ?? 0,
                                BookletCivilRegistry = employee?.Booklet?.CivilRegistry,
                                BookletFamilyNumber = employee?.Booklet?.FamilyNumber,
                                BookletIssueDate = employee?.Booklet?.IssueDate?.FormatToString(),
                                BookletIssuePlace = employee?.Booklet?.IssuePlace,
                                BookletNumber = employee?.Booklet?.Number,
                                BookletRegistrationNumber = employee?.Booklet?.RegistrationNumber,
                                Bouns = employee?.JobInfo?.Bouns ?? 0,
                                BranchName = employee?.Place?.Branch?.Name,
                                ChildernCount = employee?.ChildernCount ?? 0,
                                College = employee?.MilitaryData?.College,
                                ContactInfoAddress = employee?.ContactInfo?.Address,
                                ContactInfoNearKindr = employee?.ContactInfo?.NearKindr,
                                ContactInfoNearPoint = employee?.ContactInfo?.NearPoint,
                                ContactInfoNote = employee?.ContactInfo?.Note,
                                ContactInfoPhone = employee?.ContactInfo?.Phone,
                                ContactInfoRelativeRelation = employee?.ContactInfo?.RelativeRelation,
                                ContactInfoWorkAddress = employee?.ContactInfo?.WorkAddress,
                                CurrentSituationName = employee?.JobInfo?.CurrentSituation?.Name,
                                DateBouns = employee?.JobInfo?.DateBouns?.FormatToString(),
                                DateDegreeNow = employee?.JobInfo?.DateDegreeNow?.FormatToString(),
                                DateMeritBouns = employee?.JobInfo?.DateMeritBouns?.FormatToString(),
                                DateMeritDegreeNow = employee?.JobInfo?.DateMeritDegreeNow?.FormatToString(),
                                //DegreeLastResolutionNumber = employee?.JobInfo??.DegreeLastResolutionNumber ?? 0,
                                DepartmentName = employee?.JobInfo?.Department?.Name,
                                DirectlyDate = employee?.JobInfo?.DirectlyDate?.FormatToString(),
                                DivisionName = employee?.JobInfo?.Division?.Name,
                                Email = employee?.JobInfo?.Unit?.Division?.Department?.Name,
                                EnglishFatherName = employee?.EnglishFatherName,
                                EnglishFirstName = employee?.EnglishFirstName,
                                EnglishGrandfatherName = employee?.EnglishGrandfatherName,
                                EnglishLastName = employee?.EnglishLastName,
                                FatherName = employee?.FatherName,
                                FirstName = employee?.FirstName,
                                Gender = employee?.Gender ?? 0,
                                //  QualificationTypeId=employee.Qualifications.Select(s=>s.QualificationType.Name).First(),
                                GrandfatherName = employee?.GrandfatherName,
                                GranduationDate = employee?.MilitaryData?.GranduationDate?.FormatToString(),
                                IdentificationCardIssueDate = employee?.IdentificationCard?.IssueDate?.FormatToString(),
                                IdentificationCardIssuePlace = employee?.IdentificationCard?.IssuePlace,
                                IdentificationCardNumber = employee?.IdentificationCard?.Number,
                                JobName = employee?.JobInfo?.Job?.Name,
                                JobInfoNotes = employee?.JobInfo?.Notes,
                                JobNumberApproved = employee?.JobInfo?.JobNumberApproved ?? 0,
                                LastName = employee?.LastName,
                                LibyanOrForeigner = employee?.LibyanOrForeigner ?? 0,
                                MilitaryNumber = employee?.MilitaryData?.MilitaryNumber,
                                MotherName = employee?.MotherName,
                                MotherUnit = employee?.MilitaryData?.MotherUnit,
                                NationalNumber = employee?.NationalNumber,
                                PassportAutoNumber = employee?.Passport?.AutoNumber,
                                PassportIssueDate = employee?.Passport?.IssueDate?.FormatToString(),
                                PassportIssuePlace = employee?.Passport?.IssuePlace,
                                PassportNumber = employee?.Passport?.Number,
                                PlaceName = employee?.Place?.Name,
                                Rank = employee?.MilitaryData?.Rank,
                                Religion = employee?.Religion ?? 0,
                                SocialStatus = employee?.SocialStatus ?? 0,
                                StaffingName = employee?.JobInfo?.Staffing?.Name,
                                StaffingTypeName = employee?.JobInfo?.Staffing?.StaffingType?.Name,
                                Subunit = employee?.MilitaryData?.Subunit,
                                UnitName = employee?.JobInfo?.Unit?.Name,
                                EmployeeID = employee?.EmployeeId.ToString(),
                                PremiumListReport = PremiumCheckListReport,
                                TotalOtherAdvance = TotalOtherAdvance ?? 0,
                                TotalOtherBonuses = TotalOtherBonuses ?? 0,
                                TotalOtherDiscounts = TotalOtherDiscounts ?? 0,
                                Alimony = employee?.SalaryInfo  ?.Alimony ??0,
                                CourtName =employee ?.SalaryInfo? .Court? .CourtName ??"",
                                TotalDiscounts = salary?.TotalDiscount(Settings) ?? 0,
                            });

                            if (employee.JobInfo?.SalayClassification == SalayClassification.Clamp)
                                _Clamp += salary?.TotalSalary(Settings) ?? 0;
                            NetSalarySum.Clear();
                            SumNet = 0;
                        }
                    }
                }
                model.EmployeeId = employee.EmployeeId;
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



                model.PremiumListReport = PremiumCheckListReport2;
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
            model.PremiumCheckListItem = model.SalarySettlement == SalarySettlement.SalaryCertificate ? PremiumCheckListSalaryCertificate : PremiumCheckListValues;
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
        //*****الخلاصة - جهاز البحوث
        public bool SearchByDateSummary(SalarySettlementReportModel model)
        {


            var employeeReportDto = new EmployeeReportDto()
            {
                ISadvanse = model.ISadvanse,
                ISsubsended = model.IsSubsended,
                IsEndJob = model.IsEndJob,
                Islegal = model.IsLegal,
                JobNumberInt = model.JobNumber,
                BranchId = model.BankBranchId ?? 0,
                BankID = model.BankId ?? 0,
                DepartmentId = model.DepartmentId ?? 0,
                DivisionId = model.DivisionId ?? 0,
                Year = model.Year ?? 0,
                Month = model.Month ?? 0,
                UnitId = model.UnitId ?? 0,
            };

            var employees = UnitOfWork.Salaries.GetEmployeeReportDate(employeeReportDto).ToList();
            if (employees == null)
                return false;
            var GetSalary = UnitOfWork.Salaries.GetSalaryByMonth(model.Year ?? 0, model.Month ?? 0);

            var grid = new List<EmployeeReportGridRow>();
            var datasources = new List<EmployeeReportGridRow>();
            var datasourcesClamp = new List<EmployeeReportGridRow>();
            var datasourcesPremium = new List<EmployeeReportGridRow>();
            var holiday = UnitOfWork.Holidays.GetAll().ToList();
            //***************************************************************
            var PremiumCheckListValues = new List<PremiumCheckListItem>();
            var employeePremiumList = new List<TemEmployeePremiumListItemEE>();
            var advancePremiumList = new List<TemEmployeePremiumListItemEE>();
            var PremiumSettingReportList = new List<PremiumAllListItem>();
            var PremiumSettingSalaryFormList = new List<PremiumAllSalaryFormListItem>();
            var PremiumCheckListSalaryCertificate = new List<PremiumCheckListItem>();
            var PremiumCheckListReport = new List<PremiumCheckListItemReport>();
            var PremiumCheckListReport2 = new List<PremiumCheckListItemReport>();
            //***************************************************************
            var premiumCheckBounList = new List<PremiumAllListItem>();
            var premiumCheckDiscountList = new List<PremiumAllListItem>();
            //***************************************************************
            var premiumCheckSalaryFormBounList = new List<PremiumAllSalaryFormListItem>();
            var premiumCheckSalaryFormDiscountList = new List<PremiumAllSalaryFormListItem>();
            //***************************************************************


            var resultSalary = GetSalary?.Where(p => employees.Any(p2 => p2.EmployeeId == p.EmployeeId)).ToList();


            if (model.IsLegal == 1 && model.IsEndJob != 1)
            {
                var Employeepremiums = UnitOfWork.Salaries.GettAllSalaryPremmium();//////////

                var result = resultSalary?.Where(p => Employeepremiums.Any(p2 => p2.SalaryId == p.SalaryId)).ToList();
                GetSalary = resultSalary?.Where(p => result.Any(p2 => p2.SalaryId == p.SalaryId)).ToList();

                employees = employees?.Where(p => result.Any(p2 => p2.EmployeeId == p.EmployeeId)).ToList();

            }
            if (model.IsEndJob == 1 && model.IsLegal != 1)
            {
                var GetSalaryBydate = UnitOfWork.Salaries.GetSalaryByDateEndJob(model.DateFrom2, model.DateTo2);//////////

                var result = resultSalary?.Where(p => GetSalaryBydate.Any(p2 => p2.SalaryId == p.SalaryId)).ToList();
                GetSalary = resultSalary?.Where(p => result.Any(p2 => p2.SalaryId == p.SalaryId)).ToList();

                employees = employees?.Where(p => GetSalaryBydate.Any(p2 => p2.EmployeeId == p.EmployeeId)).ToList();
                GetSalary = GetSalaryBydate;
            }
            else
            {
                GetSalary.ToList().Clear();
                GetSalary = resultSalary.ToList();

            }

            if (model.ISadvanse == 1)
            {
                var GetAdvanse = UnitOfWork.AdvancePayments.GetAll().Where(s => s.PremiumId == model.AdvanseNameID).ToGrid();
                foreach (var advancePayments in employees.Where(s => s.AdvancePayments.Count() != 0))
                {

                    foreach (var row2 in GetAdvanse.Where(s => s.EmployeeID == advancePayments.EmployeeId))
                    {
                        grid.Add(new EmployeeReportGridRow()
                        {
                            PremiumumName = row2.PremiumName,
                            EmployeeName = row2.EmployeeName,
                            JobNumber = advancePayments.JobInfo?.JobNumber.ToString(), ///////
                            Value = row2.AllValue,
                            InstallmentValue = row2.InstallmentValue,
                            Date = row2.DeductionDate,

                            Rest = row2.AllValue - row2.Value + advancePayments.Salaries.Sum(s => s.AdvancePremiumInside),
                            financialnumberMinistry = advancePayments.SalaryInfo?.FinancialNumber,
                        });
                    }

                }
                model.Grid = grid;

                return true;
            }
            else if (model.ISadvanse == 2)
            {
                foreach (var employee in employees)
                {
                    var Employeepremiums = UnitOfWork.Salaries.GetNotTemEmployeePremiumBy(employee.EmployeeId);

                    foreach (var row in Employeepremiums?.Where(p => p.PremiumId == model.PremiumNameID && p.Value > 0))
                    {

                        grid.Add(new EmployeeReportGridRow()
                        {
                            PremiumumName = row.Premium?.Name,
                            EmployeeName = row.Employee.GetFullName(),
                            JobNumber = employee.JobInfo?.JobNumber.ToString(), ///////
                            Value = row.Value,
                            InstallmentValue = row.Value,
                            Rest = 0,
                            financialnumberMinistry = employee.SalaryInfo?.FinancialNumber,
                        });
                    }

                }

                model.Grid = grid;

                return true;

            }
            //***************************************************
            decimal _Clamp = 0; // الهيئات القضائية
            var NameSolidrty = "خصم التضامن";
            var NameJihad = "خصم الجهاد";
            var NameShara = "خصم الضمان";
            //****************************************************
            decimal? TotalOtherBonuses = 0;
            decimal? TotalOtherAdvance = 0;
            decimal? TotalOtherDiscounts = 0;
            //*************************************
            GetSalary = GetSalary?.Where(e => employees.Any(e2 => e2.EmployeeId == e.EmployeeId));

            foreach (var salary in GetSalary)
            {

                if (salary.BasicSalary != 0)
                {
                    //
                    if (salary.IsSuspended == false)
                    {
                        var GetSubsended = UnitOfWork.HistorySubsended.GetAll().Where(s => s.ISSubsended == false && s.IsClose == true && s.MonthDate == salary.MonthDate.ToString()).ToList();

                        var Messgae = "";
                        var datesupsended = "";
                        bool issubeded = false;

                        foreach (var row2 in GetSubsended)
                        {
                            issubeded = true;
                            Messgae = row2.iSCloseMessage;
                            NetSalarySum.Add(row2.NetSalray);
                            //Absence.Add(row2.Absence);
                            SolidarityFundBondNumber.Add(row2.SolidarityFundBond);
                            Jihad.Add(row2.jihad);
                            //AbsenceDay.Add(row2.AbsenceDays);
                            //SocialSecurityFundBondNumber.Add(row2.SocialSecurityFundBondNumber);
                            subject.Add(row2.subject);
                        }


                        //else
                        //{

                        //    NetSalarySum.Add(salary.NetSalary(Settings));
                        //}
                        var SumNet = NetSalarySum.Sum();
                        var SumJihad = Jihad.Sum();
                        var SumabAbsensesDay = AbsenceDay.Sum();
                        var SumAbsence = Absence.Sum();
                        var SumEmployeShara = NetSalarySum.Sum();
                        var SumSeciurety = SocialSecurityFundBondNumber.Sum();
                        var SumSolidrty = SolidarityFundBondNumber.Sum();

                        //***************************************************************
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
                            EmpDiscount = salary?.EmpDiscount() ?? 0,
                            Advance = salary?.EmpAdvance() ?? 0,
                        };

                        EmpSal.CalculateSalary(Settings);

                        grid.Add(new EmployeeReportGridRow()
                        {

                            Isubsended = issubeded,
                            IsclodseMessage = Messgae,
                            DateSubsended = datesupsended,
                            dateSalary = salary?.MonthDate.Month + "/" + salary?.MonthDate.Year,
                            Boun = salary?.Employee?.JobInfo?.Bouns ?? 0,
                            AdvancePaymentInside = model.SalarySettlement == SalarySettlement.SalaryForm ? salary?.ValueAdvancePremiumIsNotTemporary() ?? 0 : salary?.AdvancePremiumInside ?? 0,
                            AdvancePaymentOutside = model.SalarySettlement == SalarySettlement.SalaryForm ? salary?.ValueAdvancePremiumIsTemporary() ?? 0 : salary?.AdvancePremiumInside ?? 0,
                            //تاريخ المرتب
                            DateSalary = salary?.MonthDate.Month + "-" + salary.MonthDate.Year,
                            //اسم الموظف
                            Name = salary?.Employee?.GetFullName(),
                            //صندوق التضامن 
                            SolidarityFund = EmpSal?.SolidarityFund??0,// salary?.IsSubsendedSalary == false ? EmpSal?.SolidarityFund + SumSolidrty ?? 0 : SumSolidrty,
                            //المرتب الاساس
                            BasicSalary = salary?.tadawel ?? 0,
                            ExtraValue = salary?.ExtraValue ?? 0,
                            ExtraGeneralValue = salary?.ExtraGeneralValue ?? 0,
                            //قيمة الغياب
                            Absence = salary?.IsSubsendedSalary == false ? EmpSal?.Absence + SumAbsence ?? 0 : SumAbsence,
                            //حصة الشركة من الضمان
                            CompanyShare = EmpSal?.CompanyShare ?? 0,
                            //حصة الخزانة
                            SafeShare = EmpSal?.SafeShare ?? 0,
                            //حصة الموظف من الضمان
                            EmployeeShare = EmpSal?.EmpShare??0,
                            //salary?.IsSubsendedSalary == false ? EmpSal?.EmpShare + SumSeciurety ?? 0 : SumSeciurety,
                            //الاعفاء الضريبي 
                            ExemptionTax = EmpSal?.ExemptionTax ?? 0,
                            //عمل اضافي
                            ExtraWork = EmpSal?.ExtraWork ?? 0,
                            //اضافي ممتاز
                            ExtraWorkVacation = EmpSal?.ExtraWorkVacation ?? 0,
                            //ضريبة الدخل
                            IncomeTax = EmpSal?.IncomeTax ?? 0,
                            //ضريبة الجهاد
                            JihadTax = salary?.IsSubsendedSalary == false ? EmpSal?.JihadTax + SumJihad ?? 0 : SumJihad,
                            //صافي المرتب
                            NetSalary = EmpSal?.NetSalary ?? 0,
                            //إجمالي الخصميات
                            Discound = EmpSal?.TotalDiscount ?? 0,
                            //الاجزاءت
                            Sanction = EmpSal?.SanctionDiscount ?? 0,
                            //ضريبة اجازة مرضية
                            SickVacation = EmpSal?.SickVacation ?? 0,
                            //ضريبة الدمغة
                            StampTax = EmpSal?.StampTax ?? 0,
                            //المرتب الخاضع للضرائب
                            SubjectSalary = EmpSal?.SubjectSalary ?? 0,
                            //اجمالي المرتب
                            TotalSalary = EmpSal?.TotalSalary ?? 0,
                            //بدون مرتب
                            WithoutPay = salary?.WithoutPay ?? 0,
                            //سلفة داخلية
                            AdvancePremiumInside = salary?.AdvancePremiumInside ?? 0,
                            //سلفة خارجية
                            AdvancePremiumOutside = salary?.AdvancePremiumOutside ?? 0,
                            AccumulatedValue = salary?.AccumulatedValue ?? 0,
                            RewindValue = salary?.RewindValue ?? 0,
                            GroupLife = EmpSal?.Grouplife ?? 0,
                            //النفقة الشرعية
                            FinalSalaryLegal = salary?.SalaryPremiums?.Where(s => s.PremiumId == 1).FirstOrDefault()?.Value ?? 0,
                            //المرتب المحول للمصرف
                            FinalySalary = salary?.IsSubsendedSalary == false ? EmpSal?.FinalSalary + SumNet ?? 0 : SumNet,
                            FinalSalaryCertified = EmpSal?.FinalSalary ?? 0,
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
                            JobNumber = salary?.Employee?.JobInfo?.JobNumber.ToString() ?? "",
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
                            DateDegreeNow = salary?.Employee?.JobInfo?.DateDegreeNow?.FormatToString() ?? "",
                            DateMeritBouns = salary?.Employee?.JobInfo?.DateMeritBouns?.FormatToString(),
                            DateMeritDegreeNow = salary?.Employee?.JobInfo?.DateMeritDegreeNow?.FormatToString(),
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
                            RewardValue = salary?.RewardValue() ?? 0,
                            PremiumActive = salary?.PremiumActive ?? 0,
                            Alimony = salary?.SalaryInfo?.Alimony ?? 0,
                            Subsistence = salary?.Subsistence(Settings) ?? 0,
                            TotalOtherAdvance = TotalOtherAdvance ?? 0,
                            TotalOtherBonuses = TotalOtherBonuses ?? 0,
                            TotalOtherDiscounts = TotalOtherDiscounts ?? 0,
                            TotalDiscounts = EmpSal?.TotalDiscount ?? 0,
                        });

                        if (salary?.Employee?.JobInfo?.SalayClassification == SalayClassification.Clamp)
                            _Clamp += EmpSal?.SalaryWithExtra ?? 0;
                        NetSalarySum.Clear();
                        SumNet = 0;
                    }

                }
            }
            datasourcesClamp.Add(new EmployeeReportGridRow()
            {
                Clamp = _Clamp,
            });
            //***************************************************************
            if (model.SalarySettlement == SalarySettlement.Summary)
            {

                PremiumSettingReportList = Settings.PremiumAllListItem.ToDeserializedObject<List<PremiumAllListItem>>();
                var PremiumCheckList = PremiumSettingReportList; //model.PremiumCheckListItem.Where(p => p.IsSelected == true);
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
                var advancePayment = GetAdvancePaymentSummary(GetSalary?.SelectMany(s => s.AdvancePaymentDetails).ToList()).Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId));
                var employeePremium = UnitOfWork.Employees.GetTemEmployeePremiumBy((new DateTime(model.Year ?? 0, model.Month ?? 0, 1))).Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId));
                var salaryPremium = UnitOfWork.Salaries.GetTemSalaryPremium().Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId));

                PremiumValuesForSummary.AddRange(
                    employeePremium.Select(
                        ep => new PremiumCheckListItem()
                        {
                            EmployeeID = ep.EmployeeId,
                            PremiumId = ep.PremiumId,
                            Value = ep.Value,
                            DiscountOrBoun = ep.Premium.DiscountOrBoun,
                            ISAdvancePremmium = ep.Premium.ISAdvancePremmium,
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
                       })
                    );

                premiumCheckBounList.AddRange(
                           PremiumValuesForSummary
                           .Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId && s.DiscountOrBoun == DiscountOrBoun.Boun))
                           .Select(
                               ep => new PremiumAllListItem()
                               {
                                   EmployeeID = ep.EmployeeID,
                                   PremiumId = ep.PremiumId,
                                   Value = ep.Value,
                               })
                            );
                premiumCheckDiscountList.AddRange(
                          PremiumValuesForSummary
                          .Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId && (s.DiscountOrBoun == DiscountOrBoun.Discount || s.ISAdvancePremmium == ISAdvancePremmium.ISAdvance)))
                          .Select(
                              ep => new PremiumAllListItem()
                              {
                                  EmployeeID = ep.EmployeeID,
                                  PremiumId = ep.PremiumId,
                                  Value = ep.Value,
                              })
                           );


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
            }

            grid.AddRange(datasources);
            grid.AddRange(datasourcesPremium);
            grid.AddRange(datasourcesClamp);


            //**********************************علاوات غير خاضعة و غير مؤقتة**************************
            decimal? ListBonusesIsNotSubject = UnitOfWork.Employees.GetEmployeePremium().Where(d => d.Premium.IsSubject == IsSubject.IsNotSubject
                                            && d.Premium.DiscountOrBoun == DiscountOrBoun.Boun).ToTemList().ToList().Select(d => d.Value).Sum();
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
        //*****إستمارة المرتبات - جهاز البحوث
        public bool SearchByDateSalaryForm(SalarySettlementReportModel model)
        {


            var employeeReportDto = new EmployeeReportDto()
            {
                ISadvanse = model.ISadvanse,
                ISsubsended = model.IsSubsended,
                IsEndJob = model.IsEndJob,
                Islegal = model.IsLegal,
                JobNumberInt = model.EmployeeId ?? 0,
                BranchId = model.BankBranchId ?? 0,
                BankID = model.BankId ?? 0,
                DepartmentId = model.DepartmentId ?? 0,
                DivisionId = model.DivisionId ?? 0,
                Year = model.Year ?? 0,
                Month = model.Month ?? 0,
                UnitId = model.UnitId ?? 0,
            };

            var GetSalary = new List<Salary>();
            var employees = new List<Employee>();
            if (model.SalaryId > 0)
            {
                GetSalary = UnitOfWork.Salaries.GetAll().Where(s => s.SalaryId == model.SalaryId).ToList();
                employees = UnitOfWork.Salaries.GetEmployeeReportDate(employeeReportDto)
                    .Where(e => GetSalary.Any(e2 => e2.EmployeeId == e.EmployeeId)).ToList();
            }
            else
            {
                GetSalary = UnitOfWork.Salaries.GetSalaryByMonth(model.Year ?? 0, model.Month ?? 0).ToList();
                employees = UnitOfWork.Salaries.GetEmployeeReportDate(employeeReportDto).ToList();

            }
            var filter = UnitOfWork.Salaries.GetSalaryByMonth(model.Year ?? 0, model.Month ?? 0);
            if (filter.Select(p => p.IsImportExcel).FirstOrDefault() == true)
            {
                GetSalary = GetSalary.Where(s => (s.IsImportExcel == true) && (s.IsRealSalary == false) && (s.IsSuspended  == false)).ToList();
            }
            else
            {
                GetSalary = GetSalary.Where(s => (s.IsImportExcel == false) && (s.IsRealSalary == true) && (s.IsSuspended == false)).ToList();
            }
            var grid = new List<EmployeeReportGridRow>();
            var datasources = new List<EmployeeReportGridRow>();
            var datasourcesClamp = new List<EmployeeReportGridRow>();
            var datasourcesPremium = new List<EmployeeReportGridRow>();
            var holiday = UnitOfWork.Holidays.GetAll().ToList();
            //***************************************************************
            //var PremiumCheckListValues = new List<PremiumCheckListItem>();
            var employeePremiumList = new List<TemEmployeePremiumListItemEE>();
            var advancePremiumList = new List<TemEmployeePremiumListItemEE>();
            var PremiumCheckListReport2 = new List<PremiumCheckListItemReport>();
            var PremiumSettingReportList = new List<PremiumAllListItem>();
            var PremiumSettingSalaryFormList = new List<PremiumAllSalaryFormListItem>();
            var PremiumCheckListSalaryCertificate = new List<PremiumCheckListItem>();
            //***************************************************************
            var premiumCheckBounList = new List<PremiumAllListItem>();
            var premiumCheckDiscountList = new List<PremiumAllListItem>();
            //***************************************************************
            var premiumCheckSalaryFormBounList = new List<PremiumAllSalaryFormListItem>();
            var premiumCheckSalaryFormDiscountList = new List<PremiumAllSalaryFormListItem>();
            //***************************************************************



            var resultSalary = GetSalary?.Where(p => employees.Any(p2 => p2.EmployeeId == p.EmployeeId)).ToList();


            if (model.IsLegal == 1 && model.IsEndJob != 1)
            {
                var Employeepremiums = UnitOfWork.Salaries.GettAllSalaryPremmium();//////////

                var result = resultSalary?.Where(p => Employeepremiums.Any(p2 => p2.SalaryId == p.SalaryId)).ToList();
                GetSalary = resultSalary?.Where(p => result.Any(p2 => p2.SalaryId == p.SalaryId)).ToList();

                employees = employees?.Where(p => result.Any(p2 => p2.EmployeeId == p.EmployeeId)).ToList();

            }
            if (model.IsEndJob == 1 && model.IsLegal != 1)
            {
                var GetSalaryBydate = UnitOfWork.Salaries.GetSalaryByDateEndJob(model.DateFrom2, model.DateTo2).ToList();//////////

                var result = resultSalary?.Where(p => GetSalaryBydate.Any(p2 => p2.SalaryId == p.SalaryId)).ToList();
                GetSalary = resultSalary?.Where(p => result.Any(p2 => p2.SalaryId == p.SalaryId)).ToList();

                employees = employees?.Where(p => GetSalaryBydate.Any(p2 => p2.EmployeeId == p.EmployeeId)).ToList();
                GetSalary = GetSalaryBydate;
            }
            else
            {
                GetSalary.ToList().Clear();
                GetSalary = resultSalary.ToList();

            }

            //var salary2 = GetSalary.ToList();
            if (employees == null)
                return false;
            if (model.ISadvanse == 1)
            {
                var GetAdvanse = UnitOfWork.AdvancePayments.GetAll().Where(s => s.PremiumId == model.AdvanseNameID).ToGrid();
                foreach (var advancePayments in employees.Where(s => s.AdvancePayments.Count() != 0))
                {

                    foreach (var row2 in GetAdvanse.Where(s => s.EmployeeID == advancePayments.EmployeeId))
                    {
                        grid.Add(new EmployeeReportGridRow()
                        {
                            PremiumumName = row2.PremiumName,
                            EmployeeName = row2.EmployeeName,
                            JobNumber = advancePayments.JobInfo?.JobNumber.ToString(), ///////
                            Value = row2.AllValue,
                            InstallmentValue = row2.InstallmentValue,
                            Date = row2.DeductionDate,

                            Rest = row2.AllValue - row2.Value + advancePayments.Salaries.Sum(s => s.AdvancePremiumInside),
                            financialnumberMinistry = advancePayments.SalaryInfo?.FinancialNumber,
                        });
                    }

                }
                model.Grid = grid;

                return true;
            }
            else if (model.ISadvanse == 2)
            {
                foreach (var employee in employees)
                {
                    var Employeepremiums = UnitOfWork.Salaries.GetNotTemEmployeePremiumBy(employee.EmployeeId);

                    foreach (var row in Employeepremiums?.Where(p => p.PremiumId == model.PremiumNameID && p.Value > 0))
                    {

                        grid.Add(new EmployeeReportGridRow()
                        {
                            PremiumumName = row.Premium?.Name,
                            EmployeeName = row.Employee.GetFullName(),
                            JobNumber = employee.JobInfo?.JobNumber.ToString(), ///////
                            Value = row.Value,
                            InstallmentValue = row.Value,
                            //Date = row2.DeductionDate,

                            Rest = 0,// row2.AllValue - row2.Value + advancePayments.Salaries.Sum(s => s.AdvancePremiumInside)
                            financialnumberMinistry = employee.SalaryInfo?.FinancialNumber,
                        });
                    }

                }

                model.Grid = grid;

                return true;

            }
            decimal _Clamp = 0; // الهيئات القضائية
            var NameSolidrty = "خصم التضامن";
            var NameJihad = "خصم الجهاد";
            var NameShara = "خصم الضمان";
            foreach (var salary in GetSalary)
            {
                decimal? TotalOtherBonuses = 0;
                decimal? TotalOtherAdvance = 0;
                decimal? TotalOtherDiscounts = 0;
                if (salary.BasicSalary != 0)
                {
                    //
                    if (salary.IsSuspended == false || (salary.IsSuspended == true && model.SalaryId > 0))
                    {
                        var GetSubsended = UnitOfWork.HistorySubsended.GetAll().Where(s => s.ISSubsended == false && s.IsClose == true && s.MonthDate == salary.MonthDate.ToString()).ToList();

                        var Messgae = "";
                        var datesupsended = "";
                        bool issubeded = false;

                        foreach (var row2 in GetSubsended)
                        {
                            issubeded = true;
                            Messgae = row2.iSCloseMessage;
                            NetSalarySum.Add(row2.NetSalray);
                            //Absence.Add(row2.Absence);
                            SolidarityFundBondNumber.Add(row2.SolidarityFundBond);
                            Jihad.Add(row2.jihad);
                            //AbsenceDay.Add(row2.AbsenceDays);
                            //SocialSecurityFundBondNumber.Add(row2.SocialSecurityFundBondNumber);
                            subject.Add(row2.subject);
                        }

                        var SumNet = NetSalarySum.Sum();
                        var SumJihad = Jihad.Sum();
                        var SumabAbsensesDay = AbsenceDay.Sum();
                        var SumAbsence = Absence.Sum();
                        var SumEmployeShara = NetSalarySum.Sum();
                        var SumSeciurety = SocialSecurityFundBondNumber.Sum();
                        var SumSolidrty = SolidarityFundBondNumber.Sum();
                        //***************************************************************
                        var PremiumCheckListReport = new List<PremiumCheckListItemReport>();
                        var PremiumCheckListValues = new List<PremiumCheckListItem>();
                        if (model.SalarySettlement == SalarySettlement.SalaryForm)
                        {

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
                            var advancePayment = GetAdvancePaymentSummary(salary.AdvancePaymentDetails).ToList().Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId));
                            var employeePremium = UnitOfWork.Employees.GetTemEmployeePremiumBy(salary.EmployeeId, (new DateTime(model.Year ?? 0, model.Month ?? 0, 1))).ToListByDate().Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId));
                            var salaryPremium = UnitOfWork.Salaries.GetTemSalaryPremiumBy(salary.SalaryId).Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId));

                            PremiumValuesForSummary.AddRange(
                                  employeePremium.Select(
                                      ep => new PremiumCheckListItem()
                                      {
                                          EmployeeID = ep.EmployeeID,
                                          PremiumId = ep.PremiumId,
                                          Value = ep.Value,
                                      })
                                   );
                            PremiumValuesForSummary.AddRange(
                                  advancePayment.Select(
                                      ep => new PremiumCheckListItem()
                                      {
                                          EmployeeID = ep.EmployeeId,
                                          PremiumId = ep.PremiumId,
                                          Value = ep.InstallmentValue,
                                      })
                                   );
                            PremiumValuesForSummary.AddRange(
                                      salaryPremium.Select(
                                          ep => new PremiumCheckListItem()
                                          {
                                              EmployeeID = ep.Salary.EmployeeId,
                                              PremiumId = ep.PremiumId,
                                              Value = ep.Value,
                                          })
                                       );
                            PremiumCheckListValues.AddRange(
                                          PremiumValuesForSummary?.Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId))
                                          .Select(
                                             ep => new PremiumCheckListItem()
                                             {
                                                 EmployeeID = ep.EmployeeID,
                                                 PremiumId = ep.PremiumId,
                                                 Value = ep.Value,
                                                 Name = PremiumCheckList.Where(p => p.PremiumId == ep.PremiumId).FirstOrDefault().Name,
                                                 Location = PremiumCheckList.Where(p => p.PremiumId == ep.PremiumId).FirstOrDefault()?.Location ?? 0,
                                                 LocationXY = PremiumCheckList.Where(p => p.PremiumId == ep.PremiumId).FirstOrDefault().LocationXY,
                                                 SalaryForm = PremiumCheckList.Where(p => p.PremiumId == ep.PremiumId).FirstOrDefault().SalaryForm,
                                             })
                                          );
                            PremiumCheckListReport.AddRange(
                                        PremiumCheckListValues.Select(
                                           ep => new PremiumCheckListItemReport()
                                           {
                                               EmployeeID = ep.EmployeeID,
                                               PremiumId = ep.PremiumId,
                                               Value = ep.Value,
                                               Name = PremiumCheckList.Where(p => p.PremiumId == ep.PremiumId).FirstOrDefault().Name,
                                           })
                                        );

                            TotalOtherBonuses = TotalOtherBonuses + PremiumValuesForSummary?.Where(s => ListTotalOtherBonuses.Any(d => d.PremiumId == s.PremiumId)).Sum(s => s.Value) ?? 0;


                            TotalOtherDiscounts = TotalOtherDiscounts + PremiumValuesForSummary?.Where(s => ListTotalOtherDiscounts.Any(d => d.PremiumId == s.PremiumId)).Sum(s => s.Value) ?? 0;


                            TotalOtherAdvance = TotalOtherAdvance + PremiumValuesForSummary?.Where(s => ListTotalOtherAdvance.Any(d => d.PremiumId == s.PremiumId)).Sum(s => s.Value) ?? 0;

                        }

                        //***************************************************************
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
                            EmpDiscount = salary?.EmpDiscount() ?? 0,
                            Advance = salary?.EmpAdvance() ?? 0,
                            AlimonyValue=salary?.AlimonyValue??0
                        };

                        EmpSal.CalculateSalary(Settings);

                        grid.Add(new EmployeeReportGridRow()
                        {

                            Isubsended = issubeded,
                            IsclodseMessage = Messgae,
                            DateSubsended = datesupsended,

                            dateSalary = salary?.MonthDate.Month + "/" + salary?.MonthDate.Year,
                            //العلاوة
                            Boun = salary?.Employee?.JobInfo?.Bouns ?? 0,
                            //تاريخ المرتب
                            DateSalary = salary?.MonthDate.Month + "-" + salary.MonthDate.Year,
                            //اسم الموظف
                            Name = salary?.Employee?.GetFullName(),
                            //صندوق التضامن 
                            SolidarityFund = salary?.IsSubsendedSalary == false ? EmpSal?.SolidarityFund + SumSolidrty ?? 0 : SumSolidrty,
                            //المرتب الاساس
                            BasicSalary = EmpSal.BasicSalary ,
                            ExtraValue = salary?.ExtraValue ?? 0,
                            ExtraGeneralValue = salary?.ExtraGeneralValue ?? 0,
                            //قيمة الغياب
                            Absence = salary?.IsSubsendedSalary == false ? EmpSal?.Absence + SumAbsence ?? 0 : SumAbsence,
                            //حصة الشركة من الضمان
                            CompanyShare = EmpSal?.CompanyShare ?? 0,
                            //حصة الخزانة
                            SafeShare = EmpSal?.SafeShare ?? 0,
                            //حصة الموظف من الضظمان
                            EmployeeShare = salary?.IsSubsendedSalary == false ? EmpSal?.EmpShare + SumSeciurety ?? 0 : SumSeciurety,
                            //الاعفاء الضريبي 
                            ExemptionTax = EmpSal?.ExemptionTax ?? 0,
                            //عمل اضافي
                            ExtraWork = EmpSal?.ExtraWork ?? 0,
                            //اضافي ممتاز
                            ExtraWorkVacation = EmpSal?.ExtraWorkVacation ?? 0,
                            //ضريبة الدخل
                            // IncomeTax = salary?.IncomeTax(Settings) ?? 0,//********************************
                            IncomeTax = EmpSal?.IncomeTax ?? 0,
                            //ضريبة الجهاد
                            // JihadTax = salary?.IsSubsendedSalary == false ? salary?.JihadTax(Settings) + SumJihad ?? 0 : SumJihad,
                            JihadTax = salary?.IsSubsendedSalary == false ? EmpSal?.JihadTax + SumJihad ?? 0 : SumJihad,
                            //صافي المرتب
                            //NetSalary = salary?.NetSalary(Settings) ?? 0,//**********************
                            NetSalary = EmpSal?.NetSalary ?? 0,
                            //إجمالي الخصميات
                            //Discound = salary?.TotalDiscount(Settings) ?? 0,//************
                            Discound = EmpSal?.TotalDiscount ?? 0,
                            //الاجزاءت
                            Sanction = EmpSal?.SanctionDiscount ?? 0,
                            //ضريبة اجازة مرضية
                            SickVacation = EmpSal?.SickVacation ?? 0,
                            //ضريبة الدمغة
                            StampTax = EmpSal?.StampTax ?? 0,
                            //المرتب الخاضع للضرائب
                            SubjectSalary = EmpSal?.SubjectSalary ?? 0,
                            //اجمالي المرتب
                            TotalSalary = EmpSal?.TotalSalary ?? 0,
                            //بدون مرتب
                            WithoutPay = salary?.WithoutPay ?? 0,
                            //سلفة داخلية
                            AdvancePremiumInside = salary?.AdvancePremiumInside ?? 0,
                            //سلفة خارجية
                            AdvancePremiumOutside = salary?.AdvancePremiumOutside ?? 0,
                            AccumulatedValue = salary?.AccumulatedValue ?? 0,
                            RewindValue = salary?.RewindValue ?? 0,
                            GroupLife = EmpSal?.Grouplife ?? 0,
                            //النفقة الشرعية
                            FinalSalaryLegal = salary?.SalaryPremiums?.Where(s => s.PremiumId == 1).FirstOrDefault()?.Value ?? 0,
                            //المرتب المحول للمصرف
                            FinalySalary = salary?.IsSubsendedSalary == false ? EmpSal?.FinalSalary + SumNet ?? 0 : SumNet,
                            FinalSalaryCertified = EmpSal?.FinalSalary ?? 0,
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
                            JobNumber = salary?.Employee?.JobInfo?.JobNumber.ToString() ?? "",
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
                            DateDegreeNow = salary?.Employee?.JobInfo?.DateDegreeNow?.FormatToString() ?? "",
                            DateMeritBouns = salary?.Employee?.JobInfo?.DateMeritBouns?.FormatToString(),
                            DateMeritDegreeNow = salary?.Employee?.JobInfo?.DateMeritDegreeNow?.FormatToString(),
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
                            RewardValue = salary?.RewardValue() ?? 0,
                            PremiumActive = salary?.PremiumActive ?? 0,
                            Alimony = EmpSal?.AlimonyValue ?? 0,
                            Subsistence = salary?.Subsistence(Settings) ?? 0,
                            TotalOtherAdvance = TotalOtherAdvance ?? 0,
                            TotalOtherBonuses = TotalOtherBonuses ?? 0,
                            TotalOtherDiscounts = TotalOtherDiscounts ?? 0,
                            TotalDiscounts = EmpSal?.TotalDiscount ?? 0,
                            PremiumListReport = PremiumCheckListReport,
                        });

                        if (salary?.Employee?.JobInfo?.SalayClassification == SalayClassification.Clamp)
                            _Clamp += EmpSal?.SalaryWithExtra ?? 0;
                        NetSalarySum.Clear();
                        SumNet = 0;
                    }

                }
            }
            datasourcesClamp.Add(new EmployeeReportGridRow()
            {
                Clamp = _Clamp,
            });

            grid.AddRange(datasources);
            grid.AddRange(datasourcesPremium);
            grid.AddRange(datasourcesClamp);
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
           // model.PremiumCheckListItem = PremiumCheckListValues;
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
        public List<AdvancePayment> GetAdvancePayment(ICollection<AdvancePaymentDetails> advancePD)
        {
            var advancePaymentGrid = new List<AdvancePayment>();
            foreach (var advancePDetails in advancePD)
            {
                var salaryEmp = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy(advancePDetails.AdvancePayment.DeductionDate).Where(a => a.AdvancePaymentId == advancePDetails.AdvancePaymentId);
                var AdvanceRepayment = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(advancePDetails.AdvancePaymentId);
                var empSalary = salaryEmp.Select(s => s.Value).Sum() + AdvanceRepayment.Select(s => s.PaymentValue).Sum();
                //****************************************
                var MonthDateOpenedSalary = UnitOfWork.Salaries.GetOpenedSalary().Select(s => s.MonthDate).FirstOrDefault();
                var empSalary2 = salaryEmp.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.Value).Sum();
                //****************************************

                var row = new AdvancePayment()
                {
                    PremiumId = advancePDetails.AdvancePayment.PremiumId,
                    EmployeeId = advancePDetails.AdvancePayment.EmployeeId,
                    AllValue = advancePDetails.AdvancePayment.AllValue,
                    InstallmentValue = advancePDetails.AdvancePayment.InstallmentValue > (advancePDetails.AdvancePayment.AllValue - (empSalary - empSalary2)) ? (advancePDetails.AdvancePayment.AllValue - (empSalary - empSalary2)) <= 0 ? 0 : (advancePDetails.AdvancePayment.AllValue - (empSalary - empSalary2)) : advancePDetails.AdvancePayment.InstallmentValue,
                };

                advancePaymentGrid.Add(row);
            }
            return advancePaymentGrid.ToList();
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
                };

                advancePaymentGrid.Add(row);
            }
            return advancePaymentGrid.ToList();
        }
        public List<AdvancePayment> GetAdvancePayment(ICollection<AdvancePayment> advanceP, DateTime monthDate)
        {
            var advancePaymentGrid = new List<AdvancePayment>();

            foreach (var advancePayments in advanceP)
            {
                var salaryEmp = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy(advancePayments.DeductionDate).Where(a => a.AdvancePaymentId == advancePayments.AdvancePaymentId && a.MonthDate.Date == monthDate.Date);
                var AdvanceRepayment = new List<AdvancePaymentDetails>();
                decimal empSalary;
                DateTime MonthDateOpenedSalary;
                decimal empSalary2;

                foreach (var salEmp in salaryEmp)
                {
                    var salaryEmpTotal = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy(advancePayments.DeductionDate).Where(a => a.AdvancePaymentId == advancePayments.AdvancePaymentId && a.MonthDate.Date <= monthDate.Date);

                    if (UnitOfWork.Salaries.AdvancePremiumFreeze1())//(UnitOfWork.Salaries.AdvanceDetailsFreeze(salEmp.AdvancePaymentDetailsId))
                    {
                        AdvanceRepayment = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(advancePayments.AdvancePaymentId).ToList();
                        empSalary = salaryEmpTotal.Select(s => s.Value).Sum() + AdvanceRepayment.Select(s => s.PaymentValue).Sum();
                        MonthDateOpenedSalary = monthDate;//UnitOfWork.Salaries.GetOpenedSalary().Select(s => s.MonthDate).FirstOrDefault();
                        empSalary2 = salaryEmpTotal.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.Value).Sum();


                    }
                    else
                    {
                        AdvanceRepayment = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(advancePayments.AdvancePaymentId).ToList();
                        empSalary = salaryEmpTotal.Select(s => s.Value).Sum() + AdvanceRepayment.Select(s => s.PaymentValue).Sum();
                        MonthDateOpenedSalary = UnitOfWork.Salaries.GetOpenedSalary().Select(s => s.MonthDate).FirstOrDefault();
                        empSalary2 = salaryEmpTotal.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.Value).Sum();


                        //empSalary = 0;
                        //empSalary2 = 0;

                    }
                   
                    var row = new AdvancePayment()
                    {
                        PremiumId = advancePayments.PremiumId,
                        EmployeeId = advancePayments.EmployeeId,
                        AllValue = advancePayments.AllValue,
                        InstallmentValue =
                        (UnitOfWork.Salaries.AdvancePremiumFreeze1()) == true ?//UnitOfWork.Salaries.AdvanceDetailsFreeze(salEmp.AdvancePaymentDetailsId)
                         UnitOfWork.Salaries.AdvanceDetailsFreeze(salEmp.AdvancePaymentDetailsId) == false ?
                         advancePayments.InstallmentValue > (advancePayments.AllValue - (empSalary - empSalary2)) ? (advancePayments.AllValue - (empSalary - empSalary2)) <= 0 ? 0 : (advancePayments.AllValue - (empSalary - empSalary2)) : advancePayments.InstallmentValue
                        : 0
                        : advancePayments.InstallmentValue > (advancePayments.AllValue - (empSalary - empSalary2)) ? (advancePayments.AllValue - (empSalary - empSalary2)) <= 0 ? 0 : (advancePayments.AllValue - (empSalary - empSalary2)) : advancePayments.InstallmentValue,
                    };
                    advancePaymentGrid.Add(row);
                }

                //var AdvanceRepayment = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(advancePayments.AdvancePaymentId);
                //var empSalary = salaryEmp.Select(s => s.Value).Sum() + AdvanceRepayment.Select(s => s.PaymentValue).Sum();
                ////****************************************
                //var MonthDateOpenedSalary = UnitOfWork.Salaries.GetOpenedSalary().Select(s => s.MonthDate).FirstOrDefault();
                //var empSalary2 = salaryEmp.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.Value).Sum();
                ////****************************************

                //var row = new AdvancePayment()
                //{
                //    PremiumId = advancePayments.PremiumId,
                //    EmployeeId = advancePayments.EmployeeId,
                //    AllValue = advancePayments.AllValue,
                //    InstallmentValue = advancePayments.InstallmentValue > (advancePayments.AllValue - (empSalary - empSalary2)) ? (advancePayments.AllValue - (empSalary - empSalary2)) <= 0 ? 0 : (advancePayments.AllValue - (empSalary - empSalary2)) : advancePayments.InstallmentValue, //ls.AllValue - empSalary, //row.Value,                       
                //};

                //advancePaymentGrid.Add(row);
            }
            return advancePaymentGrid.ToList();
        }


        //**** عملية تفريغ الحقول
        public void clear(SalarySettlementReportModel model)
        {
            model.EmployeeId = null;
            model.BankBranchId = null;
            model.BankId = null;
            model.Year = null;
            model.Month = null;
            model.CenterId = null;
            model.DepartmentId = null;
            model.DivisionId = null;
            model.UnitId = null;

        }

        public bool SubsendedReport(SalarySettlementReportModel model)
        {
            var employeeReportDto = new EmployeeReportDto()
            {
                ISadvanse = model.ISadvanse,
                ISsubsended = model.IsSubsended,
                IsEndJob = model.IsEndJob,
                Islegal = model.IsLegal,
                JobNumberInt = model.EmployeeId ?? 0,
                BranchId = model.BankBranchId ?? 0,
                BankID = model.BankId ?? 0,
                DepartmentId = model.DepartmentId ?? 0,
                DivisionId = model.DivisionId ?? 0,
                Year = model.Year ?? 0,
                Month = model.Month ?? 0,
                UnitId = model.UnitId ?? 0,
            };

            var employees = UnitOfWork.Salaries.GetEmployeeReportDate(employeeReportDto).ToList();
            if (employees == null)
                return false;
            var GetSalary = UnitOfWork.Salaries.GetSalaryBySubsended(model.Year ?? 0, model.Month ?? 0);

            var banks = UnitOfWork.BankBranches.GetAll().ToList();
            var grid = new List<EmployeeReportGridRow>();


            var premiumCheckSalaryFormBounList = new List<PremiumAllSalaryFormListItem>();
            var premiumCheckSalaryFormDiscountList = new List<PremiumAllSalaryFormListItem>();
            //***************************************************************

            //var advancePaymentGrid = new HashSet<SalaryAdvancePymentListItem>();
            //if (model.ISadvanse == 1)//تقرير السلف
            //{

            //    var GetAdvanse = model.AdvanseNameID > 0 ? UnitOfWork.AdvancePayments.GetAll().Where(s => s.PremiumId == model.AdvanseNameID).ToGrid() : UnitOfWork.AdvancePayments.GetAll().ToGrid();
            //    foreach (var advancePayments in employees.Where(s => s.AdvancePayments.Count() != 0))
            //    {

            //        foreach (var row2 in GetAdvanse.Where(s => s.EmployeeID == advancePayments.EmployeeId))
            //        {
            //            var salaryEmp = UnitOfWork.Salaries.GetSalaryAdvanceDetailsBy(row2.DeductionDate.ToDateTime()).Where(a => a.AdvancePaymentId == row2.AdvancePaymentId);
            //            var AdvanceRepayment = UnitOfWork.AdvancePaymentDetails.GetAdvancePaymentDetailsByRepayment(row2.AdvancePaymentId);
            //            var empSalary = salaryEmp.Select(s => s.Value).Sum() + AdvanceRepayment.Select(s => s.PaymentValue).Sum();
            //            //****************************************
            //            var MonthDateOpenedSalary = UnitOfWork.Salaries.GetOpenedSalary().Select(s => s.MonthDate).FirstOrDefault();
            //            var empSalary2 = salaryEmp.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.Value).Sum();
            //            //****************************************
            //            grid.Add(new EmployeeReportGridRow()
            //            {
            //                PremiumumName = row2.PremiumName,
            //                EmployeeName = row2.EmployeeName,
            //                JobNumber = advancePayments.JobInfo?.JobNumberLIC.ToString(), ///////
            //                Date = row2.DeductionDate,
            //                Value = row2.AllValue,
            //                Rest = (empSalary - empSalary2) > row2.AllValue ? row2.AllValue : (empSalary - empSalary2),
            //                InstallmentValue = row2.InstallmentValue > (row2.AllValue - (empSalary - empSalary2)) ? (row2.AllValue - (empSalary - empSalary2)) <= 0 ? 0 : (row2.AllValue - (empSalary - empSalary2)) : row2.InstallmentValue,

            //            });
            //        }


            //    }
            //    model.Grid = grid;

            //    return true;

            //}
            //else if (model.ISadvanse == 2)
            //{
            //    foreach (var employee in employees)
            //    {
            //        foreach (var salary in GetSalary?.Where(s => s.EmployeeId == employee.EmployeeId))
            //        {
            //            var Employeepremiums = model.PremiumNameID > 0 ? UnitOfWork.Salaries.GetNotTemEmployeePremiumBy(employee.EmployeeId).Where(p => p.PremiumId == model.PremiumNameID)
            //                : UnitOfWork.Salaries.GetNotTemEmployeePremiumBy(employee.EmployeeId);
            //            var salaryPremium = model.PremiumNameID > 0 ? UnitOfWork.Salaries.GetTemSalaryPremiumBy(salary.SalaryId).Where(s => s.PremiumId == model.PremiumNameID)
            //                : UnitOfWork.Salaries.GetTemSalaryPremiumBy(salary.SalaryId);

            //            foreach (var row in Employeepremiums?.Where(p => p.Value > 0))
            //            {

            //                grid.Add(new EmployeeReportGridRow()
            //                {
            //                    PremiumumName = row.Premium?.Name,
            //                    EmployeeName = employee.GetFullName(),
            //                    JobNumber = employee.JobInfo?.GetJobNumber().ToString(), ///////
            //                    Value = row.Value,
            //                    InstallmentValue = row.Value,
            //                    //Date = row2.DeductionDate,

            //                    Rest = 0,// row2.AllValue - row2.Value + advancePayments.Salaries.Sum(s => s.AdvancePremiumInside)
            //                    financialnumberMinistry = employee.JobInfo.JobNumber.ToString(),
            //                });
            //            }
            //            foreach (var row in salaryPremium?.Where(p => p.Value > 0))
            //            {

            //                grid.Add(new EmployeeReportGridRow()
            //                {
            //                    PremiumumName = row.Premium?.Name,
            //                    EmployeeName = employee.GetFullName(),
            //                    JobNumber = employee.JobInfo?.GetJobNumber().ToString(), ///////
            //                    Value = row.Value,
            //                    InstallmentValue = row.Value,
            //                    //Date = row2.DeductionDate,

            //                    Rest = 0,// row2.AllValue - row2.Value + advancePayments.Salaries.Sum(s => s.AdvancePremiumInside)
            //                    financialnumberMinistry = employee.SalaryInfo?.FinancialNumber,
            //                });
            //            }
            //        }
            //    }

            //    model.Grid = grid;

            //    return true;

            //}
            var resultSalary = GetSalary?.Where(p => employees.Any(p2 => p2.EmployeeId == p.EmployeeId)).ToList();

            decimal _Clamp = 0; // الهيئات القضائية
            var NameSolidrty = "خصم التضامن";
            var NameJihad = "خصم الجهاد";
            var NameShara = "خصم الضمان";

            foreach (var employee in employees)
            {
                //*************************************
                decimal? TotalOtherBonuses = 0;
                decimal? TotalOtherAdvance = 0;
                decimal? TotalOtherDiscounts = 0;
                //*************************************
                foreach (var salary in GetSalary?.Where(s => s.EmployeeId == employee.EmployeeId))
                {
                    if (salary.BasicSalary != 0)
                    {
                        //
                      
                            var GetSubsended = UnitOfWork.HistorySubsended.GetAll().Where(s => s.ISSubsended == false && s.IsClose == true && s.EmployeeId == employee.EmployeeId && s.MonthDate == salary.MonthDate.ToString()).ToList();

                            var Messgae = "";
                            var datesupsended = "";
                            bool issubeded = false;

                            foreach (var row2 in GetSubsended)
                            {
                                issubeded = true;
                                Messgae = row2.iSCloseMessage;
                                NetSalarySum.Add(row2.NetSalray);
                                //Absence.Add(row2.Absence);
                                SolidarityFundBondNumber.Add(row2.SolidarityFundBond);
                                Jihad.Add(row2.jihad);
                                //AbsenceDay.Add(row2.AbsenceDays);
                                //SocialSecurityFundBondNumber.Add(row2.SocialSecurityFundBondNumber);
                                subject.Add(row2.subject);
                            }


                            //else
                            //{

                            //    NetSalarySum.Add(salary.NetSalary(Settings));
                            //}
                            var SumNet = NetSalarySum.Sum();
                            var SumJihad = Jihad.Sum();
                            var SumabAbsensesDay = AbsenceDay.Sum();
                            var SumAbsence = Absence.Sum();
                            var SumEmployeShara = NetSalarySum.Sum();
                            var SumSeciurety = SocialSecurityFundBondNumber.Sum();
                            var SumSolidrty = SolidarityFundBondNumber.Sum();

                            //***************************************************************
                            grid.Add(new EmployeeReportGridRow()
                            {

                                Isubsended = issubeded,
                                IsclodseMessage = Messgae,
                                DateSubsended = datesupsended,

                                dateSalary = salary?.MonthDate.Month + "/" + salary?.MonthDate.Year,
                                SubsendedStatus =salary .IsSubsendedSalary ,
                                SubsendedNote= salary?.SuspendedNote??"",
                                FinancialNumber = employee?.SalaryInfo?.FinancialNumber ??"",
                                BankName = employee?.SalaryInfo?.BankBranch?.Bank?.Name,
                                Boun = salary?.Employee?.JobInfo?.Bouns ?? 0,

                                //تاريخ المرتب
                                DateSalary = salary?.MonthDate.Month + "-" + salary.MonthDate.Year,

                                //  CostCenterName=employee?.
                                //اسم الموظف
                                Name = employee?.GetFullName(),
                                //صندوق التضامن 
                                SolidarityFund = salary?.IsSubsendedSalary == false ? salary?.SolidarityFund(Settings) + SumSolidrty ?? 0 : SumSolidrty,

                                //المرتب الاساس
                                BasicSalary = salary?.BasicSalary ?? 0,
                                //هيئة قضائية
                                //Clamp = salary?.Employee.(Settings) ?? 0,
                                //قيمة الغياب
                                Absence = salary?.IsSubsendedSalary == false ? salary?.Absence() + SumAbsence ?? 0 : SumAbsence,
                                //حصة الشركة من الضمان
                                CompanyShare = salary?.CompanyShare(Settings) ?? 0,
                                //حصة الخزانة
                                SafeShare = salary?.SafeShare(Settings) ?? 0,
                                //حصة الموظف من الضظمان
                                EmployeeShare = salary?.IsSubsendedSalary == false ? salary?.EmployeeShare(Settings) + SumSeciurety ?? 0 : SumSeciurety,
                                //الاعفاء الضريبي 
                                ExemptionTax = salary?.ExemptionTax(Settings) ?? 0,
                                //عمل اضافي
                                ExtraWork = 0,
                                //اضافي ممتاز
                                ExtraWorkVacation = 0,
                                //ضريبة الدخل
                                IncomeTax = salary?.IncomeTax(Settings) ?? 0,
                                //ضريبة الجهاد
                                JihadTax = salary?.IsSubsendedSalary == false ? salary?.JihadTax(Settings) + SumJihad ?? 0 : SumJihad,
                                //صافي المرتب
                                NetSalary = salary?.NetSalary(Settings) ?? 0,
                                //إجمالي الخصميات
                                Discound = salary?.TotalDiscount(Settings) ?? 0,
                                // إجمالي العلاوات
                                AllBouns = (salary?.AllBouns(Settings) ?? 0),
                                //PrepaidSalaryAndAdvancePremium = row.PrepaidSalaryAndAdvancePremium,
                                //الاجزاءت
                                Sanction = salary?.SanctionDiscount() ?? 0,
                                //ضريبة اجازة مرضية
                                SickVacation = salary?.SickVacation(Settings) ?? 0,
                                //ضريبة الدمغة
                                StampTax = salary?.StampTax(Settings) ?? 0,
                                //المرتب الخاضع للضرائب
                                SubjectSalary = salary?.Subject(Settings) ?? 0,
                                //اجمالي المرتب
                                TotalSalary = salary?.TotalSalary(Settings) ?? 0,
                                //بدون مرتب
                                WithoutPay = salary?.WithoutPay ?? 0,
                                //سلفة داخلية
                                AdvancePremiumInside = salary?.AdvancePremiumInside ?? 0,
                                //سلفة خارجية
                                AdvancePremiumOutside = salary?.AdvancePremiumOutside ?? 0,
                                AccumulatedValue = salary?.AccumulatedValue ?? 0,
                                RewindValue = salary?.RewindValue ?? 0,
                                GroupLife = salary?.Grouplife(Settings) ?? 0,
                                //النفقة الشرعية
                                FinalSalaryLegal = salary?.SalaryPremiums?.Where(s => s.PremiumId == 1).FirstOrDefault()?.Value ?? 0,
                                //المرتب المحول للمصرف
                                FinalySalary = salary?.IsSubsendedSalary == false ? salary?.FinalSalary(Settings) + SumNet ?? 0 : SumNet,


                                FinalSalaryCertified = salary?.FinalSalary(Settings) ?? 0,

                                EmployeeName = employee?.GetFullName(),
                                FullName = employee?.GetFullName(),
                                BankBranchName = employee?.SalaryInfo?.BankBranch?.Name,
                                BankBranchId = employee?.SalaryInfo?.BankBranchId ?? 0,
                                //رقم الحساب
                                BondNumber = employee?.SalaryInfo?.BondNumber,

                                DateOfAppointmentDecision = employee?.JobInfo?.EmploymentValues?.DesignationResolutionDate.Value.Year + "-" + employee?.JobInfo?.EmploymentValues?.DesignationResolutionDate.Value.Month + "-" + employee?.JobInfo?.EmploymentValues?.DesignationResolutionDate.Value.Day,

                                BookFamilySourceNumber = employee?.BookFamilySourceNumber,
                                DegreeNote = employee?.JobInfo?.DegreeNote,
                                NationaltyMother = employee?.NationaltyMother,



                                DonorFoundation = employee?.Qualifications?.FirstOrDefault()?.NameDonorFoundation,
                                Qualification = employee?.Qualifications?.FirstOrDefault()?.QualificationType?.Name,
                                DateQualification = employee?.Qualifications?.FirstOrDefault()?.Date.Date,
                                Specialty = employee?.Qualifications?.FirstOrDefault()?.Specialty?.Name,
                                //الرقم الضماني
                                SecurityNumber = employee?.SalaryInfo?.SecurityNumber,
                                Notes = employee?.JobInfo?.Notes,
                                JobType = employee?.JobInfo?.JobType ?? 0,
                                Degree = employee?.JobInfo?.DegreeNow ?? 0,
                                CenterName = employee?.JobInfo?.Center?.Name,
                                ClassificationOnWorkName = employee?.JobInfo?.ClassificationOnSearching?.Name,
                                ClassificationOnSearchingName = employee?.JobInfo?.ClassificationOnSearching?.Name,
                                JobNumber = employee?.JobInfo?.JobNumber.ToString() ?? "",
                                Phone = employee?.Phone,
                                NationalityName = employee?.Nationality?.Name,
                                Address = employee?.Address,
                                DegreeNow = employee?.JobInfo?.DegreeNow ?? 0,
                                VacationBalance = employee?.JobInfo?.VacationBalance ?? 0,
                                AdjectiveEmployeeName = employee?.JobInfo?.AdjectiveEmployee?.Name,
                                AdjectiveEmployeeTypeName = employee?.JobInfo?.AdjectiveEmployee?.AdjectiveEmployeeType?.Name,
                                AdjectiveMilitary = employee?.MilitaryData?.AdjectiveMilitary ?? 0,
                                BirthDate = employee?.BirthDate?.FormatToString(),
                                BirthPlace = employee?.BirthPlace,
                                BloodType = employee?.BloodType ?? 0,
                                BookletCivilRegistry = employee?.Booklet?.CivilRegistry,
                                BookletFamilyNumber = employee?.Booklet?.FamilyNumber,
                                BookletIssueDate = employee?.Booklet?.IssueDate?.FormatToString(),
                                BookletIssuePlace = employee?.Booklet?.IssuePlace,
                                BookletNumber = employee?.Booklet?.Number,
                                BookletRegistrationNumber = employee?.Booklet?.RegistrationNumber,
                                Bouns = employee?.JobInfo?.Bouns ?? 0,
                                BranchName = employee?.Place?.Branch?.Name,
                                ChildernCount = employee?.ChildernCount ?? 0,
                                College = employee?.MilitaryData?.College,
                                ContactInfoAddress = employee?.ContactInfo?.Address,
                                ContactInfoNearKindr = employee?.ContactInfo?.NearKindr,
                                ContactInfoNearPoint = employee?.ContactInfo?.NearPoint,
                                ContactInfoNote = employee?.ContactInfo?.Note,
                                ContactInfoPhone = employee?.ContactInfo?.Phone,
                                ContactInfoRelativeRelation = employee?.ContactInfo?.RelativeRelation,
                                ContactInfoWorkAddress = employee?.ContactInfo?.WorkAddress,
                                CurrentSituationName = employee?.JobInfo?.CurrentSituation?.Name,
                                DateBouns = employee?.JobInfo?.DateBouns?.FormatToString(),
                                DateDegreeNow = employee?.JobInfo?.DateDegreeNow?.FormatToString(),
                                DateMeritBouns = employee?.JobInfo?.DateMeritBouns?.FormatToString(),
                                DateMeritDegreeNow = employee?.JobInfo?.DateMeritDegreeNow?.FormatToString(),
                                //DegreeLastResolutionNumber = employee?.JobInfo??.DegreeLastResolutionNumber ?? 0,
                                DepartmentName = employee?.JobInfo?.Department?.Name,
                                DirectlyDate = employee?.JobInfo?.DirectlyDate?.FormatToString(),
                                DivisionName = employee?.JobInfo?.Division?.Name,
                                Email = employee?.JobInfo?.Unit?.Division?.Department?.Name,
                                EnglishFatherName = employee?.EnglishFatherName,
                                EnglishFirstName = employee?.EnglishFirstName,
                                EnglishGrandfatherName = employee?.EnglishGrandfatherName,
                                EnglishLastName = employee?.EnglishLastName,
                                FatherName = employee?.FatherName,
                                FirstName = employee?.FirstName,
                                Gender = employee?.Gender ?? 0,
                                //  QualificationTypeId=employee.Qualifications.Select(s=>s.QualificationType.Name).First(),
                                GrandfatherName = employee?.GrandfatherName,
                                GranduationDate = employee?.MilitaryData?.GranduationDate?.FormatToString(),
                                IdentificationCardIssueDate = employee?.IdentificationCard?.IssueDate?.FormatToString(),
                                IdentificationCardIssuePlace = employee?.IdentificationCard?.IssuePlace,
                                IdentificationCardNumber = employee?.IdentificationCard?.Number,
                                JobName = employee?.JobInfo?.Job?.Name,
                                JobInfoNotes = employee?.JobInfo?.Notes,
                                JobNumberApproved = employee?.JobInfo?.JobNumberApproved ?? 0,
                                LastName = employee?.LastName,
                                LibyanOrForeigner = employee?.LibyanOrForeigner ?? 0,
                                MilitaryNumber = employee?.MilitaryData?.MilitaryNumber,
                                MotherName = employee?.MotherName,
                                MotherUnit = employee?.MilitaryData?.MotherUnit,
                                NationalNumber = employee?.NationalNumber,
                                PassportAutoNumber = employee?.Passport?.AutoNumber,
                                PassportIssueDate = employee?.Passport?.IssueDate?.FormatToString(),
                                PassportIssuePlace = employee?.Passport?.IssuePlace,
                                PassportNumber = employee?.Passport?.Number,
                                PlaceName = employee?.Place?.Name,
                                Rank = employee?.MilitaryData?.Rank,
                                Religion = employee?.Religion ?? 0,
                                SocialStatus = employee?.SocialStatus ?? 0,
                                StaffingName = employee?.JobInfo?.Staffing?.Name,
                                StaffingTypeName = employee?.JobInfo?.Staffing?.StaffingType?.Name,
                                Subunit = employee?.MilitaryData?.Subunit,
                                UnitName = employee?.JobInfo?.Unit?.Name,
                                EmployeeID = employee?.EmployeeId.ToString(),
                                //PremiumListReport = PremiumCheckListReport,
                                TotalOtherAdvance = TotalOtherAdvance ?? 0,
                                TotalOtherBonuses = TotalOtherBonuses ?? 0,
                                TotalOtherDiscounts = TotalOtherDiscounts ?? 0,
                                TotalDiscounts = salary?.TotalDiscount(Settings) ?? 0,
                            });

                            if (employee.JobInfo?.SalayClassification == SalayClassification.Clamp)
                                _Clamp += salary?.TotalSalary(Settings) ?? 0;
                            NetSalarySum.Clear();
                            SumNet = 0;
                      
                    }
                }
                model.EmployeeId = employee.EmployeeId;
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
            //decimal? ListBonusesIsNotSubject = UnitOfWork.Employees.GetEmployeePremium().Where(d => d.Premium.IsSubject == IsSubject.IsNotSubject
            //                                && d.Premium.DiscountOrBoun == DiscountOrBoun.Boun).ToTemList().ToList().Select(d => d.Value).Sum();
            //var ListBonusesIsNotSubject001 = UnitOfWork.Employees.GetEmployeePremium().Where(d => d.Premium.IsSubject == IsSubject.IsNotSubject
            //                        && d.Premium.DiscountOrBoun == DiscountOrBoun.Boun).ToTemList().ToList();

            //***********************************خصميات غير خاضعة و غير مؤقتة*************************

            //decimal? ListDiscountsIsNotSubject = UnitOfWork.Employees.GetEmployeePremium().Where(d => d.Premium.IsSubject == IsSubject.IsNotSubject
            //                                && (d.Premium.DiscountOrBoun == DiscountOrBoun.Discount && d.Premium.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance)).ToTemList()
            //                                .ToList().Select(d => d.Value).Sum();


            //*******************************************************
            //model.PremiumCheckListItem = model.SalarySettlement == SalarySettlement.SalaryCertificate ? PremiumCheckListSalaryCertificate : PremiumCheckListValues;
            //model.PremiumListReport = PremiumCheckListReport2;
            //******************************************************
            //model.PremiumCheckBounList = premiumCheckBounList;
            //model.PremiumCheckDiscountList = premiumCheckDiscountList;
            //model.PremiumCheckSettingReport = PremiumSettingReportList;
            //******************************************************
            //model.PremiumCheckSalaryFormBounList = premiumCheckSalaryFormBounList;
            //model.PremiumCheckSalaryFormDiscountList = premiumCheckSalaryFormDiscountList;
            //model.PremiumCheckSettingSalaryFormReport = PremiumSettingSalaryFormList;
            //model.Row = Settings.Row;
            //model.Col = Settings.Col;
            //******************************************************
            //model.BonusesIsNotSubject = ListBonusesIsNotSubject ?? 0;
            //model.DiscountsIsNotSubject = ListDiscountsIsNotSubject ?? 0;
            //******************************************************
            model.Grid = grid;

            return true;

        }
        public bool Search(SalaryReportModel model)
        {

            var employeeReportDto = new EmployeeReportDto()
            {
                JobNumberInt = model.EmployeeId ?? 0,
                BranchId = model.BankBranchId ?? 0,
                BankID = model.BankId ?? 0,
                Month = model.Month ?? 0,
                Year = model.Year ?? 0,
            };
            var GetSalary = new List<Salary>();
            var employees = new List<Employee>();
            if (model.SalaryId > 0)
            {
                GetSalary = UnitOfWork.Salaries.GetAll().Where(s => s.SalaryId == model.SalaryId).ToList();
                employees = UnitOfWork.Salaries.GetEmployeeReportDate()
                    .Where(e => GetSalary.Any(e2 => e2.EmployeeId == e.EmployeeId)).ToList();
            }
            else
            {
                GetSalary = UnitOfWork.Salaries.GetSalary(employeeReportDto).ToList();
                if (GetSalary == null)
                    return false;
                employees = UnitOfWork.Salaries.GetEmployeeReportDate().ToList()
                    .Where(p => GetSalary.Any(p2 => p2.EmployeeId == p.EmployeeId)).ToList();

            }

            var banks = UnitOfWork.BankBranches.GetAll().ToList();
            var grid = new List<EmployeeReportGridRow>();
            var holiday = UnitOfWork.Holidays.GetAll().ToList();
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
            //***************************************************************
            decimal? ListBonusesIsNotSubject = 0;
            decimal? ListDiscountsIsNotSubject = 0;
            //***************************************************************



            if (employees == null)
                return false;

            decimal _Clamp = 0; // الهيئات القضائية
            var NameSolidrty = "خصم التضامن";
            var NameJihad = "خصم الجهاد";
            var NameShara = "خصم الضمان";

            //foreach (var salaryss in GetSalary)
            //{
            //    xxx += salaryss.SalaryPremiums.Where(w => w.PremiumId == 2).Sum(s => s.Value);
            //}
            foreach (var employee in employees)
            {
                //*************************************
                decimal? TotalOtherBonuses = 0;
                decimal? TotalOtherAdvance = 0;
                decimal? TotalOtherDiscounts = 0;
                //*************************************
                foreach (var salary in GetSalary?.Where(s => s.EmployeeId == employee.EmployeeId))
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
                        VacationDaysSick = salary?._VacationDaysSick() ?? 0,
                        GuaranteeType = salary?.Employee?.SalaryInfo?.GuaranteeType ?? 0,
                        GroupLifeChich = salary?.Employee?.SalaryInfo?.GroupLifeChich ?? false,
                        ExtraWorkHoures = salary?.ExtraWorksDays(Settings, holiday) ?? 0,
                        ExtraWorkVacationHoures = salary?.ExtraWorkVacationDays(Settings, holiday) ?? 0,


                        Advance = salary?.EmpAdvance() ?? 0,
                    };

                    EmpSal.CalculateSalary(Settings);

                    grid.Add(new EmployeeReportGridRow()
                    {


                        dateSalary = salary?.MonthDate.Month + "/" + salary?.MonthDate.Year,
                        Boun = salary?.Employee?.JobInfo?.Bouns ?? 0,
                        //تاريخ المرتب
                        DateSalary = salary?.MonthDate.Month + "-" + salary.MonthDate.Year,
                        //اسم الموظف
                        Name = salary?.Employee?.GetFullName(),
                        //صندوق التضامن 
                        SolidarityFund = EmpSal?.SolidarityFund ?? 0,// salary?.IsSubsendedSalary == false ? EmpSal?.SolidarityFund + SumSolidrty ?? 0 : SumSolidrty,
                                                                     //المرتب الاساس
                        BasicSalary = EmpSal?.BasicSalary ?? 0,
                        ExtraValue = EmpSal?.ExtraValue ?? 0,
                        ExtraGeneralValue = EmpSal?.ExtraGeneralValue ?? 0,
                        //قيمة الغياب
                        Absence = EmpSal?.Absence ?? 0,
                        //حصة الشركة من الضمان
                        CompanyShare = EmpSal?.CompanyShare ?? 0,
                        //حصة الخزانة
                        SafeShare = EmpSal?.SafeShare ?? 0,
                        //حصة الموظف من الضمان
                        EmployeeShare = EmpSal?.EmpShare ?? 0,
                        //salary?.IsSubsendedSalary == false ? EmpSal?.EmpShare + SumSeciurety ?? 0 : SumSeciurety,
                        //الاعفاء الضريبي 
                        ExemptionTax = EmpSal?.ExemptionTax ?? 0,
                        //عمل اضافي
                        ExtraWork = EmpSal?.ExtraWork ?? 0,
                        //اضافي ممتاز
                        ExtraWorkVacation = EmpSal?.ExtraWorkVacation ?? 0,
                        //ضريبة الدخل
                        IncomeTax = EmpSal?.IncomeTax ?? 0,
                        //ضريبة الجهاد
                        JihadTax = EmpSal?.JihadTax ?? 0,
                        //صافي المرتب
                        NetSalary = EmpSal?.NetSalary ?? 0,
                        //إجمالي الخصميات
                        Discound = EmpSal?.TotalDiscount ?? 0,
                        //الاجزاءت
                        Sanction = EmpSal?.SanctionDiscount ?? 0,
                        //ضريبة اجازة مرضية
                        SickVacation = EmpSal?.SickVacation ?? 0,
                        //ضريبة اجازة مرضية
                        SickLeave = salary?.SickLeave(Settings) ?? 0,

                        //ضريبة الدمغة
                        StampTax = EmpSal?.StampTax ?? 0,
                        //المرتب الخاضع للضرائب
                        SubjectSalary = EmpSal?.SubjectSalary ?? 0,
                        //اجمالي المرتب
                        TotalSalary = EmpSal?.TotalSalary ?? 0,
                        //بدون مرتب
                        WithoutPay = salary?.WithoutPay ?? 0,
                        //سلفة داخلية
                        AdvancePremiumInside = salary?.AdvancePremiumInside ?? 0,
                        //سلفة خارجية
                        AdvancePremiumOutside = salary?.AdvancePremiumOutside ?? 0,
                        AccumulatedValue = salary?.AccumulatedValue ?? 0,
                        RewindValue = salary?.RewindValue ?? 0,
                        GroupLife = EmpSal?.Grouplife ?? 0,
                        //النفقة الشرعية
                        FinalSalaryLegal = salary?.SalaryPremiums?.Where(s => s.PremiumId == 1).FirstOrDefault()?.Value ?? 0,
                        //المرتب المحول للمصرف
                        FinalySalary = EmpSal?.FinalSalary ?? 0,
                        FinalSalaryCertified = EmpSal?.FinalSalary ?? 0,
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
                        JobNumber = salary?.Employee?.JobInfo?.JobNumber.ToString() ?? "",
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
                        DateDegreeNow = salary?.Employee?.JobInfo?.DateDegreeNow?.FormatToString() ?? "",
                        DateMeritBouns = salary?.Employee?.JobInfo?.DateMeritBouns?.FormatToString(),
                        DateMeritDegreeNow = salary?.Employee?.JobInfo?.DateMeritDegreeNow?.FormatToString(),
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
                        RewardValue = salary?.RewardValue() ?? 0,
                        PremiumActive = salary?.PremiumActive ?? 0,
                        Alimony = salary?.SalaryInfo?.Alimony ?? 0,
                        Subsistence = salary?.Subsistence(Settings) ?? 0,
                        TotalOtherAdvance = TotalOtherAdvance ?? 0,
                        TotalOtherBonuses = TotalOtherBonuses ?? 0,
                        TotalOtherDiscounts = TotalOtherDiscounts ?? 0,
                        TotalDiscounts = EmpSal?.TotalDiscount ?? 0,
                        FileNumber = employee?.SalaryInfo?.FileNumber,
                        BoundNumber = employee?.SalaryInfo?.BondNumber,
                        financialnumberMinistry = employee?.SalaryInfo?.FinancialNumber,
                        BankName = employee?.SalaryInfo?.BankBranch?.Bank.Name,
                    });

                    if (salary?.Employee?.JobInfo?.SalayClassification == SalayClassification.Clamp)
                        _Clamp += EmpSal?.SalaryWithExtra ?? 0;
                    NetSalarySum.Clear();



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

            }
            //******************************************************
            model.ReportGrid = grid;

            return true;


        }
        public bool GetSalaryImprovement(SalarySettlementReportModel model)
        {


            
            var GetSalary = UnitOfWork.SalariesImprovements.GetAll().Where(s => s.Year == model.Year && s.Month == model.Month).FirstOrDefault();
           
            
            var grid = new List<EmployeeReportGridRow>();
            var PremiumSettingSalaryFormList = new List<PremiumAllSalaryFormListItem>();

            var PremiumCheckListReport = new List<PremiumCheckListItemReport>();
            var PremiumCheckListValues = new List<PremiumCheckListItem>();
                      
            PremiumSettingSalaryFormList = Settings.PremiumAllSalaryFormListItem.ToDeserializedObject<List<PremiumAllSalaryFormListItem>>();
            var PremiumCheckList = PremiumSettingSalaryFormList;
                           

            var premiumBounList = GetSalary.PremiumBounList.ToDeserializedObject<List<PremiumCheckListItem>>();
            var premiumDiscountList = GetSalary.PremiumDiscountList.ToDeserializedObject<List<PremiumCheckListItem>>();

            PremiumCheckListValues.AddRange(
                            premiumBounList.Select(
                                ep => new PremiumCheckListItem()
                                {
                                    EmployeeID = ep.EmployeeID,
                                    PremiumId = ep.PremiumId,
                                    Value = ep.Value,
                                    Name = PremiumCheckList.Where(p => p.PremiumId == ep.PremiumId).FirstOrDefault().Name,
                                    Location = PremiumCheckList.Where(p => p.PremiumId == ep.PremiumId).FirstOrDefault()?.Location ?? 0,
                                    LocationXY = PremiumCheckList.Where(p => p.PremiumId == ep.PremiumId).FirstOrDefault().LocationXY,
                                    SalaryForm = PremiumCheckList.Where(p => p.PremiumId == ep.PremiumId).FirstOrDefault().SalaryForm,
                                })
                            );
            PremiumCheckListValues.AddRange(
                            premiumDiscountList.Select(
                                ep => new PremiumCheckListItem()
                                {
                                    EmployeeID = ep.EmployeeID,
                                    PremiumId = ep.PremiumId,
                                    Value = ep.Value,
                                    Name = PremiumCheckList.Where(p => p.PremiumId == ep.PremiumId).FirstOrDefault().Name,
                                    Location = PremiumCheckList.Where(p => p.PremiumId == ep.PremiumId).FirstOrDefault()?.Location ?? 0,
                                    LocationXY = PremiumCheckList.Where(p => p.PremiumId == ep.PremiumId).FirstOrDefault().LocationXY,
                                    SalaryForm = PremiumCheckList.Where(p => p.PremiumId == ep.PremiumId).FirstOrDefault().SalaryForm,
                                })
                            );
            PremiumCheckListReport.AddRange(
                        PremiumCheckListValues.Select(
                            ep => new PremiumCheckListItemReport()
                            {
                                EmployeeID = ep.EmployeeID,
                                PremiumId = ep.PremiumId,
                                Value = ep.Value,
                                Name = PremiumCheckList.Where(p => p.PremiumId == ep.PremiumId).FirstOrDefault().Name,
                            })
                        );

                grid.Add(new EmployeeReportGridRow()
                {

                    BasicSalary = GetSalary.BasicSalary,
                    SolidarityFund =GetSalary.SolidarityFundValue??0,
                    CompanyShare =GetSalary.CompanyShareValue ?? 0,
                    EmployeeShare =GetSalary.EmployeeShareValue ?? 0,
                    SafeShare =GetSalary.SafeShareValue ?? 0,
                    JihadTax =GetSalary.JihadTaxValue ?? 0,
                    Alimony =GetSalary.AlimonyValue ?? 0,
                    PremiumListReport = PremiumCheckListReport,

                });




            //******************************************************
            model.Grid = grid;

            return true;

        }
    }


}

