using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Collections.Generic;
using Almotkaml.HR.Abstraction;
using Almotkaml.Extensions;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class TransferHistoryBusiness : Business, ITransferHistoryBusiness
    {
        public TransferHistoryBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.TransferHistory && permission;


        public TransferHistoryModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.TransferHistory_Create))
                return Null<TransferHistoryModel>(RequestState.NoPermission);

            return new TransferHistoryModel()
            {
                CanCreate = ApplicationUser.Permissions.TransferHistory_Create,
                CanEdit = ApplicationUser.Permissions.TransferHistory_Edit,
                CanDelete = ApplicationUser.Permissions.TransferHistory_Delete,
                TransferHistoryGrid = UnitOfWork.TransferHistorys.GetTransferHistoryByEmployeeId(0).ToGrid(),
                EmployeeGrid = UnitOfWork.Employees.GetAll().ToGrid(),
                CenterList = UnitOfWork.Centers.GetAll().ToList(),
                PositionList = UnitOfWork.Positions.GetAll().ToList(),
        };
        }

        public virtual void Refresh(TransferHistoryModel model)
        {
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId??0);
            if (employee == null)
                return;
            model.EmployeeName = employee.GetFullName();


            model.CenterName = employee.JobInfo?.Center?.Name;
            model.DepartmentName = employee.JobInfo?.Department?.Name;
            model.DivisionName = employee.JobInfo?.Division?.Name;
            model.UnitName = employee.JobInfo?.Unit?.Name;

            model.TransferHistoryGrid = UnitOfWork.TransferHistorys.GetTransferHistoryByEmployeeId(model.EmployeeId ?? 0).ToGrid();

            model.PositionList= UnitOfWork.Positions.GetAll().ToList();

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

        public bool Select(TransferHistoryModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.TransferHistory_Edit))
                return Fail(RequestState.NoPermission);
            if (model.TransferHistoryId <= 0)
                return Fail(RequestState.BadRequest);

            var transferHistory = UnitOfWork.TransferHistorys.Find(model.TransferHistoryId);

            if (transferHistory == null)
                return Fail(RequestState.NotFound);

            var centerId = transferHistory.Department?.CenterId ?? 0;

            model.CenterId = centerId;
            model.Date = transferHistory.Date.ToString();
            model.DepartmentId = transferHistory.DepartmentId;
            model.DivisionId = transferHistory.DivisionId;
            model.UnitId = transferHistory.UnitId; 
            model.PositionId = transferHistory.PositionId;
            model.EmployeeId = transferHistory.EmployeeId;
            model.EmployeeName = transferHistory.Employee?.GetFullName();
            model.DivisionList = UnitOfWork.Divisions.GetAll().ToList();
            model.UnitList = UnitOfWork.Units.GetAll().ToList(); 
            model.PositionList = UnitOfWork.Positions.GetAll().ToList();
            model.DepartmentList = UnitOfWork.Departments.GetDepartmentWithCenter(centerId).ToList();

            model.CenterName = transferHistory.Employee?.JobInfo?.Center?.Name;
            model.DepartmentName = transferHistory.Employee?.JobInfo?.Department?.Name;
            model.DivisionName = transferHistory.Employee?.JobInfo?.Division?.Name;
            model.UnitName = transferHistory.Employee?.JobInfo?.Unit?.Name;
            return true;

        }

        public bool Create(TransferHistoryModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.TransferHistory_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;
            if(model.EmployeeId==null)
                return false;
            var transferHistory = TransferHistory.New(model.EmployeeId??0,model.Date.ToDateTime(), model.CenterId??0, model.DepartmentId??0, model.DivisionId??0, model.UnitId ??0,model.PositionId??0);
            UnitOfWork.TransferHistorys.Add(transferHistory);

            var employee = UnitOfWork.Employees.Find(model.EmployeeId);
            var modifier = employee.JobInfo.Modify()
                .Center(model.CenterId)
                .Department(model.DepartmentId)
                .Division(model.DivisionId)
                .Unit(model.UnitId)
               .Position(model.PositionId);

            UnitOfWork.Complete(n => n.TransferHistory_Create, "تم اضافة سجل ");

            model.TransferHistoryGrid = UnitOfWork.TransferHistorys.GetTransferHistoryByEmployeeId(model.EmployeeId??0).ToGrid();
            Clear(model);
            return SuccessCreate();
        }
        public bool Edit(TransferHistoryModel model)
        {
            if (model.TransferHistoryId <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.TransferHistory_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var transferHistory = UnitOfWork.TransferHistorys.Find(model.TransferHistoryId);

            if (transferHistory == null)
                return Fail(RequestState.NotFound);

            transferHistory.Modify(model.EmployeeId ?? 0, model.Date.ToDateTime(), model.CenterId ?? 0, model.DepartmentId ?? 0, model.DivisionId ?? 0, model.UnitId ?? 0, model.PositionId ?? 0);

            UnitOfWork.Complete(n => n.TransferHistory_Edit, "تم تعديل سجل ");
            model.TransferHistoryGrid = UnitOfWork.TransferHistorys.GetTransferHistoryByEmployeeId(model.EmployeeId ?? 0).ToGrid();

            return SuccessEdit();
        }

        public bool Delete(TransferHistoryModel model)
        {
            if (!UnitOfWork.TryComplete(n => n.TransferHistory_Delete, "تم حذف سجل "))
                return Fail(RequestState.NoPermission);

            if (model.TransferHistoryId <= 0)
                return Fail(RequestState.BadRequest);

            var transferHistory = UnitOfWork.TransferHistorys.Find(model.TransferHistoryId);

            if (transferHistory == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.TransferHistorys.Remove(transferHistory);

            if (!UnitOfWork.TryComplete(n => n.TransferHistory_Delete))
                return Fail(UnitOfWork.Message);

            model.TransferHistoryGrid = UnitOfWork.TransferHistorys.GetTransferHistoryByEmployeeId(model.EmployeeId ?? 0).ToGrid();

            return SuccessDelete();
        }
        //public virtual TransferHistoryModel Find(int id)
        //{
        //    if (!HavePermission(ApplicationUser.Permissions.TransferHistory_Edit))
        //        return Null<TransferHistoryModel>(RequestState.NoPermission);

        //    if (id <= 0)
        //        return Null<TransferHistoryModel>(RequestState.BadRequest);

        //    var employee = UnitOfWork.Employees.Find(id);

        //    if (employee == null)
        //        return Null<TransferHistoryModel>(RequestState.NotFound);

        //    var departmentId = employee.JobInfo?.Unit?.Division?.DepartmentId ?? 0;
        //    var divisionId = employee.JobInfo?.Unit?.DivisionId ?? 0;
        //    var centerId = employee.JobInfo?.Unit?.Division?.Department?.CenterId ?? 0;



        //    return new TransferHistoryModel()
        //    {                
        //            EmployeeId = employee.EmployeeId,                
        //            UnitId = employee.JobInfo?.UnitId ?? 0,
        //            PositionId=employee.JobInfo?.PositionId??0,                  
        //            DepartmentId = employee.JobInfo?.Unit?.Division?.DepartmentId ?? 0,
        //            DivisionId = employee.JobInfo?.Unit?.DivisionId ?? 0,
        //            CenterId = centerId,             
        //            CenterList = UnitOfWork.Centers.GetAll().ToList(),
        //            DepartmentList = UnitOfWork.Departments.GetDepartmentWithCenter(centerId).ToList(),
        //            DivisionList = UnitOfWork.Divisions.GetDivisionWithDepartment(departmentId).ToList(),
        //            UnitList = UnitOfWork.Units.GetUnitWithDivision(divisionId).ToList(),
        //            PositionList = UnitOfWork.Positions.GetAll().ToList(),
        //            CanSubmit = ApplicationUser.Permissions.Employee_Edit,
        //    };

        //}
        private void Clear(TransferHistoryModel model)
        {
            model.TransferHistoryId = 0;
            model.Date = "";
            model.DepartmentId = 0;
           
        }
    }
}