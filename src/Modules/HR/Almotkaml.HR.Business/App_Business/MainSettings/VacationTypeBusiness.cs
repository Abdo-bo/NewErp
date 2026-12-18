using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class VacationTypeBusiness : Business, IVacationTypeBusiness
    {
        public VacationTypeBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.VacationType && permission;

        public VacationTypeModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.VacationType_Create))
                return Null<VacationTypeModel>(RequestState.NoPermission);

            return new VacationTypeModel()
            {
                CanCreate = ApplicationUser.Permissions.VacationType_Create,
                CanEdit = ApplicationUser.Permissions.VacationType_Edit,
                CanDelete = ApplicationUser.Permissions.VacationType_Delete,
                Grid = UnitOfWork.VacationTypes.GetAll().ToGrid()
            };
        }

        public void Refresh(VacationTypeModel model)
        {
        }

        public bool Select(VacationTypeModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.VacationType_Edit))
                return Fail(RequestState.NoPermission);
            if (model.VacationTypeId <= 0)
                return Fail(RequestState.BadRequest);

            var vacationType = UnitOfWork.VacationTypes.Find(model.VacationTypeId);

            if (vacationType == null)
                return Fail(RequestState.NotFound);

            //if (vacationType.VacationEssential != VacationEssential.UnKounw)
            //    return false;

            model.Name = vacationType.Name;
            model.Days = vacationType.Days??0;
            
            return true;
        }

        public bool Create(VacationTypeModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.VacationType_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (UnitOfWork.VacationTypes.NameIsExisted(model.Name))
                return NameExisted();

            var vacationType = VacationType.New(model.Name,model.Days??0,0);

            UnitOfWork.VacationTypes.Add(vacationType);

            UnitOfWork.Complete(n => n.VacationType_Create, "تم اضافة نوع اجازه " + " " + model.Name );

            var employees = UnitOfWork.Employees.GetAll().ToList().Where(s => s.VacationBalanceDetails != null).OrderBy(e => e.EmployeeId);

            if (employees == null)
                return false;

            var vacationTypeList = UnitOfWork.VacationTypes.GetAll().ToListDetails().Where(v=>v.Name == model.Name);

            foreach (var employee in employees)
            {
                var Vacationbalance = employee.VacationBalanceDetails .BalanceDetails.ToDeserializedObject<List<VacationTypeListItem>>();

            Vacationbalance.AddRange(
                    vacationTypeList.Select(
                        v => new VacationTypeListItem()
                        {
                            VacationTypeId=v.VacationTypeId,
                            Days = v.Days ,
                            Name=v.Name,
                            VacationEssential=v.VacationEssential,
                        })
                     );
         
                employee.VacationBalanceDetails?.Modify()
         .BalanceDetails(Vacationbalance.ToSerializedObject());
            }
            UnitOfWork.Complete(n => n.VacationType_Create , "تم اضافة نوع اجازه " + " " + model.Name);

            return SuccessCreate();
        }

        public bool Edit(VacationTypeModel model)
        {
            if (model.VacationTypeId <= 0)
                return Fail(RequestState.BadRequest);

            if (!HavePermission(ApplicationUser.Permissions.VacationType_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var vacationType = UnitOfWork.VacationTypes.Find(model.VacationTypeId);

            if (vacationType == null)
                return Fail(RequestState.NotFound);

            var OldDays = ((int)(vacationType.Days));

            vacationType.Modify(model.Name,model.Days??0);

            ////////////مسح نوع الإجازة اولا ومن ثم يتم الاضافة لاحقا
            var employees = UnitOfWork.Employees.GetAll().ToList().Where(s => s.VacationBalanceDetails != null).OrderBy(e => e.EmployeeId);

            if (employees == null)
                return false;

            var vacationTypeList = UnitOfWork.VacationTypes.GetAll().ToListDetails().Where(v => v.Name == model.Name);

            foreach (var employee in employees)
            {
                var Vacationbalance = employee.VacationBalanceDetails.BalanceDetails.ToDeserializedObject<List<VacationTypeListItem>>();
                var a =  (int)(model.Days) - OldDays;

                //var b = (vacationType.VacationTypeId == model.VacationTypeId) ? Vacationbalance.Where(f => f.VacationTypeId == model.VacationTypeId).Select(m => m.Days).Single():0;
             
                    Vacationbalance = Vacationbalance.Select(l => new VacationTypeListItem()
                    {
                        Name = l.Name,
                        VacationTypeId = l.VacationTypeId,
                        VacationEssential = l.VacationEssential,
                        Days = (l.VacationTypeId == model.VacationTypeId) ? (Vacationbalance.Where(f => f.VacationTypeId == model.VacationTypeId).Select(m => m.Days).Single()+a):l.Days,

                    }).ToList();

                    employee.VacationBalanceDetails?.Modify()
                 .BalanceDetails(Vacationbalance.ToSerializedObject());
          
                
            }
            //////////////////////////////////////////////////////////
            UnitOfWork.Complete(n => n.VacationType_Edit, "تم تعديل على نوع اجازه " + " " + model.Name);

            return SuccessEdit();
        }

        public bool Delete(VacationTypeModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.VacationType_Delete))
                return Fail(RequestState.NoPermission);

            if (model.VacationTypeId <= 0)
                return Fail(RequestState.BadRequest);

            var vacationType = UnitOfWork.VacationTypes.Find(model.VacationTypeId);

            if (vacationType == null)
                return Fail(RequestState.NotFound);

            if (vacationType.VacationEssential != VacationEssential.UnKounw)
                return false;

            UnitOfWork.VacationTypes.Remove(vacationType);
            if (!UnitOfWork.TryComplete(n => n.VacationType_Delete, "تم حذف نوع اجازه " + " " + model.Name))
                return Fail(UnitOfWork.Message);

            return SuccessDelete();
        }
    }
}