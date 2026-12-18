using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Extensions;
using System.Linq;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Entries
{
    public sealed class DeportedEntryBusiness : Business, IDeportedEntryBusiness
    {
        public DeportedEntryBusiness(Accounting accounting)
            : base(accounting)
        {
        }
        private bool HavePermission(bool permission = true)
         => ApplicationUser.Permissions.DeportedEntry && permission;

        //public EntryReportModel Prepare()
        //{
        //    if (!HavePermission())
        //        return Null<EntryReportModel>(RequestState.NoPermission);

        //    var date = DateTime.Now;

        //    return new EntryReportModel()
        //    {
        //        DateFrom = new DateTime(date.Year, date.Month, 1).FormatToString(),
        //        DateTo = date.FormatToString(),
        //        State = EntryState.Deported,
        //    };
        //}

        //public bool Search(EntryReportModel model)
        //{
        //    if (!HavePermission())
        //        return Fail(RequestState.NoPermission);

        //    if (!Validator.ModelIsValid(model))
        //        return false;

        //    model.Grid = UnitOfWork.Entries.GetBy(new EntrySearchDto()
        //    {
        //        Number = model.GetNumber().Number,
        //        State = EntryState.Deported,
        //        DateTo = model.GetDateTo(),
        //        DateFrom = model.GetDateFrom()
        //    }).ToReportGrid();

        //    return model.Grid.Any() || Failed(model, Messages.NoResults);
        //}

        public DeportedEntrySearchModel Prepare()
        {
            if (!HavePermission())
                return Null<DeportedEntrySearchModel>(RequestState.NoPermission);

            return new DeportedEntrySearchModel()
            {
                DateFrom = ApplicationUser.BeginOfMonth.FormatToString(),
                DateTo = ApplicationUser.NowDate.FormatToString(),
                CanReDeport = ApplicationUser.Permissions.ExternalEntry_Reopen,
                BankAccountList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
            };
        }

        public bool Search(DeportedEntrySearchModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            model.Grid = UnitOfWork.Entries.GetBy(new EntrySearchDto()
            {
                Number = model.GetNumber().Number,
                State = EntryState.Deported,
                DateTo = model.DateTo.ToDateTime(),
                DateFrom = model.DateFrom.ToDateTime(),
                BankAccountId = model.BankAccountId??0,
            }).ToReportGrid();

            return model.Grid.Any() || Fail(Messages.NoResults);
        }

        
       
    }
}
