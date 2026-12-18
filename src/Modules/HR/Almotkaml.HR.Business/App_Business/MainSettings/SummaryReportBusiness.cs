using Almotkaml.HR.Models;
using System.Collections.Generic;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Repository;
using System.Linq;
using Almotkaml.HR.Domain;
using Almotkaml.Extensions;
using System;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class SummaryReportBusiness : Business, ISummaryReportBusiness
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
        public SummaryReportBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }
        private bool HavePermission(bool permission = true)
          => ApplicationUser.Permissions.SummaryReport && permission;
        public SummaryReportModel Prepare()
        {
            
            if (!HavePermission(ApplicationUser.Permissions.SummaryReport))
                return Null<SummaryReportModel>(RequestState.NoPermission);

            return new SummaryReportModel()
            {
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
                CenterList = UnitOfWork.Centers.GetAll().ToList(),
                PremiumCheckListItem = UnitOfWork.Premiums.GetAll().ToCheckList(),
            };
        }

        public void Refresh(SummaryReportModel model)
        {
            //model.CenterList = UnitOfWork.Centers.GetAll().ToList();          
            //model.DepartmentList = model.CenterId > 0
            //    ? UnitOfWork.Departments.GetDepartmentWithCenter(model.CenterId ?? 0).ToList()
            //    : new HashSet<DepartmentListItem>();
            //model.DivisionList = model.DepartmentId > 0
            //    ? UnitOfWork.Divisions.GetDivisionWithDepartment(model.DepartmentId ?? 0).ToList()
            //    : new HashSet<DivisionListItem>();

            //if (model.DivisionId > 0)
            //    model.UnitList = UnitOfWork.Units.GetUnitWithDivision(model.DivisionId ?? 0).ToList();
            //else
            //    model.UnitList = new HashSet<UnitListItem>();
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
            if (employee == null)
                return;

            model.EmployeeName = employee.GetFullName();
        }

        public bool View(SummaryReportModel model)
        {
            var employeeReportDto = new EmployeeReportDto()
            {
                CenterId = model.CenterId ?? 0,
                UnitId = model.UnitId ?? 0,
                DepartmentId = model.DepartmentId ?? 0,
                DivisionId = model.DivisionId ?? 0,
                Year = model.Year ,
                Month = model.Month ,
          JobNumberInt = model.EmployeeId ?? 0,
            };

            var employees = UnitOfWork.Salaries.GetEmployeeReportDate(employeeReportDto).ToList();
            if (employees == null)
                return false;

           
            var GetSalary = UnitOfWork.Salaries.GetSalaryByMonth(model.Year , model.Month );
            GetSalary = GetSalary?.Where(e => employees.Any(e2 => e2.EmployeeId == e.EmployeeId)).ToList();
            var filter = UnitOfWork.Salaries.GetSalaryByMonth(model.Year , model.Month);
            if (filter.Select(p => p.IsImportExcel).FirstOrDefault() == true)
            {
                GetSalary = GetSalary.Where(s => (s.IsImportExcel == true) && (s.IsRealSalary == false) && (s.IsSuspended == false)).ToList();
            }
            else
            {
                GetSalary = GetSalary.Where(s => (s.IsImportExcel == false) && (s.IsRealSalary == true)&& (s.IsSuspended == false)).ToList();
            }

            var grid = new List<SummaryReportGridRow>();
            var datasources = new List<SummaryReportGridRow>();
            var datasourcesClamp = new List<SummaryReportGridRow>();
            var datasourcesPremium = new List<SummaryReportGridRow>();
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
            decimal? ListBonusesIsNotSubject = 0;
            decimal? ListDiscountsIsNotSubject = 0;
            //***************************************************************


            GetSalary = GetSalary?.Where(p => employees.Any(p2 => p2.EmployeeId == p.EmployeeId)).ToList();


            

           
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
                            SanctionDiscount=salary?.Sanction??0,
                            AlimonyValue =salary?.AlimonyValue??0,
                            BasicSalary = salary?.BasicSalary ?? 0,
                            ExtraValue = salary?.ExtraValue ?? 0,
                            ExtraGeneralValue = salary?.ExtraGeneralValue ?? 0,
                            AbsenceDays = salary?.AbsenceDayEmployee(salary.MonthDate) ?? 0,
                            SanctionDays = salary?.SanctionDayEmployee(salary.MonthDate) ?? 0,
                            ExemptionTax = salary?.ExemptionTax(Settings) ?? 0,
                            Tadawel =  decimal.Parse(string.Format("{0:0.000}", salary?.Employee.SalaryInfo.Tadawl * 1000 / 1000)),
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
                            Subsistence = salary?.Subsistence(Settings) ?? 0,
                        };

                        EmpSal.CalculateSalary(Settings);

                        grid.Add(new SummaryReportGridRow()
                        {
                            Subsistence = EmpSal?.Subsistence ?? 0,
                            Isubsended = issubeded,
                            IsclodseMessage = Messgae,
                            DateSubsended = datesupsended,
                            dateSalary = salary?.MonthDate.Month + "/" + salary?.MonthDate.Year,
                            Boun = salary?.Employee?.JobInfo?.Bouns ?? 0,
                            //تاريخ المرتب
                            DateSalary = salary?.MonthDate.Month + "-" + salary.MonthDate.Year,
                            //اسم الموظف
                            Name = salary?.Employee?.GetFullName(),
                            //صندوق التضامن 
                            SolidarityFund = salary?.SolidarityFundValue ?? 0,// salary?.IsSubsendedSalary == false ? EmpSal?.SolidarityFund + SumSolidrty ?? 0 : SumSolidrty,
                            //المرتب الاساس
                            BasicSalary = salary?.BasicSalary??0,
                            ExtraValue = salary?.ExtraValue ?? 0,
                            ExtraGeneralValue = salary?.ExtraGeneralValue ?? 0,
                            //قيمة الغياب
                            Absence =  salary?.AbsenceValue?? 0,
                            //حصة الشركة من الضمان
                            CompanyShare = salary?.CompanyShareValue ?? 0,
                            //حصة الخزانة
                            SafeShare = salary?.SafeShareValue ?? 0,
                            //حصة الموظف من الضمان
                            EmployeeShare = salary?.EmployeeShareValue ?? 0,
                            //salary?.IsSubsendedSalary == false ? EmpSal?.EmpShare + SumSeciurety ?? 0 : SumSeciurety,
                            //الاعفاء الضريبي 
                            ExemptionTax = salary?.ExemptionTaxValue ?? 0,
                            //عمل اضافي
                            ExtraWork = salary?.ExtraWorkValue ?? 0,
                            //اضافي ممتاز
                            ExtraWorkVacation = salary?.ExtraWorkVacationValue ?? 0,
                            //ضريبة الدخل
                            IncomeTax = salary?.IncomeTaxValue ?? 0,
                            //ضريبة الجهاد
                            JihadTax =  salary?.JihadTaxValue ??0,
                            //صافي المرتب
                            NetSalary = salary?.NetSalaryValue ?? 0,
                            //إجمالي الخصميات
                            Discound = salary?.TotalDiscountValue ?? 0,
                            //الاجزاءت
                            Sanction = EmpSal?.SanctionDiscount ?? 0,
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
                            RewindValue = salary?.RewindValue ?? 0,
                            GroupLife = EmpSal?.Grouplife ?? 0,
                            //النفقة الشرعية
                            FinalSalaryLegal = salary?.SalaryPremiums?.Where(s => s.PremiumId == 1).FirstOrDefault()?.Value ?? 0,
                            //المرتب المحول للمصرف
                            FinalySalary =  salary?.FinalSalaryValue ??0,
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
                            Alimony = salary?.AlimonyValue ?? 0,
                          //  Subsistence = salary?.Subsistence(Settings) ?? 0,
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
                //**********************************علاوات غير خاضعة و غير مؤقتة**************************
                ListBonusesIsNotSubject = ListBonusesIsNotSubject + UnitOfWork.Employees.GetEmployeePremiumMonthDate(model.Year , model.Month , salary.EmployeeId).Where(d => d.Premium.IsSubject == IsSubject.IsNotSubject
                                                     && d.Premium.DiscountOrBoun == DiscountOrBoun.Boun).ToTemList().ToList().Select(d => d.Value).Sum();
                //***********************************خصميات غير خاضعة و غير مؤقتة*************************

                ListDiscountsIsNotSubject = ListDiscountsIsNotSubject + UnitOfWork.Employees.GetEmployeePremiumMonthDate(model.Year , model.Month , salary.EmployeeId).Where(d => d.Premium.IsSubject == IsSubject.IsNotSubject
                                                && (d.Premium.DiscountOrBoun == DiscountOrBoun.Discount && d.Premium.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance)).ToTemList()
                                                .ToList().Select(d => d.Value).Sum();

            }
            datasourcesClamp.Add(new SummaryReportGridRow()
            {
                Clamp = _Clamp,
            });
            //***************************************************************
            DateTime monthDate = (new DateTime(model.Year, model.Month , 1)).Date;

            PremiumSettingReportList = Settings.PremiumAllListItem.ToDeserializedObject<List<PremiumAllListItem>>();
                var PremiumCheckList = PremiumSettingReportList; //model.PremiumCheckListItem.Where(p => p.IsSelected == true);
                //**********************************علاوات أخرى**************************
                var ListTotalOtherBonuses = UnitOfWork.Premiums.GetAll().Where(d => d.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance
                                                && d.DiscountOrBoun == DiscountOrBoun.Boun).ToTemList().ToList()
                                                .Where(d => !PremiumCheckList.Any(p => p.PremiumId == d.PremiumId));
                //***********************************سلف أخرى*************************
                var ListTotalOtherAdvance = UnitOfWork.Premiums.GetAll().Where(d => d.ISAdvancePremmium == ISAdvancePremmium.ISAdvance ).ToTemList().ToList()
                                                .Where(d => !PremiumCheckList.Any(p => p.PremiumId == d.PremiumId));
                //***********************************خصميات أخرى*************************

                var ListTotalOtherDiscounts = UnitOfWork.Premiums.GetAll().Where(d => d.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance
                                               && d.DiscountOrBoun == DiscountOrBoun.Discount).ToTemList().ToList()
                                               .Where(d => !PremiumCheckList.Any(p => p.PremiumId == d.PremiumId));
                //*************************************************************************************************

                var PremiumValuesForSummary = new List<PremiumCheckListItem>();
                var advancePayment = GetAdvancePaymentSummary(GetSalary?.SelectMany(s => s.AdvancePaymentDetails).ToList()).Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId));
                var employeePremium = UnitOfWork.Employees.GetTemEmployeePremiumBy((new DateTime(model.Year, model.Month, 1))).Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId));
                var salaryPremium = UnitOfWork.Salaries.GetTemSalaryPremium().Where(s => PremiumCheckList.Any(d => d.PremiumId == s.PremiumId));
    
            employeePremium = employeePremium.Where(s => GetSalary.Any(d => d.EmployeeId == s.EmployeeId&& d.IsSuspended==false));
            var ff = employeePremium.Count();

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

                premiumCheckBounList.AddRange(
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
                premiumCheckDiscountList.AddRange(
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
            

            grid.AddRange(datasources);
            grid.AddRange(datasourcesPremium);
            grid.AddRange(datasourcesClamp);


            ////**********************************علاوات غير خاضعة و غير مؤقتة**************************
            //decimal? ListBonusesIsNotSubject = UnitOfWork.Employees.GetEmployeePremium().Where(d => d.Premium.IsSubject == IsSubject.IsNotSubject
            //                                && d.Premium.DiscountOrBoun == DiscountOrBoun.Boun).ToTemList().ToList().Select(d => d.Value).Sum();
            ////***********************************خصميات غير خاضعة و غير مؤقتة*************************

            //decimal? ListDiscountsIsNotSubject = UnitOfWork.Employees.GetEmployeePremium().Where(d => d.Premium.IsSubject == IsSubject.IsNotSubject
            //                                && (d.Premium.DiscountOrBoun == DiscountOrBoun.Discount && d.Premium.ISAdvancePremmium == ISAdvancePremmium.ISNotAdvance)).ToTemList()
            //                                .ToList().Select(d => d.Value).Sum();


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
        public List<AdvancePayment> GetAdvancePaymentSummary(ICollection<AdvancePaymentDetails> advancePD)
        {
            var advancePaymentGrid = new List<AdvancePayment>();
            foreach (var advancePDetails in advancePD.GroupBy(a => a.AdvancePayment.PremiumId))
            {

                var row = new AdvancePayment()
                {
                    PremiumId = advancePDetails.FirstOrDefault().AdvancePayment.PremiumId,
                    InstallmentValue = advancePDetails.Sum(a => a.Value),
                    Premium= advancePDetails.FirstOrDefault().AdvancePayment.Premium,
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


    }
}