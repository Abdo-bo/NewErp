using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class TransferHistoryRepository : Repository<TransferHistory>, ITransferHistoryRepository
    {
        private HrDbContext Context { get; }

        internal TransferHistoryRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }

        public IEnumerable<TransferHistory> GetTransferHistoryByEmployeeId(int employeeid)
        {
            return Context.TransferHistorys
            .Include(e => e.Employee)
                .Include(s => s.Unit)
                .Include(m => m.Division)
                .Include(q => q.Department)
                .Include(s => s.Center)
             .Include(e => e.Position)
            .Include(e => e.Employee)
             .ThenInclude(e => e.JobInfo)
                .Where(e => e.EmployeeId == employeeid);

        }
        public IEnumerable<TransferHistory> GetTransferHistoryByDate(int employeeid, DateTime dateFrom, DateTime dateTo)
        {
            return Context.TransferHistorys
            .Include(e => e.Employee)
                .Include(s => s.Unit)
                .Include(m => m.Division)
                .Include(q => q.Department)
                .Include(s => s.Center)
             .Include(e => e.Position)
            .Include(e => e.Employee)
             .ThenInclude(e => e.JobInfo)

                .Where(e => e.EmployeeId == employeeid && (e.Date >= dateFrom
                    && e.Date <= dateTo));
        }
        public TransferHistory GetTransferHistoryById(int TransferHistoryId)
        => Context.TransferHistorys
            .Include(e => e.Employee)
                .Include(s => s.Unit)
                .Include(m => m.Division)
                .Include(q => q.Department)
                .Include(s => s.Center)
             .Include(e => e.Position)
            .Include(e => e.Employee)
             .ThenInclude(e => e.JobInfo)
             .FirstOrDefault(d => d.TransferHistoryId == TransferHistoryId);
        public override TransferHistory Find(object id)
        {
            return Context.TransferHistorys
            .Include(e => e.Employee)
                    .Include(s => s.Unit)
                .Include(m => m.Division)
                .Include(q => q.Department)
                .Include(s => s.Center)
             .Include(e => e.Position)
            .Include(e => e.Employee)
             .ThenInclude(e => e.JobInfo)
             .FirstOrDefault(e => e.TransferHistoryId == (int)id);
        }

        public IEnumerable<TransferHistory> GetTransferHistoryByEmployee(int employeeId)
      => Context.TransferHistorys
            .Include(e => e.Employee)
                   .Include(s => s.Unit)
                .Include(m => m.Division)
                .Include(q => q.Department)
                .Include(s => s.Center)
             .Include(e => e.Position)
            .Include(e => e.Employee)
             .ThenInclude(e => e.JobInfo)
          .Where(d => d.EmployeeId == employeeId);
        public IEnumerable<TransferHistory> GetTransferHistoryByEmployee(Employee TransferHistory)
         => GetTransferHistoryByEmployee(TransferHistory.EmployeeId);

       public int GetMaxNumber(int employeeId)
        {
            throw new NotImplementedException();
        }

    }
}