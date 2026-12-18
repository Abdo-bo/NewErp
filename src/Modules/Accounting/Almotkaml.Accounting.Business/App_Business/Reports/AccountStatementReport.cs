using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Almotkaml.Accounting.Business.App_Business.Reports
{
    public sealed class AccountStatementReport : Business, IAccountStatementReport
    {
        internal AccountStatementReport(Accounting accounting)
            : base(accounting)
        {
        }


        public AccountStatementReportModel Custodies()
        {
            if (!ApplicationUser.Permissions.CustodiesAccountStatement)
                return Null<AccountStatementReportModel>(RequestState.NoPermission);

            return new AccountStatementReportModel()
            {
                DateTo = ApplicationUser.NowDate.FormatToString(),
                DateFrom = ApplicationUser.BeginOfMonth.FormatToString(),
                RevenuesAndExpenses = RevenuesAndExpenses.Both,
                ManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Custodies).ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },
            };
        }

        public AccountStatementReportModel Entries()
        {
            if (!ApplicationUser.Permissions.EntriesAccountStatement)
                return Null<AccountStatementReportModel>(RequestState.NoPermission);

            return new AccountStatementReportModel()
            {
                DateTo = ApplicationUser.NowDate.FormatToString(),
                DateFrom = ApplicationUser.BeginOfMonth.FormatToString(),
                RevenuesAndExpenses = RevenuesAndExpenses.Both,
                ManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },
            };
        }

        public bool Entries(AccountStatementReportModel model)
        {
            if (!ApplicationUser.Permissions.EntriesAccountStatement)
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var entryDetails = UnitOfWork.EntryDetails
                .GetDetailsByManualId(model.AccountingManualId, model.GetDateFrom(), model.GetDateTo())
                .ToList().OrderBy(a=>a.Entry.Date);
            var first = true;

            var accountingManual = UnitOfWork.AccountingManuals.Find(model.AccountingManualId);

            if (accountingManual == null)
                return ModelState.AddError(m => model.AccountingManualId, Messages.AccountingManualNotFound);

            var transferedBalance = UnitOfWork.EntryDetails
                .GetTransferedBalanceForManual(model.AccountingManualId, model.GetDateFrom()) + accountingManual.Balance;

             var grid = new HashSet<AccountStatementReportGridRow>();
            decimal previousBalance = 0;
            if(accountingManual.Balance == 0)
            {
            }
            else
            {
                if (Convert.ToString( accountingManual.DebtOrCredit)!="Debt")
                {
                    var row = new AccountStatementReportGridRow()
                    {
                        AccountingManualName = accountingManual.Name,
                        AccountingManualNumber = accountingManual.Number,
                        TotalCredit = accountingManual.Balance,
                        Balance = accountingManual.Balance,
                        Statement = "رصيد أول المدة"
                    };
                        grid.Add(row);

               
                }
                else
                {
                    var row = new AccountStatementReportGridRow()
                    {
                        AccountingManualName = accountingManual.Name,
                        AccountingManualNumber = accountingManual.Number,
                        TotalDebt = accountingManual.Balance,
                        Balance = accountingManual.Balance,
                        Statement="رصيد أول المدة"
                    };
                        grid.Add(row);

                
                }
            }
            foreach (var detail in entryDetails)
            {
                var row = new AccountStatementReportGridRow()
                {
                    AccountingManualName = detail.AccountingManual.Name,
                    AccountingManualNumber = detail.AccountingManual.Number,
                    Number = detail.Entry.Number,
                    BalanceTransfer = transferedBalance,
                    Balance = first
                        ? transferedBalance + detail.Debt - detail.Credit
                        : previousBalance + detail.Debt - detail.Credit,
                    TotalCredit = detail.Credit,
                    TotalDebt = detail.Debt,
                    DocumentNumber = detail.DocumentNumber,
                    CostCenterName = detail.GetCostCenterName(),
                    Notes = detail.Notes,
                    Date = detail.Entry.Date.FormatToString(),
                    Statement = detail.Entry.Statement,
                    //BondNumber = detail.Entry.
                };

                grid.Add(row);
                first = false;
                previousBalance = row.Balance;
            }

            model.Grid = grid;

            return true;
        }
        public bool Entries(TrialBalanceReportModel model)
        {
            if (!ApplicationUser.Permissions.EntriesAccountStatement)
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var entryDetails = UnitOfWork.EntryDetails
                .GetDetailsByManualId(model.AccountingManualId??0, model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
                .ToList();
            var first = true;

            var accountingManual = UnitOfWork.AccountingManuals.Find(model.AccountingManualId);

            if (accountingManual == null)
                return ModelState.AddError(m => model.AccountingManualId, Messages.AccountingManualNotFound);

            var transferedBalance = UnitOfWork.EntryDetails
                .GetTransferedBalanceForManual(model.AccountingManualId??0, model.DateFrom.ToDateTime()) + accountingManual.Balance;

            var grid = new HashSet<AccountStatementReportGridRow>();
            decimal previousBalance = 0;

            foreach (var detail in entryDetails)
            {
                var row = new AccountStatementReportGridRow()
                {
                    AccountingManualName = detail.AccountingManual.Name,
                    AccountingManualNumber = detail.AccountingManual.Number,
                    Number = detail.Entry.Number,
                    BalanceTransfer = transferedBalance,
                    Balance = first
                        ? transferedBalance + detail.Debt - detail.Credit
                        : previousBalance + detail.Debt - detail.Credit,
                    TotalCredit = detail.Credit,
                    TotalDebt = detail.Debt,
                    DocumentNumber = detail.DocumentNumber,
                    CostCenterName = detail.GetCostCenterName(),
                    Notes = detail.Notes,
                    Date = detail.Entry.Date.FormatToString(),
                    Statement = detail.Entry.Statement,
                    //BondNumber = detail.Entry.
                    LevelId = accountingManual.AccountingLevelId
                };

                grid.Add(row);
                first = false;
                previousBalance = row.Balance;
            }

            model.LedgerGrid = grid;

            return true;
        }

        public AccountStatementReportModel BankAndTreasury()
        {
            if (!ApplicationUser.Permissions.BankAndTreasuryAccountStatement)
                return Null<AccountStatementReportModel>(RequestState.NoPermission);

            var model= new AccountStatementReportModel()
            {
                DateTo = ApplicationUser.NowDate.FormatToString(),
                DateFrom = ApplicationUser.BeginOfMonth.FormatToString(),
                RevenuesAndExpenses = RevenuesAndExpenses.Both,
                ManualForm =
                {
                    //Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                   // Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks).ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel
                },
            };

            var grid2 = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks).ToGrid();
            var grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Treasuries).ToGrid();
            grid2.AddRange(grid);
            model.ManualForm.Grid = grid2;
            return model;
        }

        public bool BankAndTreasury(AccountStatementReportModel model)
        {
            if (!ApplicationUser.Permissions.BankAndTreasuryAccountStatement)
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var accountingManual = UnitOfWork.AccountingManuals.GetManualStatements(model.AccountingManualId);

            if (accountingManual == null)
                return ModelState.AddError(m => model.AccountingManualId, Messages.AccountingManualNotFound);

            var statements = accountingManual.GetAccountStatements()
                .Where(s => s.Date.Date >= model.GetDateFrom() && s.Date.Date <= model.GetDateTo())
                .OrderBy(s => s.Date).ThenBy(s => s.Number);

            var transferedBalance = UnitOfWork.EntryDetails
                .GetTransferedBalanceForManual(model.AccountingManualId, model.GetDateFrom()) + accountingManual.Balance;

            var grid = new HashSet<AccountStatementReportGridRow>();
            decimal previousBalance = 0;
            var first = true;

            foreach (var statement in statements)
            {
                var row = new AccountStatementReportGridRow()
                {
                    AccountingManualName = statement.AccountingManualName,
                    AccountingManualNumber = statement.AccountingManualNumber,
                    Number = statement.Number,
                    BalanceTransfer = transferedBalance,
                    Balance = first
                        ? transferedBalance + statement.TotalDebt - statement.TotalCredit
                        : previousBalance + statement.TotalDebt - statement.TotalCredit,
                    TotalCredit = statement.TotalCredit,
                    TotalDebt = statement.TotalDebt,
                    DocumentNumber = statement.DocumentNumber,
                    CostCenterName = statement.CostCenterName,
                    Notes = statement.Notes,
                    Date = statement.Date.FormatToString(),
                    Statement = statement.Description,
                    BondNumber = statement.BondNumber,
                    Value = statement.Value,
                    AuthorizationNumber = statement.AuthorizationNumber,
                    ExchangeRate = statement.ExchangeRate,
                };

                grid.Add(row);
                first = false;
                previousBalance = row.Balance;
            }

            var entryDetails = UnitOfWork.EntryDetails
                .GetDetailsByManualId(model.AccountingManualId, model.GetDateFrom(), model.GetDateTo(), EntryType.Manual)
                .ToList();

            foreach (var detail in entryDetails)
            {
                var row = new AccountStatementReportGridRow()
                {
                    AccountingManualName = detail.AccountingManual.Name,
                    AccountingManualNumber = detail.AccountingManual.Number,
                    Number = detail.Entry.Number,
                    BalanceTransfer = transferedBalance,
                    Balance = first
                        ? transferedBalance + detail.Debt - detail.Credit
                        : previousBalance + detail.Debt - detail.Credit,
                    TotalCredit = detail.Credit,
                    TotalDebt = detail.Debt,
                    DocumentNumber = detail.DocumentNumber,
                    CostCenterName = detail.GetCostCenterName(),
                    Notes = detail.Notes,
                    Date = detail.Entry.Date.FormatToString(),
                    Statement = detail.Entry.Statement,
                };

                //grid.Add(row);
                first = false;
                previousBalance = row.Balance;
            }

            model.Grid = grid.OrderBy(g => g.Date);

            return true;
        }

        public AuthorizationReportModel Authorizations()
        {
            if (!ApplicationUser.Permissions.AuthorizationsAccountStatement)
                return Null<AuthorizationReportModel>(RequestState.NoPermission);

            return new AuthorizationReportModel()
            {
                DateTo = ApplicationUser.NowDate.FormatToString(),
                DateFrom = ApplicationUser.BeginOfMonth.FormatToString(),
            };
        }

        public bool Authorizations(AuthorizationReportModel model)
        {
            if (!ApplicationUser.Permissions.AuthorizationsAccountStatement)
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var first = true;

            var statements = UnitOfWork.Authorizations
                .GetByAuthorizationNumber(model.AuthorizationNumber, model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
                .Where(s => s.Date.Date >= model.DateFrom.ToDateTime() && s.Date.Date <= model.DateTo.ToDateTime())
                .OrderBy(s => s.Date).ThenBy(s => s.Number);

            var transferedBalance = UnitOfWork.Authorizations
                .GetAuthorizationNumberBalance(model.AuthorizationNumber, model.DateFrom.ToDateTime());

            var grid = new HashSet<AuthorizationReportGridRow>();
            decimal previousBalance = 0;

            foreach (var statement in statements)
            {
                var row = new AuthorizationReportGridRow()
                {
                    AccountingManualName = statement.AccountingManualName,
                    AccountingManualNumber = statement.AccountingManualNumber,
                    Number = statement.Number,
                    BalanceTransfer = transferedBalance,
                    Balance = first
                        ? transferedBalance - statement.TotalDebt + statement.TotalCredit
                        : previousBalance - statement.TotalDebt + statement.TotalCredit,
                    TotalCredit = statement.TotalDebt, // don't touch
                    TotalDebt = statement.TotalCredit, // don't touch
                    DocumentNumber = statement.DocumentNumber,
                    CostCenterName = statement.CostCenterName,
                    Notes = statement.Notes,
                    Date = statement.Date.FormatToString(),
                    Statement = statement.Description,
                    BondNumber = statement.BondNumber,
                    Value = statement.Value,
                    ExchangeRate = statement.ExchangeRate,
                };

                grid.Add(row);
                first = false;
                previousBalance = row.Balance;
            }

            model.Grid = grid;

            return true;
        }

        public AccountStatementReportModel CostCenters()
        {
            if (!ApplicationUser.Permissions.EntriesAccountStatement)
                return Null<AccountStatementReportModel>(RequestState.NoPermission);

            return new AccountStatementReportModel()
            {
                DateTo = ApplicationUser.NowDate.FormatToString(),
                DateFrom = ApplicationUser.BeginOfMonth.FormatToString(),
                CostCenterGrid = UnitOfWork.CostCenters.GetAll().ToGrid()
            };
        }

        public bool CostCenters(AccountStatementReportModel model)
        {
            if (!ApplicationUser.Permissions.CostCentersAccountStatement)
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var entryDetails = UnitOfWork.CostCenters
                .GetDetailsByCostCenterId(model.CostCenterId, model.GetDateFrom(), model.GetDateTo())
                .ToList();
            var first = true;

            var costCenter = UnitOfWork.CostCenters.Find(model.CostCenterId);

            if (costCenter == null)
                return ModelState.AddError(m => model.CostCenterId, Messages.CostCenterNotFound);

            var transferedBalance = UnitOfWork.CostCenters
                .GetTransferedBalanceForCostCenter(model.CostCenterId, model.GetDateFrom());

            var grid = new HashSet<AccountStatementReportGridRow>();
            decimal previousBalance = 0;

            foreach (var detail in entryDetails)
            {
                var row = new AccountStatementReportGridRow()
                {
                    AccountingManualName = detail.AccountingManual.Name,
                    AccountingManualNumber = detail.AccountingManual.Number,
                    Number = detail.Entry.Number,
                    BalanceTransfer = transferedBalance,
                    Balance = first
                        ? transferedBalance + detail.Debt - detail.Credit
                        : previousBalance + detail.Debt - detail.Credit,
                    TotalCredit = detail.Credit,
                    TotalDebt = detail.Debt,
                    DocumentNumber = detail.DocumentNumber,
                    CostCenterName = detail.CostCenter.Code,
                    Notes = detail.Notes,
                    Date = detail.Entry.Date.FormatToString(),
                    Statement = detail.Entry.Statement,
                };

                grid.Add(row);
                first = false;
                previousBalance = row.Balance;
            }

            model.Grid = grid;
            return true;
        }

        public GovernmentAuthorizationReportModel GovernmentAuthorizations()
        {
            if (!ApplicationUser.Permissions.GovernmentAuthorizationsAccountStatement)
                return Null<GovernmentAuthorizationReportModel>(RequestState.NoPermission);

            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();

            return new GovernmentAuthorizationReportModel()
            {
                DateTo = ApplicationUser.NowDate.FormatToString(),
                DateFrom = ApplicationUser.BeginOfMonth.FormatToString(),
                ManualForm =
                {
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                },
                BaseAccountsList = UnitOfWork.AccountingManuals
                    .GetManualsWithLevels(accountingLevel)
                    .ToList()
            };
        }

        public void Refresh(GovernmentAuthorizationReportModel model)
        {
            if (model.BaseAccountId == null || model.BaseAccountId <= 0)
            {
                model.ManualForm.Grid.Clear();
                model.AuthorizationList = new HashSet<AuthorizationListItem>();
                return;
            }

            model.ManualForm.Grid = UnitOfWork.AccountingManuals
                .GetChildrenFromManual(model.BaseAccountId.Value)
                .ToGrid();

            model.AuthorizationList = UnitOfWork.Authorizations
                .GetByYear(model.BaseAccountId.Value, ApplicationUser.Year)
                .ToList();
        }

        public bool GovernmentAuthorizations(GovernmentAuthorizationReportModel model)
        {
            if (!ApplicationUser.Permissions.GovernmentAuthorizationsAccountStatement)
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            model.ReportGrid.Clear();

            var authorizationSearchDto = new AuthorizationSearchDto()
            {
                DateTo = model.DateTo.ToDateTime(),
                DateFrom = model.DateFrom.ToDateTime(),
                AccountingManualId = model.AccountingManualId ?? 0,
                AuthorizationId = model.AuthorizationId ?? 0
            };
            //
            if (model.SingleAccountAuthorizationRequested)
                model.FirstBalance = UnitOfWork.AuthorizationTransfers
                    .GetTransferedBalance(authorizationSearchDto.GetForFirstPeriodBalance);
            //
            foreach (var reportDto in UnitOfWork.AuthorizationTransfers.GetReport(authorizationSearchDto))
            {
                var row = new GovernmentAuthorizationReportGridRow(model)
                {
                    Date = reportDto.Date.FormatToString(),
                    Value = reportDto.Value,
                    Statement = reportDto.Statement,
                    DocumentNumber = reportDto.DocumentNumber,
                    AuthorizationNumber = reportDto.AuthorizationNumber,
                    AccountName = reportDto.AccountName,
                    AccountNumber = reportDto.AccountNumber,
                    OtherAccountName = reportDto.OtherAccountName,
                    OtherAccountNumber = reportDto.OtherAccountNumber,
                    OtherAuthorizationNumber = reportDto.OtherAuthorizationNumber,
                };
                row.SetBalance();
                model.ReportGrid.Add(row);
            }

            return true;
        }

        public GovernmentAuthorizationBalanceModel GovernmentAuthorizationsBalance()
        {
            if (!ApplicationUser.Permissions.GovernmentAuthorizationsBalance)
                return Null<GovernmentAuthorizationBalanceModel>(RequestState.NoPermission);

            var accountingLevel = UnitOfWork.AccountingLevel.GetFirstLevel();

            return new GovernmentAuthorizationBalanceModel()
            {
                //add by ali alherbade 31-10-2019
                DateTo = ApplicationUser.EndOfYear.FormatToString(),
                DateFrom = ApplicationUser.BeginOfYear.FormatToString(),
                //
                BaseAccounts = UnitOfWork.AccountingManuals
                    .GetManualsWithLevels(accountingLevel)
                    .ToList(),

                ManualForm =
                {
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                },
            };
        }

        public void Refresh(GovernmentAuthorizationBalanceModel model)
        {
            if (model.BaseAccountId == null || model.BaseAccountId <= 0)
            {
                model.ManualForm.Grid.Clear();
                model.AuthorizationList = new HashSet<AuthorizationListItem>();
                return;
            }

            model.ManualForm.Grid = UnitOfWork.AccountingManuals
                .GetChildrenFromManual(model.BaseAccountId.Value)
                .ToGrid();

            model.AuthorizationList = model.BaseAccountId > 0
                ? UnitOfWork.Authorizations.GetByYear(model.BaseAccountId.Value, ApplicationUser.Year)
                .ToList()
                : new HashSet<AuthorizationListItem>();

            ///
           
        }

        public bool GovernmentAuthorizationsBalance(GovernmentAuthorizationBalanceModel model)
        {
            if (!ApplicationUser.Permissions.GovernmentAuthorizationsBalance)
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            // add by ali alhrebade 31-10-2019
            var _lastMonth = (model.DateFrom.ToDateTime().Month  - 1);
            var _day = DateTime.DaysInMonth(ApplicationUser.Year, _lastMonth == 0 ? 1 : _lastMonth);
            var LastMonth = ApplicationUser.SetDate(ApplicationUser.Year, _lastMonth == 0 ? 1 : _lastMonth, _day);
           
            //----------------
            var BeginThisMonth = ApplicationUser.SetDate(ApplicationUser.Year,model.DateFrom.ToDateTime().Month,1);
       
            var EndThisMonth = ApplicationUser.SetDate(ApplicationUser.Year, model.DateTo.ToDateTime().Month, model.DateTo.ToDateTime().Day);
            var month = model.DateTo.ToDateTime().Month;
            //

            var baseAuthorization = UnitOfWork.Authorizations
                .GetBaseAuthorizationWithDetails(model.BaseAccountId.Value, ApplicationUser.Year);

            if (baseAuthorization == null)
                return Fail(RequestState.NotFound);

            if (model.AuthorizationId != null && model.AuthorizationId > 0 && model.AccountingManualId > 0)
            {
                model.ReportGrid = baseAuthorization.BaseAuthorizationDetails.Where(d => d.AccountId == model.AccountingManualId)
                    .Select(d => new GovernmentAuthorizationBalanceGridRow()
                    {
                        AccountNumber = d.Account?.Number,
                        AccountName = d.Account?.Name,
                        //ParentNumber = d.Account?.AccountingManualId,
                        //Parent = d.Account?.AccountingManuals?.FirstOrDefault().Name,
                        Columns = d.AuthorizationDetails
                            .Where(dd => dd.AuthorizationId == model.AuthorizationId)
                            .Select(dd => new AuthorizationBalanceColumn()
                            {
                                AuthorizationNumber = dd.Authorization?.Number,
                                Balance = UnitOfWork.AuthorizationTransfers
                                    .GetRemainingBalanceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year),
                                SpentBalance = UnitOfWork.AuthorizationTransfers
                                    .GetSpentBalanceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year),
                                NowBalance = UnitOfWork.AuthorizationTransferDetails.GetFirstBalaceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year),
                            }).AsIList()
                    })
                    .AsIList();
            }

            else   if (model.AuthorizationId != null && model.AuthorizationId > 0)
                model.ReportGrid = baseAuthorization.BaseAuthorizationDetails
                    .Select(d => new GovernmentAuthorizationBalanceGridRow()
                    {
                        AccountNumber = d.Account?.Number,
                        AccountName = d.Account?.Name,
                        Columns = d.AuthorizationDetails
                            .Where(dd => dd.AuthorizationId == model.AuthorizationId)
                            .Select(dd => new AuthorizationBalanceColumn()
                            {
                                AuthorizationNumber = dd.Authorization?.Number,
                                Balance = UnitOfWork.AuthorizationTransfers
                                    .GetRemainingBalanceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year),
                                SpentBalance = UnitOfWork.AuthorizationTransfers
                                    .GetSpentBalanceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year),
                                NowBalance = UnitOfWork.AuthorizationTransfers
                                    .GetFirstBalaceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year),
                            }).AsIList(),
                        // add by ali alherbade 30-10-2019 ÇáãíÒÇäíÉ ÇáÚÇãÉ
                        Generalbudget = d.AuthorizationDetails
                            .Where(dd => dd.AuthorizationId == model.AuthorizationId)
                            .Select(dd => new GeneralbudgetModel()
                            {
                                AuthorizationNumber = dd.Authorization?.Number,
                               
                                Value = UnitOfWork.AuthorizationTransferDetails
                                    .GetNowBalaceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year),
                                SpentBalanceToLastMonth = UnitOfWork.AuthorizationTransfers
                                    .GetSpentBalanceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year,
                                    model.DateFrom.ToDateTime(), LastMonth),
                                SpentBalanceForThisMonth = UnitOfWork.AuthorizationTransfers
                                    .GetSpentBalanceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year,
                                    BeginThisMonth,EndThisMonth),
                                NowBalance = UnitOfWork.AuthorizationTransferDetails
                                    .GetFirstBalaceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year),
                            }).OrderBy(c => c.AccountNumber).AsIList(),
                        ////

                    })
                    .OrderBy(c => c.AccountNumber).AsIList();
            else
                model.ReportGrid = baseAuthorization.BaseAuthorizationDetails
                    .Select(d => new GovernmentAuthorizationBalanceGridRow()
                    {
                        AccountNumber = d.Account?.Number,
                        AccountName = d.Account?.Name,
                        Columns = d.AuthorizationDetails
                            .Select(dd => new AuthorizationBalanceColumn()
                            {
                                AuthorizationNumber = dd.Authorization?.Number,
                                Balance = UnitOfWork.AuthorizationTransferDetails
                                    .GetRemainingBalanceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year),
                                SpentBalance = UnitOfWork.AuthorizationTransfers
                                    .GetSpentBalanceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year),
                                NowBalance = UnitOfWork.AuthorizationTransferDetails.GetFirstBalaceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year),
                            }).AsIList(),
                        Generalbudget = d.AuthorizationDetails
                            .Select(dd => new GeneralbudgetModel()
                            {
                                AuthorizationNumber = dd.Authorization?.Number,

                                Value = UnitOfWork.AuthorizationTransferDetails
                                    .GetTotalBalanceForAccount(d.AccountId, ApplicationUser.Year, month),
                                SpentBalanceToLastMonth = UnitOfWork.AuthorizationTransfers
                                    .GetSpentBalanceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year,
                                    model.DateFrom.ToDateTime(), LastMonth),
                                SpentBalanceForThisMonth = UnitOfWork.AuthorizationTransfers
                                    .GetSpentBalanceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year,
                                    BeginThisMonth, EndThisMonth),
                                NowBalance = UnitOfWork.AuthorizationTransferDetails
                                    .GetFirstBalaceForAccount(d.AccountId, dd.AuthorizationId, ApplicationUser.Year),
                            }).OrderBy(c => c.AccountNumber).AsIList(),
                    })
                     .OrderBy(c => c.AccountNumber).AsIList();

            return true;
        }

        // add by ali alherbade 27-10-2019
        //public IEnumerable<BaseAuthorization> GetBaseAuthorizationWithDetailsManualForm(int accountingManualId, int accountId, int year)
        //{
        //    var baseAuthorization = UnitOfWork.Authorizations
        //        .GetBaseAuthorizationWithDetails(accountingManualId, year);
        //    IEnumerable<BaseAuthorization> s;
        //    foreach (var item in baseAuthorization.BaseAuthorizationDetails.Where(s=> s.AccountId == accountId))
        //    {

        //    }
        //}


        //
    }
}