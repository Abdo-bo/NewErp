using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.EntityCore.Resources;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class AuthorizationTransferDetailRepository : Repository<AuthorizationTransferDetail>, IAuthorizationTransferDetailRepository
    {
        private AccountingDbContext DbContext { get; }
        private UnitOfWork UnitOfWork { get; }

        internal AuthorizationTransferDetailRepository(AccountingDbContext dbContext, UnitOfWork unitOfWork)
            : base(dbContext)
        {
            DbContext = dbContext;
            UnitOfWork = unitOfWork;
        }

        public IEnumerable<AuthorizationTransfer> GeTransfers(int year)
            => DbContext.AuthorizationTransfers
                .Include(a => a.BaseAuthorization)
                .ThenInclude(a => a.BaseAccount)
                .Include(a=>a.AuthorizationTransferDetails)
                .ThenInclude(a => a.AuthorizationDetailFrom)
                .ThenInclude(a => a.Authorization)
                .Include(a => a.AuthorizationTransferDetails)
                .ThenInclude(a => a.AuthorizationDetailFrom)
                .ThenInclude(a => a.BaseAuthorizationDetail)
                .ThenInclude(a => a.Account)
                .Include(a => a.AuthorizationTransferDetails)
                .ThenInclude(a => a.AuthorizationDetailTo)
                .ThenInclude(a => a.Authorization)
                .Include(a => a.AuthorizationTransferDetails)
                .ThenInclude(a => a.AuthorizationDetailTo)
                .ThenInclude(a => a.BaseAuthorizationDetail)
                .ThenInclude(a => a.Account)
                .Where(a => a.BaseAuthorization.Year == year)
                .OrderBy(a => a.Date);

        public IEnumerable<AuthorizationTransfer> GeTransfersReport(int year,int accountManualId)
          => DbContext.AuthorizationTransfers
              .Include(a => a.BaseAuthorization)
              .ThenInclude(a => a.BaseAccount)
              .Include(a => a.AuthorizationDetailFrom)
              .ThenInclude(a => a.Authorization)
              .Include(a => a.AuthorizationDetailFrom)
              .ThenInclude(a => a.BaseAuthorizationDetail)
              .ThenInclude(a => a.Account)
              .Include(a => a.AuthorizationDetailTo)
              .ThenInclude(a => a.Authorization)
              .Include(a => a.AuthorizationDetailTo)
              .ThenInclude(a => a.BaseAuthorizationDetail)
              .ThenInclude(a => a.Account)
              .Where(a => a.BaseAuthorization.Year == year && a.BaseAuthorization.BaseAccountId == accountManualId)
            .OrderBy(a => a.Date);

        public IEnumerable<AuthorizationTransferDetail> GeTransfersReport(int authorizationTransferId)
          => DbContext.AuthorizationTransferDetail
               .Include(a => a.AuthorizationTransfer)
               .ThenInclude(a => a.BaseAuthorization)
               .ThenInclude(a => a.BaseAccount)
               .Include(a => a.AuthorizationDetailFrom)
               .ThenInclude(a => a.Authorization)
               .Include(a => a.AuthorizationDetailFrom)
               .ThenInclude(a => a.BaseAuthorizationDetail)
               .ThenInclude(a => a.Account)
               .Include(a => a.AuthorizationDetailTo)
               .ThenInclude(a => a.Authorization)
               .Include(a => a.AuthorizationDetailTo)
               .ThenInclude(a => a.BaseAuthorizationDetail)
               .ThenInclude(a => a.Account)
                .Where(a => a.AuthorizationTransferId == authorizationTransferId)
             .OrderBy(a => a.AuthorizationTransfer.Date);

        public IEnumerable<AuthorizationTransfer> GeTransfersByBaseId(int year, int baseAuthorizationId)
            => DbContext.AuthorizationTransfers
                .Include(a => a.BaseAuthorization)
                .ThenInclude(a => a.BaseAccount)
                .Include(a => a.AuthorizationDetailFrom)
                .ThenInclude(a => a.Authorization)
                .Include(a => a.AuthorizationDetailFrom)
                .ThenInclude(a => a.BaseAuthorizationDetail)
                .ThenInclude(a => a.Account)
                .Include(a => a.AuthorizationDetailTo)
                .ThenInclude(a => a.Authorization)
                .Include(a => a.AuthorizationDetailTo)
                .ThenInclude(a => a.BaseAuthorizationDetail)
                .ThenInclude(a => a.Account)
                .Where(a => a.BaseAuthorization.Year == year && a.BaseAuthorization.BaseAccountId == baseAuthorizationId)
                .OrderBy(a => a.Date);

        public AuthorizationTransfer GetById(int authorizationTransferId)
            => DbContext.AuthorizationTransfers
                .Include(a => a.BaseAuthorization)
                .ThenInclude(a => a.BaseAccount)
                .Include(a=>a.AuthorizationTransferDetails)
                .ThenInclude(a => a.AuthorizationDetailFrom)
                .ThenInclude(a => a.Authorization)
                .Include(a => a.AuthorizationTransferDetails)
                .ThenInclude(a => a.AuthorizationDetailFrom)
                .ThenInclude(a => a.BaseAuthorizationDetail)
                .ThenInclude(a => a.Account)
                .Include(a => a.AuthorizationTransferDetails)
                .ThenInclude(a => a.AuthorizationDetailTo)
                .ThenInclude(a => a.Authorization)
                .Include(a => a.AuthorizationTransferDetails)
                .ThenInclude(a => a.AuthorizationDetailTo)
                .ThenInclude(a => a.BaseAuthorizationDetail)
                .ThenInclude(a => a.Account)
                .FirstOrDefault(a => a.AuthorizationTransferId == authorizationTransferId);

        public AuthorizationTransferDetail FindDetail(int authorizationTransferDetailId)
           => DbContext.AuthorizationTransferDetail
               .Include(a => a.AuthorizationTransfer)
               .ThenInclude(a => a.BaseAuthorization)
               .ThenInclude(a => a.BaseAccount)
               .Include(a => a.AuthorizationDetailFrom)
               .ThenInclude(a => a.Authorization)
               .Include(a => a.AuthorizationDetailFrom)
               .ThenInclude(a => a.BaseAuthorizationDetail)
               .ThenInclude(a => a.Account)
               .Include(a => a.AuthorizationDetailTo)
               .ThenInclude(a => a.Authorization)
               .Include(a => a.AuthorizationDetailTo)
               .ThenInclude(a => a.BaseAuthorizationDetail)
               .ThenInclude(a => a.Account)
                .FirstOrDefault(a => a.AuthorizationTransferDetailId == authorizationTransferDetailId);

        public decimal GetTotalBalanceForAccount(int accountId, int year)
        {
            accountId = GetParentAccountIdFromSecondLevel(accountId);

            return DbContext.BaseAuthorizationDetails
                .Where(d => d.AccountId == accountId && d.BaseAuthorization.Year == year)
                .ToList()
                .Select(d => d.AuthorizationDetails.Sum(s => s.Value))
                .Sum();
        }
        public decimal GetTotalBalanceForAccount(int accountId, int year,int month)
        {
            accountId = GetParentAccountIdFromSecondLevel(accountId);

            var first = DbContext.AuthorizationTransferDetail
                .Where(
                    a =>
                        a.AuthorizationDetailTo.BaseAuthorizationDetail.AccountId == accountId &&
                        a.BaseAuthorization.Year == year &&
                        a.AuthorizationTransfer.Date.Date.Month <= month)
                .Sum(a => a.Value);

            first -= DbContext.AuthorizationTransferDetail
                .Where(
                    a =>
                        a.AuthorizationDetailFrom.BaseAuthorizationDetail.AccountId == accountId &&
                        a.BaseAuthorization.Year == year &&
                        a.AuthorizationTransfer.Date.Date.Month <= month)
                .Sum(a => a.Value);

            return (DbContext.BaseAuthorizationDetails
                .Include(d=>d.AuthorizationDetails)
                .Include(a => a.BaseAuthorization)
                .ThenInclude(a => a.BaseAuthorizationDetails)
                .Where(d => d.AccountId == accountId && d.BaseAuthorization.Year == year )
                .ToList()
                .Select(d => d.AuthorizationDetails
                        .Where(s=>s.Authorization.MonthFrom <= month).Sum(s => s.Value))
                .Sum())
                +first;
            //var dd= DbContext.BaseAuthorizationDetails
            //    .Where(d => d.AccountId == accountId && d.BaseAuthorization.Year == year)
            //    .ToList()
            //    .Select(d => d.AuthorizationDetails.Sum(s => s.Value))
            //    .Sum();
            //return dd;
        }

        public decimal GetFirstBalaceForAccount(int accountId, int authorizationId, int year)
        {
            accountId = GetParentAccountIdFromSecondLevel(accountId);

            return DbContext.AuthorizationDetails
                .SingleOrDefault(
                    a =>
                        a.BaseAuthorizationDetail.AccountId == accountId &&
                        a.AuthorizationId == authorizationId &&
                        a.Authorization.BaseAuthorization.Year == year)
                ?.Value ?? 0;
        }
        public decimal GetFirstBalaceToTransfer(int accountId, int year, int authorizationTransferId)
        {
            accountId = GetParentAccountIdFromSecondLevel(accountId);
            // ﬁÌ„… «· ›ÊÌ÷ «·«Ê·Ï
            var first = GetFirstBalaceForAccount(accountId, year);

            // ﬁÌ„… «· ›ÊÌ÷ + ﬁÌ„… „‰«ﬁ·… «·Ì «· ›ÊÌ÷ «·Õ«·Ì
            first += DbContext.AuthorizationTransferDetail
                 .Where(
                     a =>
                         a.AuthorizationDetailTo.BaseAuthorizationDetail.AccountId == accountId &&
                         a.AuthorizationDetailTo.AuthorizationId > 0 &&
                         a.BaseAuthorization.Year == year &&
                         a.AuthorizationTransfer.AuthorizationTransferId < authorizationTransferId)
                 .Sum(a => a.Value);
            // ﬁÌ„… «· ›ÊÌ÷  ‰«ﬁ’ „‰«ﬁ·… „‰  «· ›ÊÌ÷ «·Õ«·Ì
            first -= DbContext.AuthorizationTransferDetail
                .Where(
                    a =>
                        a.AuthorizationDetailFrom.BaseAuthorizationDetail.AccountId == accountId &&
                        a.AuthorizationDetailTo.AuthorizationId > 0 &&
                        a.BaseAuthorization.Year == year &&
                         a.AuthorizationTransfer.AuthorizationTransferId < authorizationTransferId)
                .Sum(a => a.Value);

            return first;
        }
        public decimal GetFirstBalaceForAccount(int accountId, int year)
        {
            accountId = GetParentAccountIdFromSecondLevel(accountId);
           
            return DbContext.AuthorizationDetails
                .Where(
                    a =>
                        a.BaseAuthorizationDetail.AccountId == accountId &&
                        a.Authorization.BaseAuthorization.Year == year).Sum(a=>a.Value);
        }
        // Ã·» ﬁÌ„… «· ›ÊÌ÷ 
        public decimal GetNowBalaceForAccount(int accountId, int authorizationId, int year)
        {
            accountId = GetParentAccountIdFromSecondLevel(accountId);
            // ﬁÌ„… «· ›ÊÌ÷ «·«Ê·Ï
            var first = GetFirstBalaceForAccount(accountId, authorizationId, year);
            // ﬁÌ„… «· ›ÊÌ÷ + ﬁÌ„… „‰«ﬁ·… «·Ì «· ›ÊÌ÷ «·Õ«·Ì
            first += DbContext.AuthorizationTransferDetail
                .Where(
                    a =>
                        a.AuthorizationDetailTo.BaseAuthorizationDetail.AccountId == accountId &&
                        a.AuthorizationDetailTo.AuthorizationId == authorizationId &&
                        a.BaseAuthorization.Year == year)
                .Sum(a => a.Value);
            // ﬁÌ„… «· ›ÊÌ÷  ‰«ﬁ’ „‰«ﬁ·… „‰  «· ›ÊÌ÷ «·Õ«·Ì
            first -= DbContext.AuthorizationTransferDetail
                .Where(
                    a =>
                        a.AuthorizationDetailFrom.BaseAuthorizationDetail.AccountId == accountId &&
                        a.AuthorizationDetailFrom.AuthorizationId == authorizationId &&
                        a.BaseAuthorization.Year == year)
                .Sum(a => a.Value);

            return first;
        }

        public decimal GetNowBalaceForAccount(int accountId, int authorizationId, int year, DateTime toDate)
        {
            accountId = GetParentAccountIdFromSecondLevel(accountId);

            var first = GetFirstBalaceForAccount(accountId, authorizationId, year);

            first += DbContext.AuthorizationTransferDetail
                .Where(
                    a =>
                        a.AuthorizationDetailTo.BaseAuthorizationDetail.AccountId == accountId &&
                        a.AuthorizationDetailTo.AuthorizationId == authorizationId &&
                        a.BaseAuthorization.Year == year &&
                        a.AuthorizationTransfer.Date.Date <= toDate.Date)
                .Sum(a => a.Value);

            first -= DbContext.AuthorizationTransferDetail
                .Where(
                    a =>
                        a.AuthorizationDetailFrom.BaseAuthorizationDetail.AccountId == accountId &&
                        a.AuthorizationDetailFrom.AuthorizationId == authorizationId &&
                        a.BaseAuthorization.Year == year &&
                        a.AuthorizationTransfer.Date.Date <= toDate.Date)
                .Sum(a => a.Value);

            return first;
        }

        //„Ã„Ê⁄ ﬁÌ„ «· ›ÊÌ÷« 
        public decimal GetNowBalaceForAccount(int accountId, int year)
        {
            accountId = GetParentAccountIdFromSecondLevel(accountId);
            // ﬁÌ„… «· ›ÊÌ÷ «·«Ê·Ï
            var first = GetFirstBalaceForAccount(accountId, year);
            // ﬁÌ„… «· ›ÊÌ÷ + ﬁÌ„… „‰«ﬁ·… «·Ì «· ›ÊÌ÷ «·Õ«·Ì

            first += DbContext.AuthorizationTransferDetail
                .Where(
                    a =>
                        a.AuthorizationDetailTo.BaseAuthorizationDetail.AccountId == accountId &&
                        a.AuthorizationDetailTo.AuthorizationId > 0 &&
                        a.BaseAuthorization.Year == year)
                .Sum(a => a.Value);
            // ﬁÌ„… «· ›ÊÌ÷  ‰«ﬁ’ „‰«ﬁ·… „‰  «· ›ÊÌ÷ «·Õ«·Ì
            first -= DbContext.AuthorizationTransferDetail
                .Where(
                    a =>
                        a.AuthorizationDetailFrom.BaseAuthorizationDetail.AccountId == accountId &&
                        a.AuthorizationDetailTo.AuthorizationId > 0 &&
                        a.BaseAuthorization.Year == year)
                .Sum(a => a.Value);

            return first;
        }
        public decimal GetNowBalaceForAccount(int accountId, int year, DateTime toDate)
        {
            accountId = GetParentAccountIdFromSecondLevel(accountId);

            var first = GetFirstBalaceForAccount(accountId, year);

            first += DbContext.AuthorizationTransferDetail
                .Where(
                    a =>
                        a.AuthorizationDetailTo.BaseAuthorizationDetail.AccountId == accountId &&
                        a.BaseAuthorization.Year == year &&
                        a.AuthorizationTransfer.Date.Date <= toDate.Date)
                .Sum(a => a.Value);

            first -= DbContext.AuthorizationTransferDetail
                .Where(
                    a =>
                        a.AuthorizationDetailFrom.BaseAuthorizationDetail.AccountId == accountId &&
                        a.BaseAuthorization.Year == year) //&&
                        //a.Date.Date <= toDate.Date)
                .Sum(a => a.Value);

            return first;
        }
        // Ã·» ﬁÌ„… «· ›ÊÌ÷ «· Ì  „ ’—›Â« 
        public decimal GetSpentBalanceForAccount(int accountId, int authorizationId, int year)
        {

            accountId = GetParentAccountIdFromSecondLevel(accountId);
            var childManuals = UnitOfWork.AccountingManuals.GetChildrenFromManual(accountId).ToList();
            ///ubdate by ali alherbade 
            decimal totalspend = 0;
            // ›Ì Õ«·… ﬂ«‰ ··Õ”«» «»‰«¡ ÌﬁÊ„ »Ã„⁄ ﬁÌ„… ﬂ· Õ”«»«  «·«»‰«¡
            if (childManuals.Count > 0)
            {
                foreach (var childManual in childManuals)
                {

                    totalspend += DbContext.GovernmentBills
                        .Where(
                            g =>
                                g.AuthorizationId == authorizationId &&
                                g.DebtAccountId == childManual.AccountingManualId &&
                                g.Date.Year == year)
                        .Sum(g => g.Value)
                           + DbContext.GovernmentCustodyDetails
                               .Where(
                                   d =>
                                       d.AuthorizationId == authorizationId &&
                                       d.DebtAccountId == childManual.AccountingManualId &&
                                       d.GovernmentCustody.Date.Year == year)
                               .Sum(d => d.Value);
                }


            }
            else // ›Ì Õ«·… ·„ Ìﬂ‰ ·Â «»‰«¡ ÌﬁÊ„ »«—Ã«⁄ ﬁÌ„ Â
            {
                ///
                totalspend = DbContext.GovernmentBills
                    .Where(
                        g =>
                            g.AuthorizationId == authorizationId &&
                            g.DebtAccountId == accountId &&
                            g.Date.Year == year)
                    .Sum(g => g.Value)
                       + DbContext.GovernmentCustodyDetails
                           .Where(
                               d =>
                                   d.AuthorizationId == authorizationId &&
                                   d.DebtAccountId == accountId &&
                                   d.GovernmentCustody.Date.Year == year)
                           .Sum(d => d.Value);
            }
            return totalspend;
        }

        public decimal GetSpentBalanceForAccount(int accountId, int authorizationId, int year, DateTime toDate)
        {
            var _accountId = GetParentAccountIdFromSecondLevel(accountId);
            var childManuals = UnitOfWork.AccountingManuals.GetChildrenFromManual(accountId).ToList();
            ///ubdate by ali alherbade 
            decimal totalspend = 0;

            totalspend = DbContext.GovernmentBills
                .Where(
                    g =>
                        g.AuthorizationId == authorizationId &&
                        g.DebtAccountId == accountId &&
                        g.Date.Year == year &&
                        g.Date.Date <= toDate.Date)
                .Sum(g => g.Value)
                   + DbContext.GovernmentCustodyDetails
                       .Where(
                           d =>
                               d.AuthorizationId == authorizationId &&
                               d.DebtAccountId == accountId &&
                               d.GovernmentCustody.Date.Year == year &&
                               d.GovernmentCustody.Date.Date <= toDate.Date)
                       .Sum(d => d.Value);

            return totalspend;
        }
        // Ã·» ﬁÌ„… «· ›ÊÌ÷«  «· Ì  „ ’—›Â« 
        public decimal GetSpentBalanceForAccount(int accountId, int year)
        {

            accountId = GetParentAccountIdFromSecondLevel(accountId);
            var childManuals = UnitOfWork.AccountingManuals.GetChildrenFromManual(accountId).ToList();
            ///ubdate by ali alherbade 
            decimal totalspend = 0;
            // ›Ì Õ«·… ﬂ«‰ ··Õ”«» «»‰«¡ ÌﬁÊ„ »Ã„⁄ ﬁÌ„… ﬂ· Õ”«»«  «·«»‰«¡
            if (childManuals.Count > 0)
            {
                foreach (var childManual in childManuals)
                {

                    totalspend += DbContext.GovernmentBills
                        .Where(
                            g =>
                                g.DebtAccountId == childManual.AccountingManualId &&
                                g.AuthorizationId != null &&
                                g.Date.Year == year)
                        .Sum(g => g.Value)
                    +DbContext.GovernmentCustodyDetails
                        .Where(
                            d =>
                                d.DebtAccountId == childManual.AccountingManualId &&
                                d.AuthorizationId != null &&
                                d.GovernmentCustody.Date.Year == year)
                        .Sum(d => d.Value);
                }


            }
            else // ›Ì Õ«·… ·„ Ìﬂ‰ ·Â «»‰«¡ ÌﬁÊ„ »«—Ã«⁄ ﬁÌ„ Â
            {
                ///
                totalspend = DbContext.GovernmentBills
                    .Where(
                        g =>
                            g.DebtAccountId == accountId &&
                            g.AuthorizationId != null &&
                            g.Date.Year == year)
                    .Sum(g => g.Value)
                       + DbContext.GovernmentCustodyDetails
                           .Where(
                               d =>
                                   d.DebtAccountId == accountId &&
                                   d.AuthorizationId != null &&
                                   d.GovernmentCustody.Date.Year == year)
                           .Sum(d => d.Value);
            }
            return totalspend;
        }

        public decimal GetSpentBalanceForAccount(int accountId, int year, DateTime toDate)
        {
            var _accountId = GetParentAccountIdFromSecondLevel(accountId);
            var childManuals = UnitOfWork.AccountingManuals.GetChildrenFromManual(accountId).ToList();
            ///ubdate by ali alherbade 
            decimal totalspend = 0;

            totalspend = DbContext.GovernmentBills
                .Where(
                    g =>
                        g.DebtAccountId == accountId &&
                        g.AuthorizationId != null &&
                        g.Date.Year == year 
                       /*&& g.Date.Date <= toDate.Date*/)
                .Sum(g => g.Value)
                   + DbContext.GovernmentCustodyDetails
                       .Where(
                           d =>
                               d.DebtAccountId == accountId &&
                               d.AuthorizationId != null &&
                               d.GovernmentCustody.Date.Year == year )
                               //&& d.GovernmentCustody.Date.Date <= toDate.Date
                       .Sum(d => d.Value);

            return totalspend;
        }

        public decimal GetRemainingBalanceForAccount(int accountId, int authorizationId, int year)
            => GetNowBalaceForAccount(accountId, authorizationId, year)
               - GetSpentBalanceForAccount(accountId, authorizationId, year);

        public decimal GetRemainingBalanceForAccount(int accountId, int authorizationId, int year, DateTime toDate)
            => GetNowBalaceForAccount(accountId, authorizationId, year, toDate)
               - GetSpentBalanceForAccount(accountId, authorizationId, year, toDate);

        public int GetMaxNumber()
            => DbContext.AuthorizationTransfers.Max(a => a.Number) + 1;

        // Ã·» Õ”«» «·«»
        private int GetParentAccountIdFromSecondLevel(int accountingManualId)
        {
            if (DbContext.AccountingLevels.Count() <= 2)
                return accountingManualId;

            var secondLevel = UnitOfWork.AccountingLevel.GetSecondLevel();
            var accountingManual = DbContext.AccountingManuals
                .Include(a => a.Level)
                .FirstOrDefault(a => a.AccountingManualId == accountingManualId);

            if (accountingManual == null)
                return 0;

            while (accountingManual.ParentId != null &&
                   accountingManual.AccountingLevelId != secondLevel.AccountingLevelId)
            {
                accountingManual = accountingManual.Parent ?? DbContext.AccountingManuals
                    .Include(a => a.Level)
                    .FirstOrDefault(a => a.AccountingManualId == accountingManualId)?.Parent;

                if (accountingManual == null)
                    return 0;
            }

            return accountingManual.ParentId != null
                ? accountingManual.AccountingManualId
                : 0;
        }

        ///



        public IEnumerable<AuthorizationReportDto> GetReport(AuthorizationSearchDto searchDto)
        {
            var report = GetReportFromAuthorizations(searchDto);
            report.AddRange(GetReportFromTransfersFirstPart(searchDto));
            report.AddRange(GetReportFromTransfersSecondPart(searchDto));
            report.AddRange(GetReportFromBills(searchDto));
            report.AddRange(GetReportFromCustodies(searchDto));

            return report.OrderBy(r => r.Date).ThenByDescending(r => r.Value);
        }

        public decimal GetTransferedBalance(AuthorizationSearchDto searchDto)
            => GetReportFromAuthorizationsQuery(searchDto).Sum(r => r.Value)
               - GetReportFromTransfersFirstPartQuery(searchDto).Sum(r => r.Value??0)
               + GetReportFromTransfersSecondPartQuery(searchDto).Sum(r => r.Value??0)
               - GetReportFromBillsQuery(searchDto).Sum(r => r.Value)
               - GetReportFromCustodiesQuery(searchDto).Sum(r => r.Value);


        private IQueryable<AuthorizationDetail> GetReportFromAuthorizationsQuery(AuthorizationSearchDto searchDto)
        {
            var authorizationQuery = DbContext.AuthorizationDetails
                .Include(d => d.Authorization)
                .Include(d => d.BaseAuthorizationDetail)
                .ThenInclude(b => b.Account)
                .Where(
                    d =>
                        d.Authorization.BaseAuthorization.Year >= searchDto.DateFrom.Year &&
                        d.Authorization.BaseAuthorization.Year <= searchDto.DateTo.Year &&
                        (d.Authorization.MonthFrom > searchDto.DateFrom.Month ||
                        (d.Authorization.MonthFrom == searchDto.DateFrom.Month &&
                         searchDto.DateFrom.Day == 1)) &&
                         d.Value > 0);

            if (searchDto.AuthorizationId > 0)
                authorizationQuery = authorizationQuery.Where(d => d.AuthorizationId == searchDto.AuthorizationId);

            if (searchDto.AccountingManualId > 0)
                authorizationQuery =
                    authorizationQuery.Where(
                            d =>
                                d.BaseAuthorizationDetail.AccountId == searchDto.AccountingManualId ||
                                d.Authorization.BaseAuthorization.BaseAccountId == searchDto.AccountingManualId);

            return authorizationQuery.OrderBy(d => d.BaseAuthorizationDetail.Account.Number);
        }
        private IQueryable<AuthorizationTransfer> GetReportFromTransfersFirstPartQuery(AuthorizationSearchDto searchDto)
        {
            var transfersQuery = DbContext.AuthorizationTransfers
                .Include(a => a.AuthorizationDetailFrom)
                .ThenInclude(d => d.BaseAuthorizationDetail)
                .ThenInclude(d => d.Account)
                .Include(a => a.AuthorizationDetailFrom)
                .ThenInclude(d => d.Authorization)
                .Include(a => a.AuthorizationDetailTo)
                .ThenInclude(d => d.BaseAuthorizationDetail)
                .ThenInclude(d => d.Account)
                .Include(a => a.AuthorizationDetailTo)
                .ThenInclude(d => d.Authorization)
                .Where(a => a.Date.Date >= searchDto.DateFrom.Date && a.Date.Date <= searchDto.DateTo.Date);

            if (searchDto.AuthorizationId > 0)
                transfersQuery =
                    transfersQuery.Where(a => a.AuthorizationDetailFrom.AuthorizationId == searchDto.AuthorizationId);

            if (searchDto.AccountingManualId > 0)
                transfersQuery =
                    transfersQuery.Where(
                        a =>
                            a.AuthorizationDetailFrom.BaseAuthorizationDetail.AccountId == searchDto.AccountingManualId ||
                            a.AuthorizationDetailFrom.Authorization.BaseAuthorization.BaseAccountId == searchDto.AccountingManualId);

            return transfersQuery.OrderBy(d => d.Date);
        }
        private IQueryable<AuthorizationTransfer> GetReportFromTransfersSecondPartQuery(AuthorizationSearchDto searchDto)
        {
            var transfersQuery = DbContext.AuthorizationTransfers
                .Include(a => a.AuthorizationDetailFrom)
                .ThenInclude(d => d.BaseAuthorizationDetail)
                .ThenInclude(d => d.Account)
                .Include(a => a.AuthorizationDetailFrom)
                .ThenInclude(d => d.Authorization)
                .Include(a => a.AuthorizationDetailTo)
                .ThenInclude(d => d.BaseAuthorizationDetail)
                .ThenInclude(d => d.Account)
                .Include(a => a.AuthorizationDetailTo)
                .ThenInclude(d => d.Authorization)
                .Where(a => a.Date.Date >= searchDto.DateFrom.Date && a.Date.Date <= searchDto.DateTo.Date);

            if (searchDto.AuthorizationId > 0)
                transfersQuery =
                    transfersQuery.Where(a => a.AuthorizationDetailTo.AuthorizationId == searchDto.AuthorizationId);

            if (searchDto.AccountingManualId > 0)
                transfersQuery =
                    transfersQuery.Where(
                            a =>
                                a.AuthorizationDetailTo.BaseAuthorizationDetail.AccountId == searchDto.AccountingManualId ||
                                a.AuthorizationDetailTo.Authorization.BaseAuthorization.BaseAccountId == searchDto.AccountingManualId);

            return transfersQuery.OrderBy(a => a.Date);
        }
        private IQueryable<GovernmentBill> GetReportFromBillsQuery(AuthorizationSearchDto searchDto)
        {
            var billsQuery = DbContext.GovernmentBills
                .Include(b => b.Authorization)
                .Include(b => b.DebtAccount)
                .Where(b => b.Date.Date >= searchDto.DateFrom.Date && b.Date.Date <= searchDto.DateTo.Date);

            if (searchDto.AuthorizationId > 0)
                billsQuery = billsQuery.Where(b => b.AuthorizationId == searchDto.AuthorizationId);


            if (searchDto.AccountingManualId > 0)
            {
                var childAccounts = UnitOfWork.AccountingManuals
                    .GetChildrenFromManual(searchDto.AccountingManualId);

                var childAccountsList = childAccounts as IList<AccountingManual> ?? childAccounts.ToList();

                billsQuery = childAccountsList.Any()
                    ? billsQuery.Where(b => childAccountsList.Any(c => c.AccountingManualId == b.DebtAccountId))
                    : billsQuery.Where(b => b.DebtAccountId == searchDto.AccountingManualId);
            }

            return billsQuery.OrderBy(b => b.Date);
        }
        private IQueryable<GovernmentCustodyDetail> GetReportFromCustodiesQuery(AuthorizationSearchDto searchDto)
        {
            var billsCustodies = DbContext.GovernmentCustodyDetails
                .Include(d => d.GovernmentCustody)
                .Include(d => d.Authorization)
                .Include(d => d.DebtAccount)
                .Where(d => d.GovernmentCustody.Date.Date >= searchDto.DateFrom.Date && d.GovernmentCustody.Date.Date <= searchDto.DateTo.Date);

            if (searchDto.AuthorizationId > 0)
                billsCustodies = billsCustodies.Where(d => d.AuthorizationId == searchDto.AuthorizationId);


            if (searchDto.AccountingManualId > 0)
            {
                var childAccounts = UnitOfWork.AccountingManuals
                    .GetChildrenFromManual(searchDto.AccountingManualId);

                var childAccountsList = childAccounts as IList<AccountingManual> ?? childAccounts.ToList();

                billsCustodies = childAccountsList.Any()
                    ? billsCustodies.Where(b => childAccountsList.Any(c => c.AccountingManualId == b.DebtAccountId))
                    : billsCustodies.Where(b => b.DebtAccountId == searchDto.AccountingManualId);
            }

            return billsCustodies.OrderBy(d => d.GovernmentCustody.Date);
        }

        private List<AuthorizationReportDto> GetReportFromAuthorizations(AuthorizationSearchDto searchDto)
            => GetReportFromAuthorizationsQuery(searchDto).Select(a => new AuthorizationReportDto()
            {
                AccountName = a.BaseAuthorizationDetail.Account.Name,
                AccountNumber = a.BaseAuthorizationDetail.Account.Number,
                AuthorizationNumber = a.Authorization.Number,
                Date = searchDto.BeginOfMonthFrom,
                Value = a.Value,
                Statement =
                    string.Format(Messages.AuthorizationStatement, a.Authorization.MonthFrom, a.Authorization.MonthTo),
            })
            .OrderBy(a => a.Date)
            .ToList();


        private IEnumerable<AuthorizationReportDto> GetReportFromTransfersFirstPart(AuthorizationSearchDto searchDto)
            => GetReportFromTransfersFirstPartQuery(searchDto).Select(t => new AuthorizationReportDto()
            {
                Date = t.Date,
                Value = t.Value ??0 * -1,
                Statement = t.Statement,
                AuthorizationNumber = t.AuthorizationDetailFrom.Authorization.Number,
                AccountNumber = t.AuthorizationDetailFrom.BaseAuthorizationDetail.Account.Number,
                AccountName = t.AuthorizationDetailFrom.BaseAuthorizationDetail.Account.Name,
                OtherAuthorizationNumber = t.AuthorizationDetailTo.Authorization.Number,
                OtherAccountNumber = t.AuthorizationDetailTo.BaseAuthorizationDetail.Account.Number,
                OtherAccountName = t.AuthorizationDetailTo.BaseAuthorizationDetail.Account.Name,
                DocumentNumber = t.Number,
            })
            .OrderBy(a => a.Date)
            .ToList();

        private IEnumerable<AuthorizationReportDto> GetReportFromTransfersSecondPart(AuthorizationSearchDto searchDto)
            => GetReportFromTransfersSecondPartQuery(searchDto).Select(t => new AuthorizationReportDto()
            {
                Date = t.Date,
                Value = t.Value??0,
                Statement = t.Statement,
                OtherAuthorizationNumber = t.AuthorizationDetailFrom.Authorization.Number,
                OtherAccountNumber = t.AuthorizationDetailFrom.BaseAuthorizationDetail.Account.Number,
                OtherAccountName = t.AuthorizationDetailFrom.BaseAuthorizationDetail.Account.Name,
                AuthorizationNumber = t.AuthorizationDetailTo.Authorization.Number,
                AccountNumber = t.AuthorizationDetailTo.BaseAuthorizationDetail.Account.Number,
                AccountName = t.AuthorizationDetailTo.BaseAuthorizationDetail.Account.Name,
                DocumentNumber = t.Number,
            })
            .OrderBy(a => a.Date)
            .ToList();

        private IEnumerable<AuthorizationReportDto> GetReportFromBills(AuthorizationSearchDto searchDto)
            => GetReportFromBillsQuery(searchDto).Select(b => new AuthorizationReportDto()
            {
                Date = b.Date,
                Value = b.Value * -1,
                Statement = b.Statement,
                AuthorizationNumber = b.Authorization.Number,
                AccountNumber = b.DebtAccount.Number,
                AccountName = b.DebtAccount.Name,
                DocumentNumber = (int?)b.Number,
            })
            .OrderBy(a => a.Date)
            .ToList();

        private IEnumerable<AuthorizationReportDto> GetReportFromCustodies(AuthorizationSearchDto searchDto)
            => GetReportFromCustodiesQuery(searchDto).Select(d => new AuthorizationReportDto()
            {
                Date = d.GovernmentCustody.Date,
                Value = d.Value * -1,
                Statement = d.GovernmentCustody.Statement,
                AuthorizationNumber = d.Authorization.Number,
                AccountNumber = d.DebtAccount.Number,
                AccountName = d.DebtAccount.Name,
                DocumentNumber = (int?)d.GovernmentCustody.Number,
            })
            .OrderBy(a => a.Date)
            .ToList();
        private decimal _totalDebt;
        private decimal _totalCredit;
        // add by ali alhebade 28-10-2019
        // Ã·» ﬁÌ„… «· ›ÊÌ÷ «· Ì  „ ’—›Â« 
        public decimal GetTotalDebt(int accountId, DateTime dateFrom, DateTime dateTo)
        {

            var  ParentaccountId = GetParentAccountIdFromSecondLevel(accountId);
            var childManuals = UnitOfWork.AccountingManuals.GetChildrenFromManual(accountId).ToList();
            var x = DbContext.AccountingManuals.Include(l => l.Level).Where(a => a.AccountingManualId == accountId);
            var y = x.Select(s => s.Level.Digits);
            ///ubdate by ali alherbade 
            decimal totalspend = 0;
            // ›Ì Õ«·… ﬂ«‰ ··Õ”«» «»‰«¡ ÌﬁÊ„ »Ã„⁄ ﬁÌ„… ﬂ· Õ”«»«  «·«»‰«¡
            if (childManuals.Count > 0)
            {
                
               

                    totalspend += DbContext.EntryDetails
                        .Include(a => a.AccountingManual)
                        .Where(
                            g =>
                                 g.Entry.Date.Date >= dateFrom.Date &&
                                g.Entry.Date.Date <= dateTo.Date &&
                                g.AccountingManual.ParentId == accountId)
                        .Sum(d => d.Debt) + _totalDebt;
                    ;
                


            }
            else // ›Ì Õ«·… ·„ Ìﬂ‰ ·Â «»‰«¡ ÌﬁÊ„ »«—Ã«⁄ ﬁÌ„ Â
            {
                ///
                totalspend = DbContext.EntryDetails
                     .Include(a => a.AccountingManual)
                    .Where(
                        g =>
                            g.Entry.Date.Date >= dateFrom.Date &&
                            g.Entry.Date.Date <= dateTo.Date &&
                            g.AccountingManualId == accountId)
                    .Sum(d => d.Debt) + _totalDebt;

                ;
            }
            return totalspend;
        }

        public decimal GetTotalCredit(int accountId, DateTime dateFrom, DateTime dateTo)
        {

            var ParentaccountId = GetParentAccountIdFromSecondLevel(accountId);
            var childManuals = UnitOfWork.AccountingManuals.GetChildrenFromManual(accountId).ToList();
            ///ubdate by ali alherbade 
            decimal totalspend = 0;
            // ›Ì Õ«·… ﬂ«‰ ··Õ”«» «»‰«¡ ÌﬁÊ„ »Ã„⁄ ﬁÌ„… ﬂ· Õ”«»«  «·«»‰«¡
            if (childManuals.Count > 0)
            {


                totalspend += DbContext.EntryDetails
                    .Include(a => a.AccountingManual)
                    .Where(
                        g =>
                             g.Entry.Date.Date >= dateFrom.Date &&
                            g.Entry.Date.Date <= dateTo.Date &&
                            g.AccountingManual.ParentId == accountId)
                    .Sum(d => d.Credit) + _totalCredit;
                ;



            }
            else // ›Ì Õ«·… ·„ Ìﬂ‰ ·Â «»‰«¡ ÌﬁÊ„ »«—Ã«⁄ ﬁÌ„ Â
            {
                ///
                totalspend = DbContext.EntryDetails
                     .Include(a => a.AccountingManual)
                    .Where(
                        g =>
                            g.Entry.Date.Date >= dateFrom.Date &&
                            g.Entry.Date.Date <= dateTo.Date &&
                            g.AccountingManualId == accountId)
                    .Sum(d => d.Credit) + _totalCredit;

                ;
            }
            return totalspend;
        }

        /// add by ali alherbade 30-10-2019
        /// 
        // Ã·» ﬁÌ„… «· ›ÊÌ÷ «· Ì  „ ’—›Â« 
        public decimal GetSpentBalanceForAccount(int accountId, int authorizationId, int year , DateTime DateFrom,DateTime DateTo)
        {

            accountId = GetParentAccountIdFromSecondLevel(accountId);
            var childManuals = UnitOfWork.AccountingManuals.GetChildrenFromManual(accountId).ToList();
            ///ubdate by ali alherbade 
            decimal totalspend = 0;
            // ›Ì Õ«·… ﬂ«‰ ··Õ”«» «»‰«¡ ÌﬁÊ„ »Ã„⁄ ﬁÌ„… ﬂ· Õ”«»«  «·«»‰«¡
            if (childManuals.Count > 0)
            {
                if (DateFrom.Date < DateTo.Date)
                    foreach (var childManual in childManuals)
                {

                    totalspend += DbContext.GovernmentBills
                        .Where(
                            g =>
                                //g.AuthorizationId == authorizationId &&
                                g.AuthorizationId != null &&
                                g.DebtAccountId == childManual.AccountingManualId &&
                                g.Date.Year == year &&
                                g.Date.Date >= DateFrom.Date &&
                                g.Date.Date <= DateTo.Date)
                        .Sum(g => g.Value)
                           + DbContext.GovernmentCustodyDetails
                               .Where(
                                   d =>
                                       //d.AuthorizationId == authorizationId &&
                                       d.AuthorizationId != null &&
                                       d.DebtAccountId == childManual.AccountingManualId &&
                                       d.GovernmentCustody.Date.Year == year &&
                                       d.GovernmentCustody.Date.Date >= DateFrom.Date &&
                                       d.GovernmentCustody.Date.Date <= DateTo.Date)
                               .Sum(d => d.Value);
                }
                else foreach (var childManual in childManuals)
                    {

                        totalspend += DbContext.GovernmentBills
                            .Where(
                                g =>
                                    //g.AuthorizationId == authorizationId &&
                                    g.AuthorizationId != null &&
                                    g.DebtAccountId == childManual.AccountingManualId &&
                                    g.Date.Year == year &&
                                    g.Date.Date <= DateTo.Date)
                            .Sum(g => g.Value)
                               + DbContext.GovernmentCustodyDetails
                                   .Where(
                                       d =>
                                           //d.AuthorizationId == authorizationId &&
                                           d.AuthorizationId != null &&
                                           d.DebtAccountId == childManual.AccountingManualId &&
                                           d.GovernmentCustody.Date.Year == year &&
                                           d.GovernmentCustody.Date.Date <= DateTo.Date)
                                   .Sum(d => d.Value);
                    }


            }
            else // ›Ì Õ«·… ·„ Ìﬂ‰ ·Â «»‰«¡ ÌﬁÊ„ »«—Ã«⁄ ﬁÌ„ Â
            {
                ///
                if(DateFrom.Date < DateTo.Date)
                totalspend = DbContext.GovernmentBills
                    .Where(
                        g =>
                            //g.AuthorizationId == authorizationId &&
                            g.AuthorizationId != null &&
                            g.DebtAccountId == accountId &&
                            g.Date.Year == year &&
                            g.Date.Date >= DateFrom.Date &&
                            g.Date.Date <= DateTo.Date)
                    .Sum(g => g.Value)
                       + DbContext.GovernmentCustodyDetails
                           .Where(
                               d =>
                                   //d.AuthorizationId == authorizationId &&
                                   d.AuthorizationId != null &&
                                   d.DebtAccountId == accountId &&
                                   d.GovernmentCustody.Date.Year == year &&
                                   d.GovernmentCustody.Date.Date >= DateFrom.Date &&
                                   d.GovernmentCustody.Date.Date <= DateTo.Date)
                           .Sum(d => d.Value);
                else
                    totalspend = DbContext.GovernmentBills
                    .Where(
                        g =>
                            //g.AuthorizationId == authorizationId &&
                            g.AuthorizationId != null &&
                            g.DebtAccountId == accountId &&
                            g.Date.Year == year &&
                            g.Date.Date <= DateTo.Date)
                    .Sum(g => g.Value)
                       + DbContext.GovernmentCustodyDetails
                           .Where(
                               d =>
                                   //d.AuthorizationId == authorizationId &&
                                   d.AuthorizationId != null &&
                                   d.DebtAccountId == accountId &&
                                   d.GovernmentCustody.Date.Year == year &&
                                   d.GovernmentCustody.Date.Date <= DateTo.Date)
                           .Sum(d => d.Value);
            }
            return totalspend;
        }
    }
}