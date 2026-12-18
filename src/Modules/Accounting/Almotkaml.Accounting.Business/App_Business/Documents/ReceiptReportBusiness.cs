using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public sealed class ReceiptReportBusiness : Business, IReceiptReportBusiness
    {
        internal ReceiptReportBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.ReceiptReport && permission;

        public ReceiptReportModel Prepare()
        {
            if (!HavePermission())
                return Null<ReceiptReportModel>(RequestState.NoPermission);

            return new ReceiptReportModel()
            {
                DateFrom = ApplicationUser.BeginOfMonth.FormatToString(),
                DateTo = ApplicationUser.NowDate.FormatToString(),
            };
        }

        public ReceiptReportModel Report(ReceiptReportModel model)
        {
            if (!HavePermission())
                return Null<ReceiptReportModel>(RequestState.NoPermission);

            var grid = new List<ReceiptReportGridRow>();

            grid.AddRange(UnitOfWork.ReceiptBonds
                .GetByDate(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
                .ToReportGrid());

            grid.AddRange(UnitOfWork.ReceiptCashs
                .GetByDate(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
                .ToReportGrid());

            return new ReceiptReportModel()
            {
                ReceiptReportGrid = grid,
                DateFrom = model.DateFrom,
                DateTo = model.DateTo,
            };

        }

        public bool View(ReceiptReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var grid = new List<ReceiptReportGridRow>();

            grid.AddRange(UnitOfWork.ReceiptBonds
                .GetByDate(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
                .ToReportGrid());

            grid.AddRange(UnitOfWork.ReceiptCashs
                .GetByDate(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
                .ToReportGrid());

            model.ReceiptReportGrid = grid;
            return true;
        }
    }
}