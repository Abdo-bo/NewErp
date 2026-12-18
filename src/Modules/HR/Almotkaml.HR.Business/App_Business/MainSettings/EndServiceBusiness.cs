using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class EndServiceBusiness : Business, IEndServicesBusiness
    {
        public EndServiceBusiness(HumanResource humanResource) : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
           => ApplicationUser.Permissions.EndServices && permission;
        public EndServicesIndexModel Index()
        {
            if (!HavePermission())
                return Null<EndServicesIndexModel>(RequestState.NoPermission);

            var grid = UnitOfWork.EndServices.GetEndServicesesWithEmployee().ToGrid();

            return new EndServicesIndexModel()
            {
                EndServicesGrid = grid,
                CanCreate = ApplicationUser.Permissions.EndServices_Create,
                CanEdit = ApplicationUser.Permissions.EndServices_Edit,
                CanDelete = ApplicationUser.Permissions.EndServices_Delete,
                CanPrintHr = ApplicationUser.Permissions.EndServices_HrReport,
                CanPrintSalary = ApplicationUser.Permissions.EndServices_SalaryReport,



            };
        }

        public void Refresh(EndServicesFormModel model)
        {
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId);
            if (employee == null)
                return;
            model.EmployeeName = employee.GetFullName();

        }

        public EndServicesFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.EndServices_Create))
                return Null<EndServicesFormModel>(RequestState.NoPermission);

            var employeeGrid = UnitOfWork.Employees
                .GetAll();

            return new EndServicesFormModel()
            {
                EmployeeGrid = employeeGrid.ToGrid(),
                CanSubmit = ApplicationUser.Permissions.EndServices_Create
            };
        }

        public bool Create(EndServicesFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.EndServices_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var employee = UnitOfWork.Employees.Find(model.EmployeeId);

            if (employee == null)
                return Fail("employee not found");

            var lastmonthesalary = new DateTime(1, 1, 1);
            if(model .DecisionDate !=null )
            {
                lastmonthesalary =  model.DecisionDate.ToDateTime().AddMonths(int.Parse(model.LastSalaryMonth));
            }
            else if(model .DeathDate !=null)
            {
                lastmonthesalary =  model.DeathDate.ToDateTime().AddMonths(int.Parse(model.LastSalaryMonth));
            }


            if (model.DecisionDate.ToDateTime() >= DateTime.Today || model.DeathDate.ToDateTime() >= DateTime.Today)
            {
                ModelState.AddError(m => model.DecisionDate, "لايمكنك إنهاء خدمة بتاريخ يتجاوز التاريخ الحالي");
                return false;
            }

            var endServices = EndServices.New()
              .WithEmployeeId(model.EmployeeId)
              .WithCauseOfEndService(model.CauseOfEndService)
              .WithCause(model.Cause)
              .WithDate(model.DecisionDate.ToDateTime())
              .WithDecisionNumber(model.DecisionNumber)
              .WithTransferredTo(model.TransferredTo)
              .WithOldSituationId(employee.JobInfo? .CurrentSituationId ??0)
              .WithDeathDate(model.DeathDate.ToDateTime())
              .WithIsStillPay(model .IsStillPay  )
              .WithLastSalaryMonth(lastmonthesalary)
              .Biuld();
            UnitOfWork.EndServices.Add(endServices);

            var employeemodifier = employee.Modify()
                .IsActive(false);
            employeemodifier.Confirm();

            var JobInfomodifier = employee.JobInfo.Modify()
                .CurrentSituation((int)model.CauseOfEndService + 1);
            JobInfomodifier.Confirm();

            //if (employee.VacationDecisions != null)
            //    employee.Modify().VacationDecisions(model.VacationDecisionModel.ToDomain());
            //else employee.VacationDecision(model.VacationDecisionModel.Days ?? 0, model.VacationDecisionModel.DecisionDate.ToDateTime(), model.VacationDecisionModel.DecisionNumber, model.VacationDecisionModel.Note);

            UnitOfWork.Complete(n => n.EndServices_Create, "  تم اضافة انهاء خدمه لموظف");

            return SuccessCreate();
        }

        public EndServicesFormModel Find(int id)
        {
            if (!HavePermission(ApplicationUser.Permissions.EndServices_Edit))
                return Null<EndServicesFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<EndServicesFormModel>(RequestState.BadRequest);

            var endService = UnitOfWork.EndServices.Find(id);

            if (endService == null)
                return Null<EndServicesFormModel>(RequestState.NotFound);

            var lastmonthesalarycount = 0;
            if (endService.DecisionDate != null)
            {
                lastmonthesalarycount = endService.LastSalaryMonth.Month - endService.DecisionDate.Month;
            }
            else if (endService.DeathDate != null)
            {
                lastmonthesalarycount = endService.LastSalaryMonth.Month - endService.DeathDate.Month;
            }

            return new EndServicesFormModel()
            {
                DecisionDate = endService.DecisionDate.FormatToString(),
                EmployeeId = endService.EmployeeId,
                CauseOfEndService = endService.CauseOfEndService,
                Cause = endService.Cause,
                CanSubmit = ApplicationUser.Permissions.EndServices_Edit,
                DecisionNumber = endService.DecisionNumber,
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
                EndServicesId = id,
                EmployeeName = endService.Employee.GetFullName(),
                TransferredTo = endService.TransferredTo,
                VacationDecisionModel = endService.Employee.VacationDecisions?.ToModel(),
                DeathDate = endService.DeathDate.FormatToString(),
                IsStillPay = endService.IsStillPay,
                LastSalaryMonth = lastmonthesalarycount.ToString(),
            };
        }

        public bool Edit(int id, EndServicesFormModel model)
        {
            if (id <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.EndServices_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var endService = UnitOfWork.EndServices.Find(id);

            if (endService == null)
                return Fail(RequestState.NotFound);

            var lastmonthesalary = new DateTime(1, 1, 1);
            if (model.DecisionDate != null)
            {
                lastmonthesalary = model.DecisionDate.ToDateTime().AddMonths(int.Parse(model.LastSalaryMonth));
            }
            else if (model.DeathDate != null)
            {
                lastmonthesalary = model.DeathDate.ToDateTime().AddMonths(int.Parse(model.LastSalaryMonth));
            }

            if (model.DecisionDate.ToDateTime() >= DateTime.Today || model.DeathDate.ToDateTime() >= DateTime.Today)
            {
                ModelState.AddError(m => model.DecisionDate, "لايمكنك إنهاء خدمة بتاريخ يتجاوز التاريخ الحالي");
                return false;
            }

            endService.Modify()
                  .Date(model.DecisionDate.ToDateTime())
                  .Employee(model.EmployeeId)
                  .Cause(model.Cause)
                  .CauseOfEndService(model.CauseOfEndService)
                  .TransferredTo(model.TransferredTo)
                  .DecisionNumber(model.DecisionNumber)
                  .LastSalaryMonth (lastmonthesalary)
                  .IsStillPay (model.IsStillPay)
                  .DeathDate (model .DeathDate.ToDateTime () )
                  .Confirm();

            var employee = UnitOfWork.Employees.Find(model.EmployeeId);

            employee.JobInfo.Modify().CurrentSituation((int)model.CauseOfEndService + 1);
            //***********************************
            model.VacationDecisionModel.EmployeeId = model.EmployeeId;
            if (employee.VacationDecisions != null)
                employee.VacationDecisions.Modify(model.VacationDecisionModel.DecisionNumber, model.VacationDecisionModel.DecisionDate.ToDateTime(), model.VacationDecisionModel.Days ?? 0, model.VacationDecisionModel.Note, employee.EmployeeId, employee);
            else employee.VacationDecision(model.VacationDecisionModel.Days ?? 0, model.VacationDecisionModel.DecisionDate.ToDateTime(), model.VacationDecisionModel.DecisionNumber, model.VacationDecisionModel.Note);
            UnitOfWork.Complete(n => n.EndServices_Edit, "  تم التعديل في بيانات انهاء خدمه لموظف");

            return SuccessEdit();
        }

        public bool Delete(int id, EndServicesFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.EndServices_Delete))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var endService = UnitOfWork.EndServices.Find(id);

            if (endService == null)
                return Fail(RequestState.NotFound);


            UnitOfWork.EndServices.Remove(endService);
            endService.Employee.Modify()
                .IsActive(true)
            .Confirm();
            endService.Employee.JobInfo.Modify()
                     .CurrentSituation(endService?.OldSituationId ?? 1)
                     .Confirm();
            //var vacationDecisions = UnitOfWork.VacationDecisions.FindEmployee(model.EmployeeId);
            //if (vacationDecisions != null) UnitOfWork.VacationDecisions.Remove(vacationDecisions);

            if (!UnitOfWork.TryComplete(n => n.EndServices_Delete, "  تم حذف  انهاء خدمه لموظف"))
                return Fail(UnitOfWork.Message);

            return SuccessDelete();
        }

        public bool View(SettlementReportModel model)
        {


            return true;
        }

        public bool GetLastSalariesReport(EndServicesIndexModel model, int id, DateTime dateFrom, DateTime dateto)
        {

            ////if (!ModelState.IsValid(model))
            ////    return false;
            //var getempbyends = UnitOfWork.EndServices.Find(id);
            //var GetList = UnitOfWork.Salaries.GetEndServiceSalaryByEmployeeID(getempbyends.EmployeeId);
            ////var GetList = UnitOfWork.Salaries.GetSalaryByEmployeeIdAndDate(getempbyends.EmployeeId, dateFrom, dateto);
            ////var Nextlist = UnitOfWork.Vacations.GetVacationByEmployeeId(GetList.FirstOrDefault().EmployeeId).ToGrid();
            ////var _countNext = Nextlist.Where(v => v.VacationId >= id).Sum(v => v.Days);

            //if (GetList == null)
            //    return false;


            ////DateTime dateForm = Convert.ToDateTime(model.DateFrom);
            ////DateTime dateTo = Convert.ToDateTime(model.DateTo);
            ////    var count = UnitOfWork.Absences.GetAbsenceByEmployeeId();

            //var grid = new HashSet<LastSalariesReport>();

            //foreach (var salary in GetList)
            //{
            //    var row = new LastSalariesReport()
            //    {

            //        EmployeeName = salary.Employee.GetFullName(),
            //        Reward = salary?.Reward ?? 0,
            //        MonthDate = salary.MonthDate,
            //        BasicSalary = salary.BasicSalary,
            //        ExtraWork = salary.ExtraValue,
            //        TotalSalary = (salary?.Reward ?? 0) + (salary.BasicSalary) + (salary.ExtraValue),
            //        CenterName = salary?.Employee?.JobInfo?.Unit?.Division?.Department?.Center?.Name ?? "",
            //        SecurityNumber = salary?.Employee?.SalaryInfo?.SecurityNumber ?? "",


            //    };

            //    grid.Add(row);
            //}

            //model.LastSalariesReport = grid;

            return true;
        }
    }
}
