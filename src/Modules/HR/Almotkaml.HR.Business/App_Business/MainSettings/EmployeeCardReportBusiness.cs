using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class EmployeeCardReportBusiness : Business, IEmployeeCardReportBusiness
    {
        public EmployeeCardReportBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.EmployeeCardReport && permission;

        public EmployeeCardReportModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.EmployeeCardReport))
                return Null<EmployeeCardReportModel>(RequestState.NoPermission);

            return new EmployeeCardReportModel()
            {
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
                ExpireCardDate = DateTime.Now.Date.FormatToString(),
            };
        }

        public void Refresh(EmployeeCardReportModel model)
        {
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId);

            if (employee == null)
                return;
            model.EmployeeName = employee.GetFullName();
        }

        public bool View(EmployeeCardReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId);

            var expireCardDate = new DateTime(DateTime.Now.AddYears(1).Year
                                    , DateTime.Now.AddMonths(1).Month, 1);

            var grid = new List<EmployeeCardReportGridRow>();
            grid.Add(new EmployeeCardReportGridRow()
            {
                FullName = employee.GetFullName(),
                JobNumber =  employee?.JobInfo?.JobNumber.ToString() ?? "",
                NationalityName = employee?.Nationality?.Name,
                IdentificationCardNumber = employee?.IdentificationCard?.Number,
                Position= employee?.JobInfo?.Position?.Name,
                ExpireCardDate=expireCardDate.FormatToString(),
            });

            model.EmployeeCardReportGrid = grid;

            return true;
        }
    }
}