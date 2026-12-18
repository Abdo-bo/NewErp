using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface ICustodyRepository : IRepository<Custody>, ILimitedInDemoRepository
    {
        IEnumerable<Custody> GetByDate(DateTime dateFrom, DateTime dateTo);
        IEnumerable<Custody> GetByDate(DateTime date);
        IEnumerable<Custody> GetCustodies();
        IEnumerable<Custody> GetCustodies(bool isClosed);
        IEnumerable<Custody> GetClosedCustodies();
        IEnumerable<Custody> GetClosedCustodies(bool isDeported);
        Custody GetWithDetailsById(long custodyId);
        IEnumerable<Custody> GetBy(DocumentSearchDto searchDto);
        long GetMaxNumber();
        int NewCustodiesCount();
        IEnumerable<GovernmentCustodyImage> GetWithImg(long DocId);
    }
}