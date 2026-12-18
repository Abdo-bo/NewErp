using Almotkaml.Extensions;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Domain;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class AdvancePaymentReportBusiness : Business, IAdvancePaymentReportBusiness
    {
        public AdvancePaymentReportBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }
        private bool HavePermission(bool permission = true)
          => ApplicationUser.Permissions.AdvancePaymentReport && permission;

        public AdvancePaymentReportModels Prepare()
        {
            if (!HavePermission())
                return Null<AdvancePaymentReportModels>(RequestState.NoPermission);

            return new AdvancePaymentReportModels()
            {

                EmployeeSearchGrid = UnitOfWork.Employees.GetAll().ToGrid(),
                AdvanseNameList = UnitOfWork.Premiums.GetAll().ToListPremiumums(),
            };
        }

        public AdvancePaymentReportModels Index(AdvancePaymentReportModels model)
        {
            model.AdvanceDetectionReportModel = new AdvanceDetectionReportModel()
            {
                Month = model.Month,
                Year = model.Year,
                AdvanseNameID = model.AdvanseNameID ?? 0,
            };
            model.EmployeeAdvanceDetectionReportModel = new EmployeeAdvanceDetectionReportModel()
            {
                Month = model.MonthWithEmployee,
                Year = model.YearWithEmployee,
                EmployeeId = model.EmployeeId ?? 0,
                AdvanseNameID = model.AdvanseNameID ?? 0,
            };

            return model;
        }


        public void Refresh(AdvancePaymentReportModels model)
        {
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId ?? 0);
            if (employee == null)
                return;
            model.EmployeeName = employee.GetFullName();
        }

        public bool View(AdvanceDetectionReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var grid = new HashSet<AdvanceDetectionReportGridRow>();
            var advancePaymentDetails = model.AdvanseNameID > 0 ? UnitOfWork.AdvancePaymentDetails.GetAllByMonthDate(model.Year, model.Month).Where(a => a.AdvancePayment.PremiumId == model.AdvanseNameID && a.AdvancePayment.Repayment == false).ToList()
                                        : UnitOfWork.AdvancePaymentDetails.GetAllByMonthDate(model.Year, model.Month).Where(a => a.AdvancePayment.Repayment == false).ToList();
            if (advancePaymentDetails.Count() == 0)
                return false;

            foreach (var advancePDetails in advancePaymentDetails.GroupBy(a => a.AdvancePayment.AdvancePaymentId))
            {
                var monthDate = new DateTime(model.Year, model.Month, 01).Date;
                var empSalary = (advancePDetails.Select(s => s.Value).Sum()) + (advancePDetails.Select(s => s.PaymentValue).Sum());
                //****************************************
                var AllempSalary = UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => !advancePDetails.Any(a2 => a2.AdvancePaymentDetailsId == a.AdvancePaymentDetailsId
                && a2.Repayment == false)
                && a.AdvancePaymentId == advancePDetails.FirstOrDefault().AdvancePayment.AdvancePaymentId
                && a.MonthDate.Date < monthDate).Select(s => s.Value + s.PaymentValue).Sum();//(advancePDetails.Select(s => s.Value).Sum()) + (advancePDetails.Select(s => s.PaymentValue).Sum());

                var installmentValue = advancePDetails.Where(s => s.MonthDate == monthDate).Select(s => s.Value).Sum();
                var rest = advancePDetails.Where(s => s.MonthDate == monthDate).Select(s => s.PaymentValue).Sum();
                //****************************************
                var MonthDateOpenedSalary = UnitOfWork.Salaries.GetMonthDateOpenedSalary();
                var empSalary2 = advancePDetails.Where(s => s.MonthDate == monthDate).Select(s => s.Value).Sum();
                //****************************************

                var row = new AdvanceDetectionReportGridRow()
                {

                    EmployeeId = advancePDetails.FirstOrDefault().AdvancePayment.EmployeeId,
                    EmployeeName = advancePDetails.FirstOrDefault().AdvancePayment.Employee?.GetFullName(),
                    JobNumber = advancePDetails.FirstOrDefault().AdvancePayment.Employee?.JobInfo?.JobNumber.ToString() ?? "0",
                    Date = advancePDetails.FirstOrDefault().MonthDate.FormatToString(),
                    PremiumumName = advancePDetails.FirstOrDefault().AdvancePayment?.Premium?.Name,
                    Value = advancePDetails.FirstOrDefault().AdvancePayment.AllValue,
                    Rest = AllempSalary + rest,//(empSalary - empSalary2) > advancePDetails.FirstOrDefault().AdvancePayment.AllValue ? advancePDetails.FirstOrDefault().AdvancePayment.AllValue : (empSalary - empSalary2),
                    InstallmentValue = installmentValue,// advancePDetails.FirstOrDefault().AdvancePayment.InstallmentValue,//advancePayments.AdvancePayment.InstallmentValue > (advancePayments.AdvancePayment.AllValue - (empSalary - empSalary2)) ? (advancePayments.AdvancePayment.AllValue - (empSalary - empSalary2)) <= 0 ? 0 : (advancePayments.AdvancePayment.AllValue - (empSalary - empSalary2)) : advancePayments.AdvancePayment.InstallmentValue,
                    CostCenterId = advancePDetails.FirstOrDefault().AdvancePayment.Employee?.JobInfo?.CenterId ?? 0,
                    CostCenterName = advancePDetails.FirstOrDefault().AdvancePayment.Employee?.JobInfo?.Center?.Name,

                };
                //if ((row.Value - row.Rest) != 0)
                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }


        public bool View(EmployeeAdvanceDetectionReportModel model)
        {
            if (model.EmployeeId == 0)
                return false;

            var grid = new HashSet<EmployeeAdvanceDetectionReportGridRow>();

            var advancePaymentDetails = model.AdvanseNameID > 0 ? UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => a.AdvancePayment.PremiumId == model.AdvanseNameID && a.AdvancePayment.Repayment == false).ToList()
                                        : UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => a.AdvancePayment.Repayment == false).ToList();

            advancePaymentDetails = model.EmployeeId > 0 ? advancePaymentDetails.Where(a => a.AdvancePayment.EmployeeId == model.EmployeeId).ToList() : advancePaymentDetails;

            if (advancePaymentDetails == null)
                return false;

            foreach (var advancePDetails in advancePaymentDetails.GroupBy(a => a.AdvancePayment.AdvancePaymentId))
            {
                var empSalary = (advancePDetails.Select(s => s.Value).Sum()) + (advancePDetails.Select(s => s.PaymentValue).Sum());
                var MonthDateOpenedSalary = UnitOfWork.Salaries.GetMonthDateOpenedSalary();
                //****************************************
                var AllempSalary = UnitOfWork.AdvancePaymentDetails.GetAll().Where(a => advancePDetails.Any(a2 => a2.AdvancePaymentDetailsId == a.AdvancePaymentDetailsId)
                && a.MonthDate.Date != MonthDateOpenedSalary).Select(s => s.Value + s.PaymentValue).Sum();//(advancePDetails.Select(s => s.Value).Sum()) + (advancePDetails.Select(s => s.PaymentValue).Sum());
                //****************************************
                var empSalary2 = advancePDetails.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.Value).Sum();
                var rest = advancePDetails.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.PaymentValue).Sum();
                var installmentValue = advancePDetails.Where(s => s.MonthDate == MonthDateOpenedSalary).Select(s => s.Value).Sum();
                //****************************************

                var row = new EmployeeAdvanceDetectionReportGridRow()
                {

                    EmployeeId = advancePDetails.FirstOrDefault().AdvancePayment.EmployeeId,
                    EmployeeName = advancePDetails.FirstOrDefault().AdvancePayment.Employee?.GetFullName(),
                    JobNumber = advancePDetails.FirstOrDefault().AdvancePayment.Employee?.JobInfo?.JobNumber.ToString() ?? "0",
                    PremiumumName = advancePDetails.FirstOrDefault().AdvancePayment?.Premium?.Name,
                    Value = advancePDetails.FirstOrDefault().AdvancePayment.AllValue,
                    Rest = AllempSalary + rest,//(empSalary - empSalary2) > advancePDetails.FirstOrDefault().AdvancePayment.AllValue ? advancePDetails.FirstOrDefault().AdvancePayment.AllValue : (empSalary - empSalary2),
                    InstallmentValue = installmentValue,// advancePDetails.FirstOrDefault().AdvancePayment.InstallmentValue,//advancePayments.AdvancePayment.InstallmentValue > (advancePayments.AdvancePayment.AllValue - (empSalary - empSalary2)) ? (advancePayments.AdvancePayment.AllValue - (empSalary - empSalary2)) <= 0 ? 0 : (advancePayments.AdvancePayment.AllValue - (empSalary - empSalary2)) : advancePayments.AdvancePayment.InstallmentValue,
                    CostCenterId = advancePDetails.FirstOrDefault().AdvancePayment.Employee?.JobInfo.CenterId ?? 0,
                    CostCenterName = advancePDetails.FirstOrDefault().AdvancePayment.Employee?.JobInfo?.Center?.Name,
                    DeductionDate = advancePDetails.FirstOrDefault().AdvancePayment.DeductionDate.FormatToString(),
                    Date = advancePDetails.OrderByDescending(a => a.MonthDate).FirstOrDefault().MonthDate.FormatToString(),
                };
                //if ((row.Value - row.Rest) != 0)
                grid.Add(row);
            }
            model.Grid = grid;

            return true;
        }

    }
}