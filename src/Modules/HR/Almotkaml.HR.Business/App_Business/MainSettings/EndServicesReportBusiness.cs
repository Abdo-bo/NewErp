using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class EndServicesReportBusiness : Business, IEndServicesReportBusiness
    {
        public EndServicesReportBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.EndServicesReport && permission;
        public void Refresh(EndServicesReportModel model)
        {
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId);

            if (employee == null)
                return;
            model.EmployeeName = employee.GetFullName();

        }

        public EndServicesReportModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.EndServicesReport))
                return Null<EndServicesReportModel>(RequestState.NoPermission);

            return new EndServicesReportModel()
            {
                DateFrom = DateTime.Now.Date.FormatToString(),
                DateTo = DateTime.Now.Date.FormatToString(),
                EmployeeGrid = UnitOfWork.Employees.GetEmployeeEndServices().ToGrid(),


            };

        }

        public EndServicesReportModel Index(EndServicesReportModel model)
        {
            model = new EndServicesReportModel()
            {
                DateFrom = model.DateFrom,
                DateTo = model.DateTo,
                EmployeeId  = model.EmployeeId,
            };

            return model;
        }

        public bool View(EndServicesReportModel model)
        {

            if (model .DateTo.ToDateTime ()   < model.DateFrom.ToDateTime())
            {
                ModelState.AddError(m => model.DateTo, "الرجاء التأكد من التواريخ المدخلة");
                return false;
            }


            var GetList = UnitOfWork.Salaries.GetEndServiceSalaryByEmployeeID(model .EmployeeId,model.DateFrom.ToDateTime() ,model .DateTo.ToDateTime());
           

            if (GetList == null)
            {
              ModelState.AddError("لاتوجد بيانات");
               return false;
            }
            


            var grid = new HashSet<EndServicesReportGridRow >();

            foreach (var salary in GetList)
            {
                var row = new EndServicesReportGridRow()
                {

                    EmployeeName = salary.Employee.GetFullName(),
                    Reward = salary?.Reward ?? 0,
                    MonthDate = salary.MonthDate,
                    BasicSalary = salary.BasicSalary,
                    ExtraWork = salary.ExtraValue,
                    TotalSalary = (salary?.Reward ?? 0) + (salary.BasicSalary) + (salary.ExtraValue),
                    CenterName = salary?.Employee?.JobInfo?.Center?.Name ?? "",
                    SecurityNumber = salary?.Employee?.SalaryInfo?.SecurityNumber ?? "",


                };

           grid.Add(row);
            }

            model.Grid  = grid;

            return true;
        }

        public bool View2(EndServicesReportModel model)
        {

            var GetList = UnitOfWork.Salaries.GetCertificateOfLastPayment(model.EmployeeId).Where(a=> a.TotalSalaryValue > 0 && a.IsClose == true ).LastOrDefault ();

            if (GetList == null)

            return false;

            var asb= "";
            var grid = new HashSet<EndServicesReportGridRow>();

            var nextExtraDate = new DateTime((int)(GetList?.Employee?.EndedServices.DecisionDate.Year), (int)((GetList?.Employee?.JobInfo?.DirectlyDate?.Month) + 1) , 1);

            var nextExtraDate1 = new DateTime((int)(GetList?.Employee?.EndedServices.DecisionDate.Year-1), (int)((GetList?.Employee?.JobInfo?.DirectlyDate?.Month) + 1), 1);

            if (GetList.Employee.EndedServices.DecisionDate >= nextExtraDate)
            {
                asb = nextExtraDate.ToString("yyyy/MM/dd");
            }
            else if (nextExtraDate > GetList.Employee.EndedServices.DecisionDate)
            {
                asb = nextExtraDate1.ToString("yyyy/MM/dd");
            }
 
                var row = new EndServicesReportGridRow()
                {

                    EmployeeName = GetList?.Employee?.GetFullName()??"",
                    FinancialNumber = GetList?.Employee ?.SalaryInfo ?.FinancialNumber  ?? "",
                    Degree  = GetList?.Employee?.JobInfo ?.DegreeNow ??0,
                    Bouns = GetList?.Employee?.JobInfo?.Bouns  ?? 0,
                    BasicSalary = GetList?.TotalSalaryValue ??0,
                    BankName = GetList?.BankBranch ?.Bank ?.Name  ?? "",
                    BankBranchName = GetList?.BankBranch? .Name ??"",
                    BondNumber  = GetList?.Employee?.SalaryInfo?.BondNumber  ?? "",
                    EndServicesDate  = GetList?.Employee?.EndedServices .DecisionDate.ToString("yyyy/MM/dd") ?? "",
                    NextExtraDate = asb.ToString(), // (GetList?.Employee?.EndedServices .DecisionDate.Year .ToString () ??"") +"/"+ (GetList?.Employee?.JobInfo?.DirectlyDate ?.Month) +1 ??"",
                    SecurityNumber = GetList?.Employee?.SalaryInfo?.SecurityNumber ?? "",


                };

                grid.Add(row);
         

            model.Grid = grid;

            return true;
        }

        public bool View3(EndServicesReportModel model)
        {

            var GetList = UnitOfWork.Promotions.GetPromotionByEmployeeId(model.EmployeeId);

            if (GetList == null)
                return false;

            var grid = new HashSet<EndServicesReportGridRow>();
            foreach (var salary in GetList)
            {
                var row = new EndServicesReportGridRow()
                {

                    EmployeeName = salary?.Employee?.GetFullName() ?? "",
                    SecurityNumber = salary?.Employee?.SalaryInfo?.SecurityNumber ?? "",
                    BirthDate  = salary?.Employee?.BirthDate ?.ToString("yyyy/MM/dd") ?? "",
                    Degree = salary?. Employee ?.JobInfo ?.Degree ??0 ,
                    JobName  = salary?.Employee?.JobInfo?.Job? .Name  ?? "",
                    CauseOfEndService  = salary.Employee.EndedServices.CauseOfEndService,
                    EndServicesDate = salary?.Employee?.EndedServices.DecisionDate.ToString ("yyyy/MM/dd") ?? "",
                    DesignationResolutionDate  = salary?.Employee?.JobInfo?.EmploymentValues?.DesignationResolutionDate?.ToString("yyyy/MM/dd") ?? "",
                    DegreeNow= salary ?.Degree??0,

                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }


    }
}