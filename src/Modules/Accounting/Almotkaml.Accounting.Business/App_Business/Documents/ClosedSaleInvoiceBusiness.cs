using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Extensions;
using System.Collections.Generic;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public sealed class ClosedSaleInvoiceBusiness : Business, IClosedSaleInvoiceBusiness
    {
        internal ClosedSaleInvoiceBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        public ClosedSaleInvoiceModel Prepare()
        {
            if (!ApplicationUser.Permissions.ClosedBill)
                return Null<ClosedSaleInvoiceModel>(RequestState.NoPermission);

            return new ClosedSaleInvoiceModel()
            {
                EntryState = EntryState.All,
                Type = DocumentType.All,
                FromDate = ApplicationUser.BeginOfMonth.FormatToString(),
                ToDate = ApplicationUser.NowDate.FormatToString(),
                BankAccountList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),

            };
        }

        public bool Search(ClosedSaleInvoiceModel model)
        {
            if (!ApplicationUser.Permissions.ClosedSaleInvoice)
                return Fail(RequestState.NoPermission);

            var grid = new List<ClosedSaleInvoiceBillGridRow>();

          
                var saleinvoice = UnitOfWork.SaleInvoices.GetBy(new DocumentSearchDto()
                {
                    Type = model.Type,
                    State = model.EntryState,
                    DateFrom = model.FromDate.ToDateTime(),
                    DateTo = model.ToDate.ToDateTime(),
                    //AccountId = model.BankAccountId ?? 0,
                });
                grid.AddRange(saleinvoice.ToClosedSaleGrid());              
                           
            model.Grid = grid;

            return true;
        }
    }
}