using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class ReceiptBondDetailRepository : Repository<ReceiptBondDetail>, IReceiptBondDetailRepository
    {
        private UnitOfWork UnitOfWork { get; }

        private AccountingDbContext Context { get; }
        internal ReceiptBondDetailRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
            UnitOfWork = unitOfWork;
        }

        IEnumerable<ReceiptDto> IReceiptBondDetailRepository.GetByDocumentNumber(string documentNumber)
            => GetByDocumentNumber(documentNumber, 0);

        public IEnumerable<ReceiptDto> GetByDocumentNumber(string documentNumber, long receiptDetailId)
        {
            var receiptDtos = new List<ReceiptDto>();

            if (string.IsNullOrWhiteSpace(documentNumber))
                return receiptDtos;

            var receiptbonds = Context.ReceiptBonds
                .Include(b => b.ReceiptBondDetails)
                .Where(b => b.ReceiptBondDetails
                    .Any(d => d.DocumentNumber == documentNumber && d.ReceiptBondDetailId != receiptDetailId))
                .Select(b => new ReceiptDto()
                {
                    Number = b.Number,
                    Date = b.Date,
                    Type = DocumentType.Bond,
                    BondNumber = b.BondNumber,
                    Receiver = b.Receiver,
                    Receipt = b,
                    ReceiptId = b.ReceiptBondId
                }).ToList();

            receiptDtos.AddRange(receiptbonds);

            var receiptCashes = Context.ReceiptCashes
                .Include(b => b.ReceiptCashDetails)
                .Where(b => b.ReceiptCashDetails
                    .Any(d => d.DocumentNumber == documentNumber))
                .Select(b => new ReceiptDto()
                {
                    Number = b.Number,
                    Date = b.Date,
                    Type = DocumentType.Cash,
                    Receiver = b.Receiver,
                    Receipt = b,
                    ReceiptId = b.ReceiptCashId
                }).ToList();

            receiptDtos.AddRange(receiptCashes);

            return receiptDtos;
        }

        public IEnumerable<ReceiptBondDetail> GetBy(DateTime dateFrom, DateTime dateTo, string authorizationNumber)
                => Context.ReceiptBondDetails
                            .Include(d => d.ReceiptBond)
                            .Include(d => d.ToAccountingManual)
                            .Where(
                             b =>
                                 b.ReceiptBond.Date.Date >= dateFrom
                                 && b.ReceiptBond.Date.Date <= dateTo
                                 && b.AuthorizationNumber == authorizationNumber);

        public IEnumerable<ReceiptBondDetail> GetNonReconciled(DateTime dateTo, int accountingManualId)
          => Context.ReceiptBondDetails
                .Include(d => d.ReceiptBond)
                .Where(d => d.ReceiptBond.Date.Date <= dateTo.Date && d.IsReconciled == false && d.ToAccountingManualId == accountingManualId)
                .OrderBy(d => d.ReceiptBond.Date)
                .ThenBy(d => d.ReceiptBond.Number);

        public IEnumerable<ReceiptBondDetail> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId)

             => Context.ReceiptBondDetails
                .Include(b => b.ReceiptBond)
                .Where(
                    b =>
                        b.ReceiptBond.Date.Date >= dateFrom
                        && b.ReceiptBond.Date.Date <= dateTo
                        && b.ToAccountingManualId == accountingManualId);

        public bool BondNumberExisted(string bondNumber, long idToExcept)
            => Context.GovernmentBills
                .Any(b => b.BondNumber.ToString() == bondNumber || b.DebtBondNumber == bondNumber)
               || Context.GovernmentCustodies
                   .Any(b => b.BondNumber.ToString() == bondNumber)
               || Context.GovernmentCustodyDetails
                   .Any(b => b.BondNumber.ToString() == bondNumber)
               || Context.BillBonds
                   .Any(b => b.BondNumber.ToString() == bondNumber)
               || Context.BillBondDetails
                   .Any(b => b.BondNumber.ToString() == bondNumber)
               || Context.BillCashDetails
                   .Any(b => b.BondNumber.ToString() == bondNumber)
               || Context.ReceiptBonds
                   .Any(r => r.BondNumber == bondNumber)
               || Context.ReceiptBondDetails
                   .Any(r => r.BondNumber == bondNumber && r.ReceiptBondDetailId != idToExcept)
               || Context.ReceiptCashDetails
                   .Any(r => r.BondNumber == bondNumber)
               || Context.PastSuspendedBonds
                   .Any(p => p.BondNumber == bondNumber)
               || Context.CanceledBondes
                   .Any(p => p.BondNumber == bondNumber)
               || Context.EntryDetails
                        .Any(e => e.BondNumber.ToString() == bondNumber);


        public ReceiptBondDetail GetDetailWithHeader(long detailId)
        {
            return Context.ReceiptBondDetails
                .Include(d => d.ReceiptBond)
                .FirstOrDefault(d => d.ReceiptBondDetailId == detailId);
        }
    }
}