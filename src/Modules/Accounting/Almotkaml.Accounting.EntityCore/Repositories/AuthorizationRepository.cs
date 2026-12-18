using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public sealed class AuthorizationRepository : Repository<BaseAuthorization>, IAuthorizationRepository
    {
        private AccountingDbContext Context { get; }

        internal AuthorizationRepository(AccountingDbContext context, UnitOfWork unitOfWork)
            : base(context)
        {
            Context = context;
        }


        public IEnumerable<BaseAuthorization> GetByYear(int year) => Context.BaseAuthorizations
            .Where(a => a.Year == year);

        public IEnumerable<Authorization> GetByYear(int baseAccountId, int year) => Context.Authorizations
            .Where(a => a.BaseAuthorization.Year == year && a.BaseAuthorization.BaseAccountId == baseAccountId);

        public BaseAuthorization GetByAccountAndYear(int accountingManualId, int year)
            => Context.BaseAuthorizations
                .Include(a => a.Authorizations)
                .ThenInclude(d => d.AuthorizationDetails)
                .Include(a => a.BaseAuthorizationDetails)
                .FirstOrDefault(a => a.Year == year && a.BaseAccountId == accountingManualId);

        public BaseAuthorization GetBaseAuthorizationWithDetails(int accountingManualId, int year)
            => Context.BaseAuthorizations
                .Include(a => a.Authorizations)
                .ThenInclude(d => d.AuthorizationDetails)
                .Include(a => a.BaseAuthorizationDetails)
                .ThenInclude(d => d.Account)
                .FirstOrDefault(a => a.Year == year && a.BaseAccountId == accountingManualId );
        


        public bool BaseAuthorizationIsUsed(BaseAuthorization baseAuthorization)
            => BaseAuthorizationIsUsed(baseAuthorization.BaseAuthorizationId);

        public bool BaseAuthorizationIsUsed(int baseAuthorizationId)
            => Context.Authorizations.Any(a => a.BaseAuthorizationId == baseAuthorizationId);

        public bool AuthorizationIsUsed(int authorizationId)
        {
            var authorization = Context.Authorizations.Find(authorizationId);
            var monthTo = authorization?.MonthTo;

            if (monthTo != null && Context.Authorizations
                .Any(a => a.MonthTo > monthTo.Value && a.BaseAuthorizationId == authorization.BaseAuthorizationId))
                return true;

            if (Context.GovernmentBills.Any(g => g.AuthorizationId == authorizationId))
                return true;

            if (Context.GovernmentCustodyDetails.Any(g => g.AuthorizationId == authorizationId))
                return true;

            return Context.AuthorizationTransfers
                .Any(
                    g =>
                        g.AuthorizationDetailFrom.AuthorizationId == authorizationId ||
                        g.AuthorizationDetailTo.AuthorizationId == authorizationId);
        }

        public bool AuthorizationIsUsed(Authorization authorization)
            => AuthorizationIsUsed(authorization.AuthorizationId);

        public void Remove(Authorization authorization)
            => Context.Authorizations.Remove(authorization);


        public IEnumerable<AccountStatement> GetByAuthorizationNumber(string authorizationNumber, DateTime dateFrom,
            DateTime dateTo)
        {
            if (string.IsNullOrWhiteSpace(authorizationNumber))
                return new HashSet<AccountStatement>();

            var statements = new List<AccountStatement>();

            statements.AddRange(Context.BillBondDetails
                .Include(d => d.BillBond)
                .Where(
                    d =>
                        d.AuthorizationNumber == authorizationNumber
                        && d.BillBond.Date.Date >= dateFrom.Date
                        && d.BillBond.Date.Date <= dateTo.Date
                )
                .Select(d => d.GetStatement()));

            statements.AddRange(Context.BillCashDetails
                .Include(d => d.BillCash)
                .Where(
                    d =>
                        d.AuthorizationNumber == authorizationNumber
                        && d.BillCash.Date.Date >= dateFrom.Date
                        && d.BillCash.Date.Date <= dateTo.Date
                )
                .Select(d => d.GetStatement()));

            statements.AddRange(Context.ReceiptBondDetails
                .Include(d => d.ReceiptBond)
                .Where(
                    d =>
                        d.AuthorizationNumber == authorizationNumber
                        && d.ReceiptBond.Date.Date >= dateFrom.Date
                        && d.ReceiptBond.Date.Date <= dateTo.Date
                )
                .Select(d => d.GetStatement()));

            statements.AddRange(Context.ReceiptCashDetails
                .Include(d => d.ReceiptCash)
                .Where(
                    d =>
                        d.AuthorizationNumber == authorizationNumber
                        && d.ReceiptCash.Date.Date >= dateFrom.Date
                        && d.ReceiptCash.Date.Date <= dateTo.Date
                )
                .Select(d => d.GetStatement()));

            return statements.OrderBy(s => s.AuthorizationNumber);
        }

        public decimal GetAuthorizationNumberNet(string authorizationNumber)
        {
            if (string.IsNullOrWhiteSpace(authorizationNumber))
                return 0;

            var receiptBalance = Context.ReceiptBondDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber)
                .Sum(d => d.Net());

            receiptBalance = receiptBalance + Context.ReceiptCashDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber)
                .Sum(d => d.Net());

            var billBalance = Context.BillBondDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber)
                .Sum(d => d.Net());

            billBalance = billBalance + Context.BillCashDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber)
                .Sum(d => d.Net());


            return receiptBalance - billBalance;
        }

        public decimal GetAuthorizationNumberNet(string authorizationNumber, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(authorizationNumber))
                return 0;

            var receiptBalance = Context.ReceiptBondDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber && d.ReceiptBond.Date.Date < date.Date)
                .Sum(d => d.Net());

            receiptBalance = receiptBalance + Context.ReceiptCashDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber && d.ReceiptCash.Date.Date < date.Date)
                .Sum(d => d.Net());

            var billBalance = Context.BillBondDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber && d.BillBond.Date.Date < date.Date)
                .Sum(d => d.Net());

            billBalance = billBalance + Context.BillCashDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber && d.BillCash.Date.Date < date.Date)
                .Sum(d => d.Net());

            return receiptBalance - billBalance;
        }

        public decimal GetAuthorizationNumberBalance(string authorizationNumber)
        {
            if (string.IsNullOrWhiteSpace(authorizationNumber))
                return 0;

            var receiptBalance = Context.ReceiptBondDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber)
                .Sum(d => d.Value);

            receiptBalance = receiptBalance + Context.ReceiptCashDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber)
                .Sum(d => d.Value);

            var billBalance = Context.BillBondDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber)
                .Sum(d => d.Value);

            billBalance = billBalance + Context.BillCashDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber)
                .Sum(d => d.Value);

            return receiptBalance - billBalance;
        }

        public decimal GetAuthorizationNumberBalance(string authorizationNumber, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(authorizationNumber))
                return 0;

            var receiptBalance = Context.ReceiptBondDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber && d.ReceiptBond.Date.Date < date.Date)
                .Sum(d => d.Value);

            receiptBalance = receiptBalance + Context.ReceiptCashDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber && d.ReceiptCash.Date.Date < date.Date)
                .Sum(d => d.Value);

            var billBalance = Context.BillBondDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber && d.BillBond.Date.Date < date.Date)
                .Sum(d => d.Value);

            billBalance = billBalance + Context.BillCashDetails
                .Where(d => d.AuthorizationNumber == authorizationNumber && d.BillCash.Date.Date < date.Date)
                .Sum(d => d.Value);

            return receiptBalance - billBalance;
        }
    }
}