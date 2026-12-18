using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IAuthorizationRepository : IRepository<BaseAuthorization>
    {
        IEnumerable<BaseAuthorization> GetByYear(int year);
        IEnumerable<Authorization> GetByYear(int baseAccountId, int year);
        BaseAuthorization GetByAccountAndYear(int accountingManualId, int year);
        BaseAuthorization GetBaseAuthorizationWithDetails(int accountingManualId, int year);
        bool BaseAuthorizationIsUsed(BaseAuthorization baseAuthorization);
        bool BaseAuthorizationIsUsed(int baseAuthorizationId);
        bool AuthorizationIsUsed(int authorizationId);
        bool AuthorizationIsUsed(Authorization authorization);
        void Remove(Authorization authorization);
        IEnumerable<AccountStatement> GetByAuthorizationNumber(string authorizationNumber, DateTime dateFrom, DateTime dateTo);
        decimal GetAuthorizationNumberNet(string authorizationNumber);
        decimal GetAuthorizationNumberNet(string authorizationNumber, DateTime date);
        decimal GetAuthorizationNumberBalance(string authorizationNumber);
        decimal GetAuthorizationNumberBalance(string authorizationNumber, DateTime date);
    }
}