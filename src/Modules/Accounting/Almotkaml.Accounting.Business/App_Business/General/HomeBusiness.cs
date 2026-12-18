using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Business.App_Business.General
{
    public sealed class HomeBusiness : Business, IHomeBusiness
    {
        internal HomeBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        public HomeModel View()
        {
            return new HomeModel()
            {
                BillCashes = Settings.GovernmentShapeBill
                    ? UnitOfWork.GovernmentBills.NewBillsCount(PaymentMethod.Cash, ApplicationUser.Year)
                    : UnitOfWork.BillCashs.NewBillsCount(),
                BillBonds = Settings.GovernmentShapeBill
                    ? UnitOfWork.GovernmentBills.NewBillsCount(PaymentMethod.Bond,ApplicationUser.Year)
                    : UnitOfWork.BillBonds.NewBillsCount(),
                ReceiptCashes = UnitOfWork.ReceiptCashs.NewReceiptsCount(),
                ReceiptBonds = UnitOfWork.ReceiptBonds.NewReceiptsCount(),
                Custodies = Settings.GovernmentShapeBill
                    ? UnitOfWork.GovernmentCustodies.NewCustodiesCount()
                    : UnitOfWork.Custodies.NewCustodiesCount(),
                AutoEntries = UnitOfWork.Entries.NewEntriesCountExceptType(EntryType.Manual),
                ManualEntries = UnitOfWork.Entries.NewEntriesCountWithType(EntryType.Manual),
                UnReconciliated = UnitOfWork.BankReconciliations.CountUnReconciliated(Settings),
                // add by ali alherbade 20-07-2019
                adminApproval = Settings.GovernmentShapeBill
                    ? UnitOfWork.GovernmentBills.NewBillsNewBillsApprovementTypeCountCount(ApplicationUser.Year, ApprovementType.adminApproval)
                    : UnitOfWork.BillBonds.NewBillsCount(),

                referencesApproval = Settings.GovernmentShapeBill
                    ? UnitOfWork.GovernmentBills.NewBillsNewBillsApprovementTypeCountCount(ApplicationUser.Year, ApprovementType.referencesApproval)
                    : UnitOfWork.BillBonds.NewBillsCount(),

                treasuryApproval = Settings.GovernmentShapeBill
                    ? UnitOfWork.GovernmentBills.NewBillsNewBillsApprovementTypeCountCount(ApplicationUser.Year, ApprovementType.treasuryApproval)
                    : UnitOfWork.BillBonds.NewBillsCount(),
                //add by ali alherbade 20-10-2019

                GovernmentBill_AdminApproval = ApplicationUser.Permissions.GovernmentBill_AdminApproval,// ’·«ÕÌ… «⁄ „«œ «·„œÌ—
                GovernmentBill_ReferencesApproval = ApplicationUser.Permissions.GovernmentBill_ReferencesApproval,//’·«ÕÌ… «⁄ „«œ «·„—«Ã⁄
                GovernmentBill_TreasuryApproval = ApplicationUser.Permissions.GovernmentBill_TreasuryApproval,// ’·«ÕÌ… «⁄ „«œ «·Œ“Ì‰…

            };
        }
    }
}