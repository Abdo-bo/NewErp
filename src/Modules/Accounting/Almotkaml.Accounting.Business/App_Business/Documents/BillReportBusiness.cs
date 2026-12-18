using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public sealed class BillReportBusiness : Business, IBillReportBusiness
    {
        internal BillReportBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.BillReport && permission;

        public BillReportModel Prepare()
        {
            if (!HavePermission())
                return Null<BillReportModel>(RequestState.NoPermission);

            return new BillReportModel()
            {
                DateFrom = ApplicationUser.BeginOfMonth.FormatToString(),
                DateTo = ApplicationUser.NowDate.FormatToString(),
            };
        }

        public BillReportModel Report(BillReportModel model)
        {
            if (!HavePermission())
                return Null<BillReportModel>(RequestState.NoPermission);

            var grid = new List<BillReportGridRow>();

            grid.AddRange(UnitOfWork.BillBonds
                .GetByDate(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
                .ToReportGrid());

            grid.AddRange(UnitOfWork.BillCashs
                .GetByDate(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
                .ToReportGrid());

            return new BillReportModel()
            {
                BillReportGrid = grid,
                DateFrom = model.DateFrom,
                DateTo = model.DateTo,
            };

        }

        public bool View(BillReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var grid = new List<BillReportGridRow>();

            grid.AddRange(UnitOfWork.BillBonds
                .GetByDate(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
                .ToReportGrid());

            grid.AddRange(UnitOfWork.BillCashs
                .GetByDate(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
                .ToReportGrid());

            model.BillReportGrid = grid;
            return true;

        }
    }
}