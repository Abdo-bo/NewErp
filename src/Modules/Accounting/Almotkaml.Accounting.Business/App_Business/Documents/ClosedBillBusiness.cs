using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Extensions;
using System.Collections.Generic;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public sealed class ClosedBillBusiness : Business, IClosedBillBusiness
    {
        internal ClosedBillBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        public ClosedBillModel Prepare()
        {
            if (!ApplicationUser.Permissions.ClosedBill)
                return Null<ClosedBillModel>(RequestState.NoPermission);

            return new ClosedBillModel()
            {
                EntryState = EntryState.All,
                Type = DocumentType.All,
                FromDate = ApplicationUser.BeginOfMonth.FormatToString(),
                ToDate = ApplicationUser.NowDate.FormatToString(),
                BankAccountList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),

            };
        }

        public bool Search(ClosedBillModel model)
        {
            if (!ApplicationUser.Permissions.ClosedBill)
                return Fail(RequestState.NoPermission);

            var grid = new List<ClosedBillGridRow>();

            if (model.Type != DocumentType.Cash)
            {
                var billBonds = UnitOfWork.BillBonds.GetBy(new DocumentSearchDto()
                {
                    Type = model.Type,
                    State = model.EntryState,
                    DateFrom = model.FromDate.ToDateTime(),
                    DateTo = model.ToDate.ToDateTime(),
                    AccountId = model.BankAccountId??0,
                });
                grid.AddRange(billBonds.ToClosedBillGrid());

                var governmentBills = UnitOfWork.GovernmentBills.GetBy(new DocumentSearchDto()
                {
                    Type = model.Type,
                    State = model.EntryState,
                    DateFrom = model.FromDate.ToDateTime(),
                    DateTo = model.ToDate.ToDateTime(),
                    AccountId = model.BankAccountId??0,
                });

                grid.AddRange(governmentBills.ToClosedBillGrid());
            }

            if (model.Type != DocumentType.Bond)
            {
                var billCash = UnitOfWork.BillCashs.GetBy(new DocumentSearchDto()
                {
                    Type = model.Type,
                    State = model.EntryState,
                    DateFrom = model.FromDate.ToDateTime(),
                    DateTo = model.ToDate.ToDateTime(),
                    AccountId = model.BankAccountId??0,
                });

                grid.AddRange(billCash.ToClosedBillGrid());

                var governmentBills = UnitOfWork.GovernmentBills.GetBy(new DocumentSearchDto()
                {
                    Type = model.Type,
                    State = model.EntryState,
                    DateFrom = model.FromDate.ToDateTime(),
                    DateTo = model.ToDate.ToDateTime(),
                    AccountId = model.BankAccountId??0,
                });

                if (model.Type != DocumentType.All)
                    grid.AddRange(governmentBills.ToClosedBillGrid());
            }

            model.Grid = grid;

            return true;
        }
    }
}