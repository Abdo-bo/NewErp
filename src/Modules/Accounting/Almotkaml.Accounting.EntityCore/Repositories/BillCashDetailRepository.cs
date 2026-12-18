using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class BillCashDetailRepository : Repository<BillCashDetail>, IBillCashDetailRepository
    {
        private AccountingDbContext Context { get; }
        internal BillCashDetailRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public IEnumerable<BillCashDetail> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId)
            => Context.BillCashDetails
                .Include(d => d.BillCash)
                .Where(
                    b =>
                        b.BillCash.Date.Date >= dateFrom
                        && b.BillCash.Date.Date <= dateTo
                        && b.FromAccountingManualId == accountingManualId);

        public IEnumerable<BillCashDetail> GetNonReconciled(DateTime dateTo, int accountingManualId)
            => Context.BillCashDetails
                .Include(d => d.BillCash)
                .Where(d => d.BillCash.Date.Date <= dateTo.Date && d.IsReconciled == false && d.FromAccountingManualId == accountingManualId)
                .OrderBy(d => d.BillCash.Date)
                .ThenBy(d => d.BillCash.Number);

        public IEnumerable<BillCashDetail> GetBy(DateTime dateFrom, DateTime dateTo, string authorizationNumber)
             => Context.BillCashDetails
                            .Include(d => d.BillCash)
                            .Include(d => d.FromAccountingManual)
                            .Where(
                             b =>
                                 b.BillCash.Date.Date >= dateFrom
                                 && b.BillCash.Date.Date <= dateTo
                                 && b.AuthorizationNumber == authorizationNumber);


        IEnumerable<BillDto> IBillCashDetailRepository.GetByDocumentNumber(string documentNumber)
            => GetByDocumentNumber(documentNumber, 0);

        public IEnumerable<BillDto> GetByDocumentNumber(string documentNumber, long billDetailId)
        {
            var billDtos = new List<BillDto>();

            if (string.IsNullOrWhiteSpace(documentNumber))
                return billDtos;

            var billbonds = Context.BillBonds
                .Include(b => b.BillBondDetails)
                .Where(b => b.BillBondDetails
                    .Any(d => d.DocumentNumber == documentNumber))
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
                    .Any(d => d.DocumentNumber == documentNumber && d.BillCashDetailId != billDetailId))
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
                   .Any(b => b.BondNumber.ToString() == bondNumber && b.BillCashDetailId != idToExcept)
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

        public BillCashDetail GetDetailWithHeader(long detailId) => Context.BillCashDetails
            .Include(d => d.BillCash)
            .FirstOrDefault(d => d.BillCashDetailId == detailId);

        public bool AuthorizationNumberExisted(string authorizationNumber) => Context.BillCashDetails
            .Any(d => d.AuthorizationNumber == authorizationNumber);

        public bool AuthorizationNumberExisted(string authorizationNumber, long billDetailId) => Context.BillCashDetails
            .Any(d => d.AuthorizationNumber == authorizationNumber && d.BillCashDetailId != billDetailId);

        public bool DocumentNumberExisted(string documentNumber) => Context.BillCashDetails
            .Any(d => d.DocumentNumber == documentNumber);

        public bool DocumentNumberExisted(string documentNumber, long billDetailId) => Context.BillCashDetails
            .Any(d => d.DocumentNumber == documentNumber && d.BillCashDetailId != billDetailId);
    }
}