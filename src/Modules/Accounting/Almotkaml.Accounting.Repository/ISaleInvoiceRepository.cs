using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface ISaleInvoiceRepository : IRepository<SaleInvoice>, ILimitedInDemoRepository
    {
        //IEnumerable<SaleInvoice> GetByDate(DateTime date);
        //IEnumerable<SaleInvoice> GetByDate(DateTime dateFrom, DateTime dateTo);
        //IEnumerable<SaleInvoice> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId);
        //IEnumerable<SaleInvoice> GetNonReconciled(DateTime dateTo, int accountingManualId);
        IEnumerable<SaleInvoice> GetBills();
        IEnumerable<SaleInvoice> GetBills(bool isClosed);
        //IEnumerable<SaleInvoice> GetClosedBills();
        //IEnumerable<SaleInvoice> GetClosedBills(bool isDeported);
        SaleInvoice GetWithDetailsById(long billId);
        //SaleInvoice GetById(long billId);
         IEnumerable<SaleInvoice> GetById(long SaleInvoiceId);
        IEnumerable<SaleInvoice> GetBy(DocumentSearchDto searchDto);
        long GetMaxNumber();
        //int NewBillsCount();
        //bool BondNumberExisted(long bondNumber, long idToExcept);
        //SaleInvoice GetByBondNumber(long bondNumber, int accountingManualId);
        //IEnumerable<SaleInvoice> GetByBondNumberOrBankSaleInvoice(long bondNumber, int accountingManualId);

    }
}