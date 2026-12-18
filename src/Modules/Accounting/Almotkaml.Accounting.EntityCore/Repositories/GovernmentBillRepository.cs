using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using Almotkaml.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class GovernmentBillRepository : Repository<GovernmentBill>, IGovernmentBillRepository
    {
        private AccountingDbContext Context { get; }
        internal GovernmentBillRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public IEnumerable<GovernmentBill> GetByDate(DateTime dateFrom, DateTime dateTo) => Context.GovernmentBills
            .Include(b => b.CostCenter)
            .Include(b => b.CreditAccount)
            .ThenInclude(b => b.Parent)
            .Include(b => b.ExtraDebtAccount)
            .Include(b => b.DebtAccount)
             .ThenInclude(b => b.Parent)
            .Where(b => b.Date >= dateFrom && b.Date <= dateTo);

        public IEnumerable<GovernmentBill> GetCreditBy(DateTime dateFrom, DateTime dateTo, int accountingManualId)
            => Context.GovernmentBills
                .Include(b => b.CreditAccount)
                .Include(b => b.ExtraDebtAccount)
                .Include(b => b.StampTaxAccount)
                .Include(b => b.DebtAccount)
                .ThenInclude(d => d.Parent)
                .Where(
                    b =>
                        b.Date.Date >= dateFrom
                        && b.Date.Date <= dateTo
                        && b.CreditAccountId == accountingManualId);
        public IEnumerable<GovernmentBill> GetDebtBy(DateTime dateFrom, DateTime dateTo, int accountingManualId)
            => Context.GovernmentBills
                .Include(b => b.CreditAccount)
                .Include(b => b.ExtraDebtAccount)
                .Include(b => b.DebtAccount)
                .ThenInclude(d => d.Parent)
                .Where(
                    b =>
                        b.Date.Date >= dateFrom
                        && b.Date.Date <= dateTo
                        && b.DebtAccountId == accountingManualId);

        public IEnumerable<GovernmentBill> GetNonReconciledCredit(DateTime dateTo, int accountingManualId)
        {
            var ReconicelBond = Context.BankReconciliationDetails
             .Include(b => b.BankReconciliation)
             .Where(d => d.BankReconciliation.DateTo <= dateTo.Date
             && d.BankReconciliation.BankAccountId == accountingManualId);

            return Context.GovernmentBills
                .Include(b => b.CreditAccount)
                .Include(b => b.ExtraDebtAccount)
                .Include(b => b.DebtAccount)
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date
                    //&& d.IsReconciled == false
                    && d.CreditAccountId == accountingManualId).Where(x => !ReconicelBond.Any(e => e.BondNumber.Equals(x.BondNumber)));


        }
        //=> Context.GovernmentBills
        //    .Include(b => b.CreditAccount)
        //    .Include(b => b.ExtraDebtAccount)
        //    .Include(b => b.DebtAccount)
        //    .Where(
        //        d =>
        //            d.Date.Date <= dateTo.Date
        //        && d.IsReconciled == false
        //        && d.CreditAccountId == accountingManualId);

        public IEnumerable<GovernmentBill> GetNonReconciledDebt(DateTime dateTo, int accountingManualId)
        {
            var ReconicelBond = Context.BankReconciliationDetails
           .Include(b => b.BankReconciliation)
           .Where(d => d.BankReconciliation.DateTo <= dateTo.Date
           && d.BankReconciliation.BankAccountId == accountingManualId);

            return Context.GovernmentBills
                .Include(b => b.CreditAccount)
                .Include(b => b.ExtraDebtAccount)
                .Include(b => b.DebtAccount)
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date
                    && d.DebtAccountIsReconciled == false
                    && d.DebtAccountId == accountingManualId)
                    .Where(x => !ReconicelBond.Any(e => e.BondNumber.Equals(x.BondNumber)));


        }


        public IEnumerable<GovernmentBill> GetByDate(DateTime date) => Context.GovernmentBills
            .Include(b => b.CreditAccount)
            .Include(b => b.ExtraDebtAccount)
            .Include(b => b.DebtAccount)
            .Where(b => b.Date == date.Date);

        public IEnumerable<GovernmentBill> GetBills() => GetBills(true);

        public IEnumerable<GovernmentBill> GetBills(bool isClosed) => Context.GovernmentBills
            .Include(b => b.Entry)
            .Include(b => b.CreditAccount)
            .Include(b => b.ExtraDebtAccount)
            .Include(b => b.DebtAccount)
            .Where(b => b.IsClosed == isClosed);

        public IEnumerable<GovernmentBill> GetSalariesBills(int year) 
            => Context.GovernmentBills
           .Include(b => b.Entry)
           .Include(b => b.CreditAccount)
           .Include(b => b.ExtraDebtAccount)
           .Include(b => b.DebtAccount)
           .Where(b => b.Date.Year== year && b.IsSalariesBill);

        /// <summary>
        /// جلب كل اذونات الصرف بناءا على السنة الحالية و حالة اذا كان مقفل او مفتوح
        /// add by ali alherbade 14-07-2019
        /// </summary>
        /// <param name="isClosed"></param>
        /// <param name="Year">السنة الحالية</param>
        /// <returns></returns>
        public IEnumerable<GovernmentBill> GetBills(bool isClosed, int Year) => Context.GovernmentBills
            .Include(b => b.Entry)
            .Include(b => b.CreditAccount)
            .Include(b => b.ExtraDebtAccount)
            .Include(b => b.DebtAccount)
            .Where(b => b.IsClosed == isClosed && b.Date.Year == Year && !b.IsSalariesBill);

        public IEnumerable<GovernmentBill> GetBills(bool isClosed, PaymentMethod paymentMethod) => Context.GovernmentBills
            .Include(b => b.Entry)
            .Include(b => b.CreditAccount)
            .Include(b => b.ExtraDebtAccount)
            .Include(b => b.DebtAccount)
            .Where(b => b.IsClosed == isClosed && b.PaymentMethod == paymentMethod && !b.IsSalariesBill);

        public IEnumerable<GovernmentBill> GetBills(bool isClosed, PaymentMethod paymentMethod, int Year) => Context.GovernmentBills
           .Include(b => b.Entry)
           .Include(b => b.CreditAccount)
           .Include(b => b.ExtraDebtAccount)
           .Include(b => b.DebtAccount)
           .Where(b => b.IsClosed == isClosed && b.PaymentMethod == paymentMethod && b.Date.Year == Year && !b.IsSalariesBill);
        /// <summary>
        /// Get all Bills By isClose and one or all approvment
        /// </summary>
        /// <param name="isClosed">اقفال المستند</param>
        /// <param name="adminApproval">اعتماد المدير</param>
        /// <param name="referencesApproval">اعتماد المراجع</param>
        /// <param name="treasuryApproval">اعتماد الخزينة</param>
        /// <returns></returns>
        public IEnumerable<GovernmentBill> GetBills(bool isClosed, ApprovementType adminApproval, ApprovementType referencesApproval, ApprovementType treasuryApproval)
        {
            return Context.GovernmentBills
            .Include(b => b.Entry)
            .Include(b => b.CreditAccount)
            .Include(b => b.ExtraDebtAccount)
            .Include(b => b.DebtAccount)
            .Where(b => b.IsClosed == isClosed ||
                        b.AdminApproval == adminApproval ||
                        b.ReferencesApproval == referencesApproval ||
                        b.TreasuryApproval == treasuryApproval && !b.IsSalariesBill)
            .OrderBy(o => o.RecordNumber );
        }

        public IEnumerable<GovernmentBill> GetClosedBills() => GetClosedBills(true);

        public IEnumerable<GovernmentBill> GetClosedBills(bool isDeported) => Context.GovernmentBills
            .Include(b => b.Entry)
            .Include(b => b.CreditAccount)
            .Include(b => b.ExtraDebtAccount)
            .Include(b => b.DebtAccount)
            .Where(b => b.IsClosed && b.Entry.IsDeported == isDeported);

        public GovernmentBill GetWithDetailsById(long governmentBillId) => Context.GovernmentBills
            .Include(b => b.Entry)
            .ThenInclude(e => e.EntryDetails)
            .Include(b => b.CostCenter)
            .Include(b => b.CreditAccount)
            .ThenInclude(b => b.Parent)
            .Include(b => b.ExtraDebtAccount)
            .ThenInclude(b => b.Parent)
            .Include(b => b.StampTaxAccount)
            .ThenInclude(b => b.Parent)
            .Include(b => b.DebtAccount)
            .ThenInclude(b => b.Parent)
            .Include(b => b.GovernmentBillDetails)
            .ThenInclude(b => b.Authorization)
            .FirstOrDefault(b => b.GovernmentBillId == governmentBillId);

        public IEnumerable<GovernmentBill> GetBy(DocumentSearchDto searchDto)
        {
            if (searchDto.Type == DocumentType.Cash)
            {
                var governmentBills = Context.GovernmentBills
                               .Include(b => b.Entry)
                               .ThenInclude(e => e.EntryDetails)
                               .Include(b => b.CostCenter)
                               .Include(b => b.CreditAccount)
                               .Include(b => b.ExtraDebtAccount)
                               .Include(b => b.DebtAccount)
                               .Where(b => b.Date.Date >= searchDto.DateFrom.Date && b.Date.Date <= searchDto.DateTo.Date && b.IsClosed && b.BondNumber == null);
                if (searchDto.AccountId > 0)
                    governmentBills = governmentBills.Where(g => g.CreditAccountId == searchDto.AccountId);

                if (searchDto.State == EntryState.All)
                    return governmentBills;

                if (searchDto.Type == DocumentType.Bond)
                    governmentBills = governmentBills.Where(g => g.PaymentMethod == PaymentMethod.Bond);

                if (searchDto.Type == DocumentType.Cash)
                    governmentBills = governmentBills.Where(g => g.PaymentMethod == PaymentMethod.Cash);
                var deported = searchDto.State == EntryState.Deported;

                return governmentBills.Where(e => e.Entry.IsDeported == deported);

            }

            else
            {
                var governmentBills01 = Context.GovernmentBills
                       .Include(b => b.Entry)
                       .ThenInclude(e => e.EntryDetails)
                       .Include(b => b.CostCenter)
                       .Include(b => b.CreditAccount)
                       .Include(b => b.ExtraDebtAccount)
                       .Include(b => b.DebtAccount)
                       .Where(b => b.Date.Date >= searchDto.DateFrom.Date && b.Date.Date <= searchDto.DateTo.Date && b.IsClosed && b.BondNumber != null);
                if (searchDto.AccountId > 0)
                    governmentBills01 = governmentBills01.Where(g => g.CreditAccountId == searchDto.AccountId);

                if (searchDto.State == EntryState.All)
                    return governmentBills01;

                if (searchDto.Type == DocumentType.Bond)
                    governmentBills01 = governmentBills01.Where(g => g.PaymentMethod == PaymentMethod.Bond);

                if (searchDto.Type == DocumentType.Cash)
                    governmentBills01 = governmentBills01.Where(g => g.PaymentMethod == PaymentMethod.Cash);

                var deported = searchDto.State == EntryState.Deported;

                return governmentBills01.Where(e => e.Entry.IsDeported == deported);
            }


        }

        public long GetMaxNumber()
            => Context.GovernmentBills.Max(b => b.Number) + 1;

        public long GetMaxNumber2(DateTime date)
        {
            var begin = new DateTime(date.Year, date.Month, 1);
            var end = new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
            var Month = date.Month;
            // جلب اخر قيمة في الجدول
            var LastNumber = Context.GovernmentBills
                .Where(e => e.Date >= begin && e.Date <= end)
                .Max(b => b.Number) + 1;
            return LastNumber;
        }

        // add by ali alherbade 18-5-2019

        public string GetMaxNumber(DateTime date)
        {
            var begin = new DateTime(date.Year, date.Month, 1);
            var end = new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
            var Month = date.Month;
            // جلب اخر قيمة في الجدول
            var LastNumber = Context.GovernmentBills
                .Where(e => e.Date >= begin && e.Date <= end)
                .Max(b => b.Number) + 1;

            return Month + "-" + LastNumber;
        }

        public string GetMaxFundBook(int accountingManualId, DateTime date)
        {
            var begin = new DateTime(date.Year, date.Month, 1);
            var end = new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));

            // جلب اكبر قيمة لرقم اذن الصرف
            var maxInBills = Context.GovernmentBills
                .Where(g => g.CreditAccountId == accountingManualId
                        && g.Date >= begin && g.Date <= end)
                .Max(g => g.FundBook) + 1;

            var maxInBillsString = date.Month + "-" + maxInBills;
            //جلب اكبر قيمة لصندوق الخزينة
            var maxInCustodies = Context.GovernmentCustodies
                .Where(g => g.Type == CustodyType.Recover
                        && g.CreditAccountId == accountingManualId
                        && g.Date >= begin && g.Date <= end)
                .Max(g => g.FundBook) + 1;

            var maxInCustodiesString = date.Month + "-" + maxInBills;
            // التحقق من اذا كانت قيمة صندوق الخزنة فارغ يتم ارجاع قيمة اذن الصرف
            if (maxInCustodiesString == null)
                return maxInBillsString;

            if (maxInBills > maxInCustodies)
                return maxInBillsString;
            else
                return maxInCustodiesString;

        }
        // end 

        public int GetMaxFundBook(int accountingManualId)
        {
            var maxInBills = Context.GovernmentBills
                .Where(g => g.CreditAccountId == accountingManualId)
                .Max(g => g.FundBook) + 1;

            var maxInCustodies = Context.GovernmentCustodies
                .Where(g => g.Type == CustodyType.Recover && g.CreditAccountId == accountingManualId)
                .Max(g => g.FundBook) + 1;

            if (maxInCustodies == null)
                return maxInBills;

            return maxInBills > maxInCustodies.Value ? maxInBills : maxInCustodies.Value;
        }
        /// <summary>
        /// Count New Bills By Payment And Year
        /// </summary>
        /// <param name="paymentMethod"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public int NewBillsCount(PaymentMethod paymentMethod, int year)
            => Context.GovernmentBills
            .Count(b => !b.IsClosed &&
                   b.PaymentMethod == paymentMethod &&
                   b.Date.Year == year && !b.IsSalariesBill);
        public IEnumerable<long> GetBillImagesIds(long governmentBillId)
            => Context.GovernmentBillImages
                .Where(b => b.GovernmentBillId == governmentBillId)
                .Select(b => b.GovernmentBillImageId);

        public byte[] LoadImage(long governmentBillImageId)
            => Context.GovernmentBillImages.Find(governmentBillImageId)?.Image;

        public void RemoveImage(long governmentBillImageId)
        {
            var image = Context.GovernmentBillImages.Find(governmentBillImageId);
            if (image == null)
                return;
            Context.GovernmentBillImages.Remove(image);
        }

        public GovernmentBill GetByBondNumber(long bondNumber, int accountingManualId)
            => Context.GovernmentBills.SingleOrDefault(
                r => r.BondNumber == bondNumber && r.CreditAccountId == accountingManualId);

        public IEnumerable<GovernmentBill> GetByBondNumberOrBank(long bondNumber, int accountingManualId)
          => Context.GovernmentBills.Include(g => g.CreditAccount).Where(
              r => r.BondNumber == bondNumber && r.CreditAccountId == accountingManualId);


        public bool BondNumberExisted(long bondNumber, long idToExcept)
        {
            var stringBondNumber = bondNumber.ToString();

            return Context.GovernmentBills
                .Any(
                    b =>
                        (b.BondNumber == bondNumber && b.GovernmentBillId != idToExcept) ||
                        b.DebtBondNumber == stringBondNumber)
                   || Context.GovernmentCustodies
                       .Any(b => b.BondNumber == bondNumber)
                   || Context.GovernmentCustodyDetails
                       .Any(b => b.BondNumber == stringBondNumber)
                   || Context.BillBonds
                       .Any(b => b.BondNumber == bondNumber)
                   || Context.BillBondDetails
                       .Any(b => b.BondNumber == stringBondNumber)
                   || Context.BillCashDetails
                       .Any(b => b.BondNumber == stringBondNumber)
                   || Context.ReceiptBonds
                       .Any(r => r.BondNumber == stringBondNumber)
                   || Context.ReceiptBondDetails
                       .Any(r => r.BondNumber == stringBondNumber)
                   || Context.ReceiptCashDetails
                       .Any(r => r.BondNumber == stringBondNumber)
                   || Context.PastSuspendedBonds
                       .Any(p => p.BondNumber == stringBondNumber)
                   || Context.CanceledBondes
                       .Any(p => p.BondNumber == stringBondNumber)
                   || Context.EntryDetails
                        .Any(e => e.BondNumber == bondNumber);
        }
        //add by ali alherbade 
        public int NewBillsNewBillsApprovementTypeCountCount(int Year, ApprovementType approvementType)
        {
            Check.MoreThanZero(Year, nameof(Year));
            Check.NotNull(approvementType, nameof(approvementType));

            var entity = Context.GovernmentBills
                                .Where(b => !b.IsClosed &&
                                       b.Date.Year == Year);

            if (approvementType == ApprovementType.adminApproval)
                return entity.Count(b => b.AdminApproval != ApprovementType.Approval &&
                                         b.ReferencesApproval != ApprovementType.Approval &&
                                         b.TreasuryApproval != ApprovementType.Approval);

            if (approvementType == ApprovementType.referencesApproval)
                return entity.Count(b => b.AdminApproval == ApprovementType.Approval &&
                                         b.ReferencesApproval != ApprovementType.Approval &&
                                         b.TreasuryApproval != ApprovementType.Approval);

            if (approvementType == ApprovementType.treasuryApproval)
                return entity.Count(b => b.AdminApproval == ApprovementType.Approval &&
                                         b.ReferencesApproval == ApprovementType.Approval &&
                                         b.TreasuryApproval != ApprovementType.Approval);

            return 0;
        }
        //

        public IEnumerable<GovernmentBillImage> GetWithImg(long DocId)
            => Context.GovernmentBillImages
            .Include(b => b.GovernmentBill)
            .ThenInclude(g => g.CreditAccount)
            .Include(b => b.GovernmentBill)
            .ThenInclude(g => g.ExtraDebtAccount)
            .Include(b => b.GovernmentBill)
            .ThenInclude(g => g.DebtAccount)
            .Where(b => b.GovernmentBillId == DocId);
        //public int NewBillsNewBillsApprovementTypeCountCount(int Year, ApprovementType approvementType)
        //{
        //    throw new NotImplementedException();
        //}

        //public int NewBillsNewBillsApprovementTypeCountCount(int Year, ApprovementType approvementType)
        //{
        //    Check.MoreThanZero(Year, nameof(Year));
        //    Check.NotNull(approvementType, nameof(approvementType));

        //    var entity = Context.GovernmentBills
        //                        .Where(b => !b.IsClosed &&
        //                               b.Date.Year == Year);
        //    int a = 1;
        //    //if (approvementType == ApprovementType.adminApproval)
        //    //    return entity.Count(b => b.AdminApproval == false && b.ReferencesApproval == false && b.TreasuryApproval == false);

        //    //if (approvementType == ApprovementType.referencesApproval)
        //    //    return entity.Count(b => b.AdminApproval == true && b.ReferencesApproval == false && b.TreasuryApproval == false);

        //    //if (approvementType == ApprovementType.adminApproval)
        //    //    return entity.Count(b => b.AdminApproval == true && b.ReferencesApproval == true && b.TreasuryApproval == false);

        //    return 1;
        //}
    }
}