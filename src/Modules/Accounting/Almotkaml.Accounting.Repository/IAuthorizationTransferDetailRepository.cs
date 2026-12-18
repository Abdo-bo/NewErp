using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IAuthorizationTransferDetailRepository : IRepository<AuthorizationTransferDetail>, INumbered
    {
        IEnumerable<AuthorizationTransfer> GeTransfers(int year);
        IEnumerable<AuthorizationTransfer> GeTransfersByBaseId(int year, int baseAuthorizationId);
        AuthorizationTransfer GetById(int authorizationTransferId);
        AuthorizationTransferDetail FindDetail(int authorizationTransferDetailId);
        IEnumerable<AuthorizationTransfer> GeTransfersReport(int year, int accountManualId);
        IEnumerable<AuthorizationTransferDetail> GeTransfersReport(int authorizationTransferId);
        decimal GetTotalBalanceForAccount(int accountId, int year);
        decimal GetTotalBalanceForAccount(int accountId, int year, int month);
        decimal GetFirstBalaceForAccount(int accountId, int authorizationId, int year);
        decimal GetFirstBalaceForAccount(int accountId, int year);
        decimal GetNowBalaceForAccount(int accountId, int authorizationId, int year);
        decimal GetNowBalaceForAccount(int accountId,  int year);
        decimal GetNowBalaceForAccount(int accountId, int authorizationId, int year, DateTime toDate);
        decimal GetNowBalaceForAccount(int accountId, int year, DateTime toDate);
        decimal GetSpentBalanceForAccount(int accountId, int authorizationId, int year);
        decimal GetSpentBalanceForAccount(int accountId, int authorizationId, int year, DateTime toDate);
        decimal GetSpentBalanceForAccount(int accountId, int year);
        decimal GetSpentBalanceForAccount(int accountId, int year, DateTime toDate);
        decimal GetRemainingBalanceForAccount(int accountId, int authorizationId, int year);
        decimal GetRemainingBalanceForAccount(int accountId, int authorizationId, int year, DateTime toDate);
        IEnumerable<AuthorizationReportDto> GetReport(AuthorizationSearchDto searchDto);
        decimal GetTransferedBalance(AuthorizationSearchDto searchDto);
        // add by ali alherbde 29-10-2019
        decimal GetTotalDebt(int accountId, DateTime dateFrom, DateTime dateTo);
        decimal GetTotalCredit(int accountId, DateTime dateFrom, DateTime dateTo);
        // add by ali alherbade 31-10-2019
        decimal GetSpentBalanceForAccount(int accountId, int authorizationId, int year, DateTime DateFrom, DateTime DateTo);
        decimal GetFirstBalaceToTransfer(int accountId, int year, int authorizationTransferId);
    }
}