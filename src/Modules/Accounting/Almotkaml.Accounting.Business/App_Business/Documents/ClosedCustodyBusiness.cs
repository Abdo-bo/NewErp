using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Extensions;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public sealed class ClosedCustodyBusiness : Business, IClosedCustodyBusiness
    {
        internal ClosedCustodyBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        public ClosedCustodyModel Prepare()
        {
            if (!ApplicationUser.Permissions.ClosedCustody)
                return Null<ClosedCustodyModel>(RequestState.NoPermission);

            return new ClosedCustodyModel()
            {
                EntryState = EntryState.All,
                FromDate = ApplicationUser.BeginOfMonth.FormatToString(),
                ToDate = ApplicationUser.NowDate.FormatToString()
            };
        }

        public bool Search(ClosedCustodyModel model)
        {
            if (!ApplicationUser.Permissions.ClosedCustody)
                return Fail(RequestState.NoPermission);

            model.Grid = UnitOfWork.Custodies.GetBy(new DocumentSearchDto()
            {
                State = model.EntryState,
                DateFrom = model.FromDate.ToDateTime(),
                DateTo = model.ToDate.ToDateTime(),
            }).ToClosedCustodyGrid();

            model.Grid = UnitOfWork.GovernmentCustodies.GetBy(new DocumentSearchDto()
            {
                State = model.EntryState,
                DateFrom = model.FromDate.ToDateTime(),
                DateTo = model.ToDate.ToDateTime(),
            }).ToClosedCustodyGrid();

            return true;
        }
    }
}