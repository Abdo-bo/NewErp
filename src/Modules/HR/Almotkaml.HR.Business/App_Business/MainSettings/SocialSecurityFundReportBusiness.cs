using Almotkaml.HR.Models;
using System.Collections.Generic;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class SocialSecurityFundReportBusiness : Business, ISocialSecurityFundReportBusiness
    {
        public SocialSecurityFundReportBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
          => ApplicationUser.Permissions.SocialSecurityFundRepor  && permission;

        public SocialSecurityFundReportModel Prepare()
        {
            //return new SocialSecurityFundReportModel();
            //if (!HavePermission(ApplicationUser.Permissions.SocialSecurityFundRepor ))
            //    return Null<SocialSecurityFundReportModel>(RequestState.NoPermission);

            return new SocialSecurityFundReportModel()
            {
               
                CenterList = UnitOfWork.Centers.GetAll().ToList(),
               
            };
        }

        public void Refresh(SocialSecurityFundReportModel model)
        {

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

        public bool View(SocialSecurityFundReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);
            var filter = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);
            if (filter.Select(p => p.IsImportExcel).First() == true)
            {
                salaries = salaries.Where(s => (s.IsImportExcel == true) && (s.IsRealSalary == false) && (s.IsSuspended == false)).ToList();
            }
            else
            {
                salaries = salaries.Where(s => (s.IsImportExcel == false) && (s.IsRealSalary == true) && (s.IsSuspended == false)).ToList();
            }
            if (salaries == null)
                return false;

            var grid = new HashSet<SocialSecurityFundReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new SocialSecurityFundReportGridRow()
                {
                    Name = salary.Employee?.GetFullName(),
                    JobNumber = salary.JobNumber,///////
                    CompanyShare = salary.CompanyShareValue,
                    EmployeeShare = salary.EmployeeShareValue,
                    GuaranteeType = salary.Employee?.SalaryInfo?.GuaranteeType ?? 0,
                    TotalSalary = salary.TotalSalaryValue,
                    SafeShare = salary.SafeShareValue,
                    FinancialNumber = salary.Employee?.SalaryInfo?.FinancialNumber ?? "",
                    SecurityNumber = salary.Employee?.SalaryInfo?.SecurityNumber ?? ""

                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }
    }
}