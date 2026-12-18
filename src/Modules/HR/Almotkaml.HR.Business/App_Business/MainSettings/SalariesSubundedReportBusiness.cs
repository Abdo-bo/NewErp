using Almotkaml.HR.Models;
using System.Collections.Generic;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class SalariesSubundedReportBusiness : Business, ISalariesSubundedReportBusiness
    {
        public SalariesSubundedReportBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
          => ApplicationUser.Permissions.SalariesSubunded && permission;

        public SalariesSubundedReportModel Prepare()
        {
            ////return new SalariesSubundedReportModel();
            //if (!HavePermission(ApplicationUser.Permissions.SalariesSubunded))
            //    return Null<SalariesSubundedReportModel>(RequestState.NoPermission);

            return new SalariesSubundedReportModel()
            {
               
                CenterList = UnitOfWork.Centers.GetAll().ToList(),
               
            };
        }

        public void Refresh(SalariesSubundedReportModel model)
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

        public bool View(SalariesSubundedReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryBySubsended (model.Year, model.Month);
            if (salaries == null)
                return false;

            var grid = new HashSet<SalariesSubundedReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new SalariesSubundedReportGridRow()
                {
                    EmployeeName  = salary.Employee?.GetFullName(),
                    JobNumber = salary.JobNumber,
                    FinalSalary  = salary?.FinalSalaryValue??0  ,               
                    FinancialNumber = salary.Employee?.SalaryInfo?.FinancialNumber ?? "",           
                    MonthDate = salary?.MonthDate.ToString ("yyyy-MM")??"",                 
                    SubsendedStatus = salary .IsSubsendedSalary  ,
                    SubsendedNote = salary?.SuspendedNote ?? "",

                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }
    }
}