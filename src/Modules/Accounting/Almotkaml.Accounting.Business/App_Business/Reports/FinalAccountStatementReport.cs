using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.App_Business.Reports
{
    public sealed class FinalAccountStatementReport : Business, IFinalAccountStatementReport
    {
        internal FinalAccountStatementReport(Accounting accounting)
            : base(accounting)
        {
        }
        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.FinalAccountStatement && permission;

        public FinalAccountReportModel Prepare()
        {
            if (!HavePermission())
                return Null<FinalAccountReportModel>(RequestState.NoPermission);

            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();

            return new FinalAccountReportModel()
            {
                DateFrom = ApplicationUser.BeginOfYear.FormatToString(),
                DateTo = ApplicationUser.EndOfYear.FormatToString(),
                BaseAccounts = UnitOfWork.AccountingManuals.GetManualsWithLevels(accountingLevel).ToList(),
                BankAccountList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
            };
        }

        public bool View(FinalAccountReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var bankAccount = UnitOfWork.AccountingManuals.Find(model.BankAccountId);//.FirstOrDefault(b=>b.AccountingManualId==model.BankAccountId);
            model.BankAccount = bankAccount.Name;
            model.BankAccountFirstDebt = UnitOfWork.AccountingManuals.GetTreasuryBalance(model.BankAccountId, model.DateFrom.ToDateTime()).Net; //bankAccount.GetFirstDurationTotalDebt(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());

           // model.BankAccountFirstCredit = bankAccount.GetFirstDurationTotalCredit(model.DateFrom.ToDateTime(),model.DateTo.ToDateTime());
            
           // var accountManualList = UnitOfWork.AccountingManuals.GetWithChildsAndEntries(model.BankAccountId, model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()).OrderBy(e => e.Number);

            model.BaseAccount = UnitOfWork.AccountingManuals.Find(model.BaseAccountId)?.Name;

            var grid = new List<FinalAccountGridRow>();

            grid.AddRange( UnitOfWork.GovernmentBills
                .GetCreditBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.BankAccountId).ToFinalGrid());
            
            grid.AddRange(UnitOfWork.GovernmentBills
                .GetCreditBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.BankAccountId).ToStampGrid());

            grid.AddRange(UnitOfWork.GovernmentBills
               .GetCreditBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.BankAccountId).ToTaxGrid());

            grid.AddRange(UnitOfWork.GovernmentBills
                .GetDebtBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.BankAccountId).ToDebtFinalGrid());

            grid.AddRange(UnitOfWork.GovernmentCustodies
                .GetBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.BankAccountId).ToFinalGrid());

            grid.AddRange(UnitOfWork.Revenues
                .GetBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.BankAccountId).ToFinalGrid());

            var gr = grid.OrderBy(g => g.AccountId).GroupBy(g => g.AccountId)
                .Select(f => new FinalAccountGridRow
                {
                    AccountName = f.First().AccountName,
                    Number = f.First().Number,
                    DebtBalance = f.Sum(a => a.DebtBalance),
                    AccountId = f.Key,
                    CridtBalance = f.Sum(a => a.CridtBalance),
                    BaseAccountId = UnitOfWork.AccountingManuals.GetGrandManualByChildId(f.Key)?.AccountingManualId??0,
                    BaseAccount = UnitOfWork.AccountingManuals.GetGrandManualByChildId(f.Key)?.Name,
                });
            
            

            model.FinalAccountGrid = gr.OrderBy(g=>g.BaseAccountId);

            return true;
        }

    }
}