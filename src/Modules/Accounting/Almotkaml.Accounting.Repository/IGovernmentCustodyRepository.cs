using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IGovernmentCustodyRepository : IRepository<GovernmentCustody>, ILimitedInDemoRepository
    {
        IEnumerable<GovernmentCustody> GetByDate(DateTime date);
        IEnumerable<GovernmentCustody> GetByDate(DateTime dateFrom, DateTime dateTo);
        IEnumerable<GovernmentCustody> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId);
        IEnumerable<GovernmentCustody> GetNonReconciled(DateTime dateTo, int accountingManualId);
        IEnumerable<GovernmentCustody> GetCustodies();
        IEnumerable<GovernmentCustody> GetCustodies(bool isClosed);
        IEnumerable<GovernmentCustody> GetCustodies(bool isClosed, PaymentMethod paymentMethod);
        IEnumerable<GovernmentCustody> GetClosedCustodies();
        IEnumerable<GovernmentCustody> GetClosedCustodies(bool isDeported);
        GovernmentCustody GetWithDetailsById(long custodyId);
        IEnumerable<GovernmentCustody> GetBy(DocumentSearchDto searchDto);
        long GetMaxNumber();
        int GetMaxFundBook(int accountingManualId);
        int NewCustodiesCount();
        IEnumerable<long> GetCustodyImagesIds(long governmentCustodyId);
        byte[] LoadImage(long governmentCustodyImageId);
        void RemoveImage(long governmentCustodyImageId);
        GovernmentCustody GetByBondNumber(long bondNumber, int accountingManualId);
        IEnumerable<GovernmentCustody> GetByBondNumberOrBank(long bondNumber, int accountingManualId);
        bool BondNumberExisted(long bondNumber, long idToExcept);
        IEnumerable<GovernmentCustodyImage> GetWithImg(long DocId);
    }
}