using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class TransferHistoryReportBusiness : Business, ITransferHistoryReportBusiness
    {
        public TransferHistoryReportBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.TransferHistoryReport && permission;

        public TransferHistoryReportModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.TransferHistoryReport))
                return Null<TransferHistoryReportModel>(RequestState.NoPermission);

            return new TransferHistoryReportModel()
            {
                CanPrint = ApplicationUser.Permissions.TransferHistoryReport_Print,
                DateFrom = DateTime.Now.Date.FormatToString(),
                DateTo = DateTime.Now.Date.FormatToString(),
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
            };
        }

        public void Refresh(TransferHistoryReportModel model)
        {
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId??0);

            if (employee == null)
                return;
            model.EmployeeName = employee.GetFullName();
        }

        public bool View(TransferHistoryReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var transferHistorys = UnitOfWork.TransferHistorys.GetTransferHistoryByDate(model.EmployeeId??0, model.DateFrom.ToDateTime()
                , model.DateTo.ToDateTime());

            //var salaryPremium = salaries.FirstOrDefault().SalaryPremiums;
            var grid = new List<TransferHistoryReportGridRow>();

            foreach (var tf in transferHistorys)
            {
                var row = new TransferHistoryReportGridRow
                {
                    EmployeeName = tf.Employee?.GetFullName(),
                    DepartmentName = tf?.Department?.Name,
                    CenterName=tf?.Center?.Name,
                    PositionName= tf?.Position?.Name,
                    Date=tf.Date.FormatToString(),
                    DivisionName= tf?.Division?.Name,
                    UnitName= tf?.Unit?.Name,
                };
               
                    grid.Add(row);

            }

            model.TransferHistoryReportGrid = grid;

            return true;
        }
    }
}