using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class DelegationBusiness : Business, IDelegationBusiness
    {
        public DelegationBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Delegation && permission;

        public DelegationIndexModel Index()
        {
            if (!HavePermission())
                return Null<DelegationIndexModel>(RequestState.NoPermission);

            var grid = UnitOfWork.Delegations.GetAll().ToGrid();

            return new DelegationIndexModel()
            {
                DelegationGrid = grid,
                CanCreate = ApplicationUser.Permissions.Delegation_Create,
                CanEdit = ApplicationUser.Permissions.Delegation_Edit,
                CanDelete = ApplicationUser.Permissions.Delegation_Delete,
            };
        }

        public DelegationFormModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.Delegation_Create))
                return Null<DelegationFormModel>(RequestState.NoPermission);

            return new DelegationFormModel()
            {
                CanSubmit = true,
                QualificationTypeList = UnitOfWork.QualificationTypes.GetAll().ToList()
            };
        }

        public DelegationFormModel Find(int id)
        {
            if (!HavePermission(ApplicationUser.Permissions.Delegation_Edit))
                return Null<DelegationFormModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<DelegationFormModel>(RequestState.BadRequest);

            var delegation = UnitOfWork.Delegations.Find(id);

            if (delegation == null)
                return Null<DelegationFormModel>(RequestState.NotFound);

            return new DelegationFormModel()
            {
                DelegationId = id,
                SideName = delegation.SideName,
                JobTypeTransfer = delegation.JobTypeTransfer,
                JobNumber = delegation.JobNumber,
                Name = delegation.Name,
                DateFrom = delegation.DateFrom.FormatToString(),
                DateTo = delegation.DateTo.FormatToString(),
                CanSubmit = ApplicationUser.Permissions.Delegation_Edit,
                DecisionDate = delegation.DecisionDate?.FormatToString(),
                DelegationNumber = delegation.DelegationNumber,
                QualificationTypeId = delegation.QualificationTypeId,
                QualificationTypeList = UnitOfWork.QualificationTypes.GetAll().ToList(),
                BasicSalary = delegation.BasicSalary,
                DegreeNow = delegation.DegreeNow ?? 0,
                Bouns = delegation.Bouns ?? 0,
            };
        }

        public bool Delete(int id, DelegationFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Delegation_Delete))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var delegation = UnitOfWork.Delegations.Find(id);

            if (delegation == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.Delegations.Remove(delegation);

            if (!UnitOfWork.TryComplete(n => n.Delegation_Delete, "تم حذف متعاون/منتدب/متفرغ إلى الجهاز"))
                return Fail(UnitOfWork.Message);

            return SuccessDelete();
        }

        public bool Edit(int id, DelegationFormModel model)
        {
            if (id <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.Delegation_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var delegation = UnitOfWork.Delegations.Find(id);

            if (delegation == null)
                return Fail(RequestState.NotFound);



            if (model.DateFrom.ToDateTime().Year < DateTime.Now.Year)
            {
                ModelState.AddError(m => model.Name, "الرجاء التأكد من تاريخ البداية");
                return false;
            }
            if (model.DateTo.ToDateTime() < model.DateFrom.ToDateTime())
            {
                ModelState.AddError(m => model.Name, "الرجاء التأكد من تاريخ الإنتهاء  ");
                return false;
            }

            delegation.Modify()
                .Name(model.Name)
                .JobNumber(model.JobNumber)
                .JobTypeTransfer(model.JobTypeTransfer)
                .DateFrom(model.DateFrom.ToDateTime())
                .DateTo(model.DateTo.ToDateTime())
                .SideName(model.SideName)
                .DecisionDate(model.DecisionDate?.ToNullableDateTime())
                .DelegationNumber(model.DelegationNumber)
                .QualificationType(model.QualificationTypeId)
                .BasicSalary(model.BasicSalary)
                .DegreeNow(model.DegreeNow)
                .Bouns(model.Bouns)
                .Confirm();

            UnitOfWork.Complete(n => n.Delegation_Edit, "تم تعديل على متعاون/منتدب/متفرغ إلى الجهاز");

            return SuccessEdit();
        }

        public bool Create(DelegationFormModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.Delegation_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var delegationsAdd = UnitOfWork.Delegations.GetDelegationWithEmployee(model.JobNumber, model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());

            if (delegationsAdd)
            {
                ModelState.AddError(m => model.Name, "لا يمكن إدخال هذا الموظف للعمل في نفس هذه الفترة");
                return false;
            }

            if (model.DateFrom.ToDateTime().Year < DateTime.Now.Year)
            {
                ModelState.AddError(m => model.Name, "الرجاء التأكد من تاريخ البداية");
                return false;
            }
            if (model.DateTo.ToDateTime() < model.DateFrom.ToDateTime())
            {
                ModelState.AddError(m => model.Name, "الرجاء التأكد من تاريخ الإنتهاء  ");
                return false;
            }

            var delegation = Delegation.New()
                .WithName(model.Name)
                .WithJobNumber(model.JobNumber)
                .WithJobTypeTransfer(model.JobTypeTransfer)
                .WithDateFrom(model.DateFrom.ToDateTime())
                .WithDateTo(model.DateTo.ToDateTime())
                .WithSideName(model.SideName)
                .WithQualificationTypeId(model.QualificationTypeId)
                .WithDelegationNumber(model.DelegationNumber)
                .WithDecisionDate(model.DecisionDate?.ToNullableDateTime())
                .WithBasicSalary(model.BasicSalary)
                .WithDegreeNow(model.DegreeNow)
                .WithBouns(model.Bouns)
                .Biuld();

            UnitOfWork.Delegations.Add(delegation);

            UnitOfWork.Complete(n => n.Delegation_Create, "تم اضافة متعاون/منتدب/متفرغ إلى الجهاز");

            return SuccessCreate();
        }

        public void Refresh(DelegationFormModel model)
        {
        }
    }
}