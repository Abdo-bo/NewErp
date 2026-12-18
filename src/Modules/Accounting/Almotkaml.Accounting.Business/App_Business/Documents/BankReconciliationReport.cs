using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Domain;
using System;
using System.Linq;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    public sealed class BankReconciliationReport : Business, IBankReconciliationReport
    {
        CanceledBondes canceledBondes;
        internal BankReconciliationReport(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.BankReconciliationReport && permission;

        public BankReconciliationReportModel Prepare()
        {
            if (!HavePermission())
                return Null<BankReconciliationReportModel>(RequestState.NoPermission);

            return new BankReconciliationReportModel()
            {
                DateFrom = ApplicationUser.BeginOfMonth.FormatToString(),
                DateTo = ApplicationUser.NowDate.FormatToString(),
                ReconciliationGrid = new List<ReconciliationGridRow>(),
                CanSubmit = ApplicationUser.Permissions.BankReconciliationReport_Edit,
                ManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks).ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },
                DepositsAndExpensesWithoutNotice= new DepositsAndExpensesWithoutNotice(),

            };
        }

        public bool Submit(BankReconciliationReportModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.BankReconciliationReport_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var expensesWithoutNotice = model.Statistics.DepositsAndExpensesWithoutNotice;
            if (expensesWithoutNotice.ExpensesWithoutNoticeId > 0)
            {
                UnitOfWork.ExpensesWithoutNotice.Find(expensesWithoutNotice.ExpensesWithoutNoticeId)
                .Modify(expensesWithoutNotice.Month.ToDateTime(), expensesWithoutNotice.Expenses??0, expensesWithoutNotice.Deposits??0);
            }
            else
            {
                ExpensesWithoutNotice.New(expensesWithoutNotice.Month.ToDateTime(), expensesWithoutNotice.Expenses??0, expensesWithoutNotice.Deposits??0,model.AccountingManualId);
            }

            var selected = model.ReconciliationGrid;

            foreach (var gridRow in selected)
            {
                if (gridRow.BillBondId > 0)
                    UnitOfWork.BillBonds.Find(gridRow.BillBondId)?.UpdateReconciled(gridRow.IsReconciled);

                if (gridRow.ReceiptBondId > 0)
                    UnitOfWork.ReceiptBonds.Find(gridRow.ReceiptBondId)?.UpdateReconciled(gridRow.IsReconciled);

                if (gridRow.BillCashDetailId > 0)
                    UnitOfWork.BillCashDetails.Find(gridRow.BillCashDetailId)?.UpdateReconciled(gridRow.IsReconciled);

                if (gridRow.ReceiptCashDetailId > 0)
                    UnitOfWork.ReceiptCashDetails.Find(gridRow.ReceiptCashDetailId)?.UpdateReconciled(gridRow.IsReconciled);

                if (gridRow.BillBondDetailId > 0)
                    UnitOfWork.BillBondDetails.Find(gridRow.BillBondDetailId)?.UpdateReconciled(gridRow.IsReconciled);

                if (gridRow.ReceiptBondDetailId > 0)
                    UnitOfWork.ReceiptBondDetails.Find(gridRow.ReceiptBondDetailId)?.UpdateReconciled(gridRow.IsReconciled);

                if (gridRow.GovernmentBillDebtId > 0)
                    UnitOfWork.GovernmentBills.Find(gridRow.GovernmentBillDebtId)?.DebtPart.UpdateReconciled(gridRow.IsReconciled);

                if (gridRow.GovernmentBillCreditId > 0)
                    UnitOfWork.GovernmentBills.Find(gridRow.GovernmentBillCreditId)?.UpdateReconciled(gridRow.IsReconciled);

                if (gridRow.GovernmentCustodyId > 0)
                    UnitOfWork.GovernmentCustodies.Find(gridRow.GovernmentCustodyId)?.UpdateReconciled(gridRow.IsReconciled);

                if (gridRow.GovernmentCustodyDetailId > 0)
                    UnitOfWork.GovernmentCustodyDetails.Find(gridRow.GovernmentCustodyDetailId)?.UpdateReconciled(gridRow.IsReconciled);

                if (gridRow.PastSuspendedBondId > 0)
                    UnitOfWork.PastSuspendedBonds.Find(gridRow.PastSuspendedBondId)?.UpdateReconciled(gridRow.IsReconciled);
            }

            UnitOfWork.Complete(n => n.BankReconciliationReport_Edit);

           // model.ReconciliationGrid = ;
            return SuccessEdit();
        }

        //public bool CanselBound(BankReconciliationReportModel model)
        //{
        //    if (!HavePermission(ApplicationUser.Permissions.BankReconciliationReport_Edit))
        //        return Fail(RequestState.NoPermission);

        //    if (!ModelState.IsValid(model))
        //        return false;

        //    var selected = model.ReconciliationGrid;

        //    foreach (var gridRow in selected)
        //    {
        //        if (gridRow.BillBondId > 0)
        //        {
        //            var find = UnitOfWork.BillBonds.Find(gridRow.BillBondId);
        //            find?.UpdateCanseledType(gridRow.canseledType);
        //             canceledBondes = CanceledBondes
        //                                    .New(find.BondNumber.ToString(),
        //                                         model.AccountingManualId,
        //                                         find.Date,
        //                                         ApplicationUser.Id, DateTime.Now);
        //        }

        //        if (gridRow.ReceiptBondId > 0)
        //        {
        //            var find = UnitOfWork.ReceiptBonds.Find(gridRow.ReceiptBondId);
        //            find?.UpdateCanseledType(gridRow.canseledType);
        //            //UnitOfWork.ReceiptBonds.Add(find);
        //            UnitOfWork.Complete(n => n.BankReconciliationReport_Edit);
        //            canceledBondes = CanceledBondes
        //                                    .New(find.BondNumber.ToString(),
        //                                         model.AccountingManualId,
        //                                         find.Date,
        //                                         ApplicationUser.Id, DateTime.Now);
        //            UnitOfWork.CanceledBonds.Add(canceledBondes);
        //            UnitOfWork.Complete(n => n.BankReconciliationReport_Edit);
        //        }

        //        if (gridRow.BillCashDetailId > 0)
        //        {

        //            var find = UnitOfWork.BillCashDetails.Find(gridRow.BillCashDetailId);
        //            find?.UpdateCanseledType(gridRow.canseledType);

        //            //canceledBondes = CanceledBondes
        //            //                        .New(find.BondNumber.ToString(),
        //            //                             model.AccountingManualId,
        //            //                             find.,
        //            //                             ApplicationUser.Id, DateTime.Now);
        //        }

        //        if (gridRow.ReceiptCashDetailId > 0)
        //        {
        //            var find = UnitOfWork.ReceiptCashDetails.Find(gridRow.ReceiptCashDetailId);
        //            find?.UpdateCanseledType(gridRow.canseledType);
        //            //canceledBondes = CanceledBondes
        //            //                        .New(find.BondNumber.ToString(),
        //            //                             model.AccountingManualId,
        //            //                             find.Date,
        //            //                             ApplicationUser.Id, DateTime.Now);

        //        }

        //        if (gridRow.BillBondDetailId > 0)
        //        {
        //            var find = UnitOfWork.BillBondDetails.Find(gridRow.BillBondDetailId);
        //            find?.UpdateCanseledType(gridRow.canseledType);
        //            //canceledBondes = CanceledBondes
        //            //                        .New(find.BondNumber.ToString(),
        //            //                             model.AccountingManualId,
        //            //                             find.Date,
        //            //                             ApplicationUser.Id, DateTime.Now);

        //        }

        //        if (gridRow.ReceiptBondDetailId > 0)
        //        {
        //            var find = UnitOfWork.ReceiptBondDetails.Find(gridRow.ReceiptBondDetailId);
        //            find?.UpdateCanseledType(gridRow.canseledType);
        //            //canceledBondes = CanceledBondes
        //            //                        .New(find.BondNumber.ToString(),
        //            //                             model.AccountingManualId,
        //            //                             find.Date,
        //            //                             ApplicationUser.Id, DateTime.Now);

        //        }

        //        if (gridRow.GovernmentBillDebtId > 0)
        //        {
        //            var find = UnitOfWork.GovernmentBills.Find(gridRow.GovernmentBillDebtId);
        //            find?.DebtPart.UpdateCanseledType(gridRow.canseledType);
        //            canceledBondes = CanceledBondes
        //                .New(find.BondNumber.ToString(),
        //                     model.AccountingManualId,
        //                     find.Date,
        //                     ApplicationUser.Id, DateTime.Now);

        //        }

        //        if (gridRow.GovernmentBillCreditId > 0)
        //        {
        //            var find = UnitOfWork.GovernmentBills.Find(gridRow.GovernmentBillCreditId);
        //            find?.UpdateCanseledType(gridRow.canseledType);
        //            canceledBondes = CanceledBondes
        //                .New(find.BondNumber.ToString(),
        //                     model.AccountingManualId,
        //                     find.Date,
        //                     ApplicationUser.Id, DateTime.Now);
        //        }

        //        if (gridRow.GovernmentCustodyId > 0)
        //        {
        //            var find = UnitOfWork.GovernmentCustodies.Find(gridRow.GovernmentCustodyId);
        //            find?.UpdateCanseledType(gridRow.canseledType);
        //            canceledBondes = CanceledBondes
        //                .New(find.BondNumber.ToString(),
        //                     model.AccountingManualId,
        //                     find.Date,
        //                     ApplicationUser.Id, DateTime.Now);

        //        }

        //        if (gridRow.GovernmentCustodyDetailId > 0)
        //        {
        //            var find = UnitOfWork.GovernmentCustodyDetails.Find(gridRow.GovernmentCustodyDetailId);
        //            find?.UpdateCanseledType(gridRow.canseledType);
        //            //canceledBondes = CanceledBondes
        //            //    .New(find.BondNumber.ToString(),
        //            //         model.AccountingManualId,
        //            //         find.Date,
        //            //         ApplicationUser.Id, DateTime.Now);
        //        }


        //        if (gridRow.PastSuspendedBondId > 0)
        //        {
        //            var find =  UnitOfWork.PastSuspendedBonds.Find(gridRow.PastSuspendedBondId);
        //            find?.UpdateCanseledType(gridRow.canseledType);
        //            canceledBondes = CanceledBondes
        //                .New(find.BondNumber.ToString(),
        //                     model.AccountingManualId,
        //                     find.Date,
        //                     ApplicationUser.Id, DateTime.Now);
        //        }
        //    }
        //    //var canceledBondes = CanceledBondes.New(model2.BondNumber, model.AccountingManualId, model2.Date.ToDateTime(), ApplicationUser.Id, DateTime.Now);
        //    //UnitOfWork.CanceledBonds.Add(canceledBondes);
        //    UnitOfWork.Complete(n => n.BankReconciliationReport_Edit);

        //    return SuccessEdit();
        //}

        public void Refresh(BankReconciliationReportModel model)
        {
            
            model.ManualForm.Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks).ToGrid();
            model.ManualForm.SingleAnalyticalLevel = Settings.SingleAnalyticalLevel;

            model.DepositsAndExpensesWithoutNoticeGrid = UnitOfWork.ExpensesWithoutNotice.GetByBankAccountId(model.AccountingManualId).ToGrid();

            model.Statistics.DepositsAndExpensesWithoutNotice = UnitOfWork.ExpensesWithoutNotice.GetByBankAccountId(model.AccountingManualId, model.DateTo.ToDateTime())
                .Select(a => new DepositsAndExpensesWithoutNotice()
                {
                    Deposits = a.Deposits,
                    Expenses = a.Expenses,
                    ExpensesWithoutNoticeId = a.ExpensesWithoutNoticeId,
                    Month = a.MonthDate.FormatToString(),
                }).FirstOrDefault();

        }

        public bool Report(BankReconciliationReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;
            var expensesWithoutNotice = model.Statistics?.DepositsAndExpensesWithoutNotice;
            if (expensesWithoutNotice?.ExpensesWithoutNoticeId > 0)
            {
                UnitOfWork.ExpensesWithoutNotice.Find(expensesWithoutNotice.ExpensesWithoutNoticeId)
                .Modify(expensesWithoutNotice.Month.ToDateTime(), expensesWithoutNotice.Expenses??0, expensesWithoutNotice.Deposits??0);
            }
            else
            {
                var e = ExpensesWithoutNotice.New(model.DateTo.ToDateTime(), model.Statistics?.DepositsAndExpensesWithoutNotice?.Expenses ?? 0, model.Statistics?.DepositsAndExpensesWithoutNotice?.Deposits ?? 0, model.AccountingManualId);
                UnitOfWork.ExpensesWithoutNotice.Add(e);
            }
            UnitOfWork.Complete();
            model.GrandAccountName =
                UnitOfWork.AccountingManuals.GetGrandManualByChildId(model.AccountingManualId)?.Name;
           
            var reconciliationGrid = new List<ReconciliationGridRow>();

            var _canceledBondes = UnitOfWork.CanceledBondsTemp.GetApprovalToDate(model.DateTo.ToDateTime(),model.AccountingManualId).ToList();
            reconciliationGrid.AddRange(UnitOfWork.BillBonds
                .GetNonReconciled(model.DateTo.ToDateTime(), model.AccountingManualId)
                .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.ReceiptBonds
                .GetNonReconciled(model.DateTo.ToDateTime(), model.AccountingManualId)
                .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.BillCashDetails
                .GetNonReconciled(model.DateTo.ToDateTime(), model.AccountingManualId)
                .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.ReceiptCashDetails
                .GetNonReconciled(model.DateTo.ToDateTime(), model.AccountingManualId)
                .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.BillBondDetails
               .GetNonReconciled(model.DateTo.ToDateTime(), model.AccountingManualId)
               .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.ReceiptBondDetails
               .GetNonReconciled(model.DateTo.ToDateTime(), model.AccountingManualId)
               .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.GovernmentBills
               .GetNonReconciledCredit(model.DateTo.ToDateTime(), model.AccountingManualId)
               .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.GovernmentBills
               .GetNonReconciledDebt(model.DateTo.ToDateTime(), model.AccountingManualId)
               .ToDebtReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.GovernmentCustodies
               .GetNonReconciled(model.DateTo.ToDateTime(), model.AccountingManualId)
               .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.GovernmentCustodyDetails
               .GetNonReconciled(model.DateTo.ToDateTime(), model.AccountingManualId)
               .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.EntryDetails
              .GetNonReconciled(model.DateTo.ToDateTime(), model.AccountingManualId)
              .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.PastSuspendedBonds
               .GetNonReconciled(model.DateTo.ToDateTime(), model.AccountingManualId)
               .Where(x => !_canceledBondes.Any(e => e.BondNumber.Equals(x.BondNumber)))
               .ToReconciliationGrid());
            
            model.ReconciliationGrid = reconciliationGrid;
            var bankReconciliation = UnitOfWork.BankReconciliations.GetLastDurationBalance(model.DateTo.ToDateTime(),model.AccountingManualId);
            model.Statistics.BookBalance = bankReconciliation?.LastDurationBalance ?? 0;
            model.ManualForm.Balance = UnitOfWork.AccountingManuals.GetTreasuryBalance(model.AccountingManualId, model.DateTo.ToDateTime()).Net;
            var grid = model.ReconciliationGrid.Where(d => d.IsReconciled);
            return true;
        }

        public bool Search(BankReconciliationReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            model.GrandAccountName =
                UnitOfWork.AccountingManuals.GetGrandManualByChildId(model.AccountingManualId)?.Name;
            var _canceledBondes = UnitOfWork.CanceledBondsTemp.GetAll().ToList();
            var reconciliationGrid = new List<ReconciliationGridRow>();

            reconciliationGrid.AddRange(UnitOfWork.BillBonds
                .GetBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.AccountingManualId)
                .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.ReceiptBonds
                .GetBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.AccountingManualId)
                .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.BillCashDetails
                .GetBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.AccountingManualId)
                .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.ReceiptCashDetails
                .GetBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.AccountingManualId)
                .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.BillBondDetails
              .GetBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.AccountingManualId)
              .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.ReceiptBondDetails
             .GetBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.AccountingManualId)
             .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.GovernmentBills
             .GetCreditBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.AccountingManualId)
             .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.GovernmentBills
                .GetDebtBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.AccountingManualId)
                .ToDebtReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.GovernmentCustodies
             .GetBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.AccountingManualId)
             .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.GovernmentCustodyDetails
             .GetBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.AccountingManualId)
             .ToReconciliationGrid());

            reconciliationGrid.AddRange(UnitOfWork.PastSuspendedBonds
             .GetBy( model.DateTo.ToDateTime(), model.AccountingManualId)
              .Where(x => !_canceledBondes.Any(e => e.BondNumber.Equals(x.BondNumber) && e.CancelDate < model.DateTo.ToDateTime() && e.Aprovel))
             .ToReconciliationGrid());

            model.ReconciliationGrid = reconciliationGrid;
            //model.DepositsAndExpensesWithoutNotice = UnitOfWork.ExpensesWithoutNotice.GetByBankAccountId(model.AccountingManualId);
            decimal d = (decimal)5.5;
            model.DepositsAndExpensesWithoutNotice = new DepositsAndExpensesWithoutNotice()
            {
                Expenses = d,
                Deposits=d,
            };
            
            return true;
        }

        public bool Delete(BankReconciliationReportModel model, int id)
        {
            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var canceledExpenses = UnitOfWork.ExpensesWithoutNotice.Find(id);

            if (canceledExpenses == null)
                return Fail(RequestState.NotFound);

            //if (canceledBonds.IsReconciled && model.Confirm == false)
            //{
            //    model.Confirm = true;
            //    return Fail(Messages.PastSuspendedBondIsReconciled);
            //}

            UnitOfWork.ExpensesWithoutNotice.Remove(canceledExpenses);
            UnitOfWork.Complete();
            return true;
        }
    }
}
