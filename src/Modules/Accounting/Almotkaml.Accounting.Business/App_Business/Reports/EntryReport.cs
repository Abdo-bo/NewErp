using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Linq;
using Almotkaml.Accounting.Abstraction;
using System;

namespace Almotkaml.Accounting.Business.App_Business.Reports
{
    public sealed class EntryReport : Business, IEntryReport
    {
        public EntryReport(Accounting accounting)
            : base(accounting)
        {
        }
        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.DeportedEntry && permission;

        public EntryReportModel Prepare()
        {
            if (!HavePermission())
                return Null<EntryReportModel>(RequestState.NoPermission);

            return new EntryReportModel()
            {
                DateFrom = ApplicationUser.BeginOfMonth.FormatToString(),
                DateTo = ApplicationUser.NowDate.FormatToString(),
                State = EntryState.All,
            };
        }

        public bool Search(EntryReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            // var dateBegin = ApplicationUser.BeginOfMonth;
            //var dateEnd = ApplicationUser.NowDate;

            var dateBegin = new DateTime(ApplicationUser.Year, model.FromMonth, DateTime.Now.Day);
             var dateEnd = new DateTime(ApplicationUser.Year, model.ToMonth, DateTime.Now.Day);
           // var dateBegin = new DateTime(DateTime.Now.Year, model.FromMonth, model.FromNumber);
           // var dateEnd = new DateTime(DateTime.Now.Year, model.ToMonth, model.FromNumber);
            model.Grid = UnitOfWork.Entries.GetRange(dateBegin, dateEnd, model.FromNumber, model.ToNumber, model.State).ToReportGrid();

            return model.Grid.Any() || Fail(Messages.NoResults);
        }

        public EntryReportModel Report(EntryReportModel model)
        {
            if (!HavePermission())
                return Null<EntryReportModel>(RequestState.NoPermission);

            var dateBegin = ApplicationUser.BeginOfMonth;
            var dateEnd = ApplicationUser.NowDate;

            var grid = UnitOfWork.Entries.GetRange(dateBegin, dateEnd, model.FromNumber, model.ToNumber, model.State).ToReportGrid();

            return new EntryReportModel()
            {
                Grid = grid,
                DateFrom = model.DateFrom,
                DateTo = model.DateTo,
            };
        }
    }
}