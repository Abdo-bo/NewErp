using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Business.App_Business.Main
{
    public sealed class FiscalYearBusiness : Business, IFiscalYearBusiness
    {
        internal FiscalYearBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.FiscalYear && permission;

        public FiscalYearModel Prepare()
        {
            if (!HavePermission())
                return Null<FiscalYearModel>(RequestState.NoPermission);

            return new FiscalYearModel()
            {
                CanCreate = ApplicationUser.Permissions.FiscalYear_Create,
                CanDelete = ApplicationUser.Permissions.FiscalYear_Delete,
                CanClose = ApplicationUser.Permissions.FiscalYear_Close,
                CanOpen = ApplicationUser.Permissions.FiscalYear_Reopen,
                Grid = UnitOfWork.FiscalYears.GetAll().ToGrid()
            };
        }

        public bool Create(FiscalYearModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.FiscalYear_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (UnitOfWork.FiscalYears.YearExisted(model.Year))
                return ModelState.AddError(m => model.Year, Messages.FiscalYearExisted);

            var fiscalYear = new FiscalYear(model.Year);

            UnitOfWork.FiscalYears.Add(fiscalYear);

            UnitOfWork.Complete(n => n.FiscalYear_Create);
            Reload(model);

            return SuccessCreate();
        }

        public bool Delete(FiscalYearModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.FiscalYear_Delete))
                return Fail(RequestState.NoPermission);

            if (model.FiscalYearId <= 0)
                return Fail(RequestState.BadRequest);

            var fiscalYear = UnitOfWork.FiscalYears.Find(model.FiscalYearId);

            if (fiscalYear == null)
                return Fail(RequestState.NotFound);

            if (!UnitOfWork.FiscalYears.IsEmpty(fiscalYear.Year))
                return ModelState.AddError(m => model.Year, Messages.FiscalYearIsNotEmpty);

            UnitOfWork.FiscalYears.Remove(fiscalYear);

            if (!UnitOfWork.TryComplete(n => n.FiscalYear_Delete))
                return Fail(UnitOfWork.Message);

            Reload(model);
            return SuccessDelete();
        }

        public bool Close(FiscalYearModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.FiscalYear_Close))
                return Fail(RequestState.NoPermission);

            if (model.FiscalYearId <= 0)
                return Fail(RequestState.BadRequest);

            var fiscalYear = UnitOfWork.FiscalYears.Find(model.FiscalYearId);

            if (fiscalYear == null)
                return Fail(RequestState.NotFound);

            if (!UnitOfWork.FiscalYears.IsReadyToClose(fiscalYear.Year, Settings))
                return Fail(UnitOfWork.Message);

            fiscalYear.Close();

            UnitOfWork.Complete(n => n.FiscalYear_Close);
            Reload(model);
            return Success(Messages.FiscalYearClosed);
        }

        public bool Open(FiscalYearModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.FiscalYear_Reopen))
                return Fail(RequestState.NoPermission);

            if (model.FiscalYearId <= 0)
                return Fail(RequestState.BadRequest);

            var fiscalYear = UnitOfWork.FiscalYears.Find(model.FiscalYearId);

            if (fiscalYear == null)
                return Fail(RequestState.NotFound);

            fiscalYear.Open();

            UnitOfWork.Complete(n => n.FiscalYear_Reopen);
            Reload(model);

            return Success(Messages.FiscalYearOpened);
        }

        private void Reload(FiscalYearModel model) => model.Grid = UnitOfWork.FiscalYears.GetAll().ToGrid();
    }
}