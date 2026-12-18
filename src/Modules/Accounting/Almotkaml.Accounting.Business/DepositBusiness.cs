using Almotkaml.Accounting.Business.Internals;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository;
using Almotkaml.Extensions;
using System.Linq;

namespace Almotkaml.Accounting.Business
{
    public sealed class DepositBusiness : Business, IDepositBusiness
    {
        internal DepositBusiness(IUnitOfWork unitOfWork)
        {

        }
        public DepositIndexModel Index()
        {
            var grid = UnitOfWork.DepositDetails.GetDepositsWithDetails().Select(d => new DepositGridRow()
            {
                DepositId = d.DepositId,
                Date = d.Deposit.Date.FormatToString(),
                DepositTypeId = d.DepositType.DepositTypeId,
                DepositTypeName = d.DepositType.Name,
                Value = d.Value,
                AccountFrom = d.AccountFrom.ToString(),//????????
                AccountTo = d.AccountTo.ToString(),//????????
                BondNumber = d.BondNumber,
                DetailNumber = d.DetailNumber,
                AuthorizationNumber = d.AuthorizationNumber,
                PaymentMethod = d.PaymentMethod.ToString(),//?????????
            });
            var model = new DepositIndexModel()
            {
                DepositGrid = grid,
                CanCreate = ApplicationUser.Permission.Deposit_Create,
                CanEdit = ApplicationUser.Permission.Deposit_Edit,
                CanDelete = ApplicationUser.Permission.Deposit_Delete,
            };

            return model;
        }

        public void Refresh(ref DepositFormModel model)
        {

        }

        public bool Create(ref DepositFormModel model)
        {
            //if (!Validator.ModelIsValid(ref model))
            //    return false;
            //UnitOfWork.DepositDetails.Add(new DepositDetail()
            //{
            //     = model.d
            //     = model.,
            //});

            //UnitOfWork.Complete();

            model.ValidationMessage = "تمت الإضافة بنجاح";

            return true;
        }

        public bool Edit(int id, ref DepositFormModel model)
        {
            if (!Validator.ModelIsValid(ref model))
                return false;


            UnitOfWork.Complete();

            model.ValidationMessage = "تم التحديث بنجاح";
            return true;
        }

        public DepositFormModel Find(int id)
        {


            return new DepositFormModel()
            {

            };
        }

        public DepositFormModel Prepare()
        {


            var model = new DepositFormModel()
            {
            };

            return model;
        }

        public void Delete(int id)
        {
            var deposit = UnitOfWork.Deposits.Find(id);

            if (deposit == null)
                return;

            UnitOfWork.Deposits.Remove(deposit);
            UnitOfWork.Complete();
        }
    }
}