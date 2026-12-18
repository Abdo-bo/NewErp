using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Extensions;
using System.Collections.Generic;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public sealed class ClosedReceiptBusiness : Business, IClosedReceiptBusiness
    {
        internal ClosedReceiptBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        public ClosedReceiptModel Prepare()
        {
            if (!ApplicationUser.Permissions.ClosedReceipt)
                return Null<ClosedReceiptModel>(RequestState.NoPermission);

            return new ClosedReceiptModel()
            {
                EntryState = EntryState.All,
                Type = DocumentType.All,
                FromDate = ApplicationUser.BeginOfMonth.FormatToString(),
                ToDate = ApplicationUser.NowDate.FormatToString()
            };
        }

        public bool Search(ClosedReceiptModel model)
        {
            if (!ApplicationUser.Permissions.ClosedReceipt)
                return Fail(RequestState.NoPermission);

            var grid = new List<ClosedReceiptGridRow>();

            if (model.Type != DocumentType.Cash)
            {
                var receiptBonds = UnitOfWork.ReceiptBonds.GetBy(new DocumentSearchDto()
                {
                    Type = model.Type,
                    State = model.EntryState,
                    DateFrom = model.GetFromDate(),
                    DateTo = model.GetToDate()
                });

                grid.AddRange(receiptBonds.ToClosedReceiptGrid());
            }

            if (model.Type != DocumentType.Bond)
            {
                var receiptCash = UnitOfWork.ReceiptCashs.GetBy(new DocumentSearchDto()
                {
                    Type = model.Type,
                    State = model.EntryState,
                    DateFrom = model.GetFromDate(),
                    DateTo = model.GetToDate()
                });

                grid.AddRange(receiptCash.ToClosedReceiptGrid());
            }

            model.Grid = grid;

            return true;
        }
    }
}