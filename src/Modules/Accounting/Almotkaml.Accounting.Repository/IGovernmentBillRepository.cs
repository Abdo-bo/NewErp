using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Repository;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IGovernmentBillRepository : IRepository<GovernmentBill>, ILimitedInDemoRepository
    {
        IEnumerable<GovernmentBill> GetByDate(DateTime date);
        IEnumerable<GovernmentBill> GetByDate(DateTime dateFrom, DateTime dateTo);
        IEnumerable<GovernmentBill> GetCreditBy(DateTime dateFrom, DateTime dateTo, int accountingManualId);
        IEnumerable<GovernmentBill> GetDebtBy(DateTime dateFrom, DateTime dateTo, int accountingManualId);
        IEnumerable<GovernmentBill> GetNonReconciledCredit(DateTime dateTo, int accountingManualId);
        IEnumerable<GovernmentBill> GetNonReconciledDebt(DateTime dateTo, int accountingManualId);
        IEnumerable<GovernmentBill> GetBills();
        IEnumerable<GovernmentBill> GetBills(bool isClosed);
        /// <summary>
        /// جلب بيانات اذن الصرف بناءا على سنة
        /// add by ali alherbade 14-07-2019
        /// </summary>
        /// <param name="isClosed"></param>
        /// <param name="Year"></param>
        /// <returns></returns>
        IEnumerable<GovernmentBill> GetBills(bool isClosed, int Year); 
         IEnumerable<GovernmentBill> GetBills(bool isClosed, PaymentMethod paymentMethod);
        IEnumerable<GovernmentBill> GetSalariesBills(int Year);
        /// <summary>
        ///  جلب بيانات اذن الصرف بناءا على سنةونوع الفاتورة وحالة الفاتور مقفلة او مفتوحة
        /// add by ali alherbade 14-07-2019
        /// </summary>
        /// <param name="isClosed"></param>
        /// <param name="Year"></param>
        /// <returns></returns>
        IEnumerable<GovernmentBill> GetBills(bool isClosed, PaymentMethod paymentMethod, int Year);
        /// <summary>
        /// تقوم بجلب البيانات من اذن الصرف في تم الاعتماد
        /// </summary>
        /// <param name="isClosed">اقفال المستند</param>
        /// <param name="adminApproval">اعتماد المدير</param>
        /// <param name="treasuryApproval">اعتماد الخزينة</param>
        /// <param name="referencesApproval">اعتماد المراجع</param>
        /// <returns></returns>
        IEnumerable<GovernmentBill> GetBills(bool isClosed, ApprovementType adminApproval, ApprovementType referencesApproval, ApprovementType treasuryApproval);
        IEnumerable<GovernmentBill> GetClosedBills();
        GovernmentBill GetWithDetailsById(long billId);

        IEnumerable<GovernmentBill> GetClosedBills(bool isDeported);
        IEnumerable<GovernmentBill> GetBy(DocumentSearchDto searchDto);
        long GetMaxNumber();
        long GetMaxNumber2(DateTime date);
        string GetMaxNumber(DateTime date);
        int GetMaxFundBook(int accountingManualId);
        //add by ali alherbade 19-05-2019
        string GetMaxFundBook(int accountingManualId, DateTime date);
        //20-07-2019
        int NewBillsNewBillsApprovementTypeCountCount(int Year, ApprovementType approvementType);
        //
        int NewBillsCount(PaymentMethod paymentMethod, int Year);
        IEnumerable<GovernmentBillImage> GetWithImg(long DocId);
        IEnumerable<long> GetBillImagesIds(long governmentBillId);
        byte[] LoadImage(long governmentBillImageId);
        void RemoveImage(long governmentBillImageId);
        GovernmentBill GetByBondNumber(long bondNumber, int accountingManualId);
        IEnumerable<GovernmentBill> GetByBondNumberOrBank(long bondNumber, int accountingManualId);
        bool BondNumberExisted(long bondNumber, long idToExcept);
    }
}