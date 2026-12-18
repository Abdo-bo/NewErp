using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class BillBondDetailRepository : Repository<BillBondDetail>, IBillBondDetailRepository
    {
        private readonly UnitOfWork _unitOfWork;
        private AccountingDbContext Context { get; }

        internal BillBondDetailRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            _unitOfWork = unitOfWork;
            Context = context;
        }

        public IEnumerable<BillBondDetail> GetBy(DateTime dateFrom, DateTime dateTo, string authorizationNumber)
                => Context.BillBondDetails
                            .Include(d => d.BillBond)
                            .Include(d => d.FromAccountingManual)
                            .Where(
                             b =>
                                 b.BillBond.Date.Date >= dateFrom
                                 && b.BillBond.Date.Date <= dateTo
                                 && b.AuthorizationNumber == authorizationNumber);
        public IEnumerable<BillDto> GetByDocumentNumber(string documentNumber)
            => GetByDocumentNumber(documentNumber, 0);

        public IEnumerable<BillDto> GetByDocumentNumber(string documentNumber, long billDetailId)
        {
            var billDtos = new List<BillDto>();

            if (string.IsNullOrWhiteSpace(documentNumber))
                return billDtos;

            var billbonds = Context.BillBonds
                .Include(b => b.BillBondDetails)
                .Where(b => b.BillBondDetails
                    .Any(d => d.DocumentNumber == documentNumber && d.BillBondDetailId != billDetailId))
                .Select(b => new BillDto()
                {
                    Number = b.Number,
                    Date = b.Date,
                    Type = DocumentType.Bond,
                    BondNumber = b.BondNumber.ToString(),
                    Receiver = b.Receiver,
                    Bill = b,
                    BillId = b.BillBondId
                }).ToList();

            billDtos.AddRange(billbonds);

            var billCashes = Context.BillCashes
                .Include(b => b.BillCashDetails)
                .Where(b => b.BillCashDetails
                    .Any(d => d.DocumentNumber == documentNumber))
                .Select(b => new BillDto()
                {
                    Number = b.Number,
                    Date = b.Date,
                    Type = DocumentType.Cash,
                    Receiver = b.Receiver,
                    Bill = b,
                    BillId = b.BillCashId
                }).ToList();

            billDtos.AddRange(billCashes);

            return billDtos;
        }

        public IEnumerable<BillBondDetail> GetNonReconciled(DateTime dateTo, int accountingManualId)
            => Context.BillBondDetails
                .Include(d => d.BillBond)
                .Where(d => d.BillBond.Date.Date <= dateTo.Date && d.IsReconciled == false && d.FromAccountingManualId == accountingManualId)
                .OrderBy(d => d.BillBond.Date)
                .ThenBy(d => d.BillBond.Number);

        public IEnumerable<BillBondDetail> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId)
             => Context.BillBondDetails
                .Include(b => b.BillBond)
                .Where(
                    b =>
                        b.BillBond.Date.Date >= dateFrom
                        && b.BillBond.Date.Date <= dateTo
                        && b.FromAccountingManualId == accountingManualId);

        public bool BondNumberExisted(string bondNumber, long idToExcept)
        {
            long value;
            long.TryParse(bondNumber, out value);

            return Context.GovernmentBills
                .Any(b => b.BondNumber == value || b.DebtBondNumber == bondNumber)
                   || Context.GovernmentCustodies
                       .Any(b => b.BondNumber == value)
                   || Context.GovernmentCustodyDetails
                       .Any(b => b.BondNumber == bondNumber)
                   || Context.BillBonds
                       .Any(b => b.BondNumber == value)
                   || Context.BillBondDetails
                       .Any(b => b.BondNumber == bondNumber && b.BillBondDetailId != idToExcept)
                   || Context.BillCashDetails
                       .Any(b => b.BondNumber == bondNumber)
                   || Context.ReceiptBonds
                       .Any(r => r.BondNumber == bondNumber)
                   || Context.ReceiptBondDetails
                       .Any(r => r.BondNumber == bondNumber)
                   || Context.ReceiptCashDetails
                       .Any(r => r.BondNumber == bondNumber)
                   || Context.PastSuspendedBonds
                       .Any(p => p.BondNumber == bondNumber)
                   || Context.CanceledBondes
                       .Any(p => p.BondNumber == bondNumber)
                   || Context.EntryDetails
                        .Any(e => e.BondNumber.ToString() == bondNumber);
        }

        public BillBondDetail GetDetailWithHeader(long detailId) => Context.BillBondDetails
            .Include(d => d.BillBond)
            .FirstOrDefault(d => d.BillBondDetailId == detailId);
    }
}