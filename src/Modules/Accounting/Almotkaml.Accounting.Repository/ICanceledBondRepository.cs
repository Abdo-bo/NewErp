using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface ICanceledBondRepository : IRepository<CanceledBondes>
    {
        CanceledBondes GetByBondNumber(string bondNumber);
        bool BondNumberExisted(string bondNumber);
        IEnumerable<CanceledBondes> GetBy(CanceledBondSearchDto canceledBondDto);
        IEnumerable<CanceledBondes> GetWithAccountingName();
    }
}