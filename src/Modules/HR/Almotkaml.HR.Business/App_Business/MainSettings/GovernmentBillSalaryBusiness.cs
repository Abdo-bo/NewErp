using System;
using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Linq;
using System.Collections.Generic;
using Almotkaml.HR.Domain.AccountingDomain;
using System.Collections.ObjectModel;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class GovernmentBillSalaryBusiness : Business, IGovernmentBillSalaryBusiness
    {
        public GovernmentBillSalaryBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }
   
        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.GovernmentBillSalary && permission;

        public GovernmentBillSalaryModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentBillSalary))
                return Null<GovernmentBillSalaryModel>(RequestState.NoPermission);

            var salaryBillItemsList = Settings.SalaryBillItems.ToDeserializedObject<List<SalaryBillItems>>();
            return new GovernmentBillSalaryModel()
            {
                CanCreate = ApplicationUser.Permissions.GovernmentBillSalary,
                CanEdit   = ApplicationUser.Permissions.GovernmentBillSalary_Edit,
                CanDelete = ApplicationUser.Permissions.GovernmentBillSalary_Delete,
                CanSubmit = ApplicationUser.Permissions.GovernmentBillSalary,
                CanDeport = ApplicationUser.Permissions.GovernmentBillSalary_Deport,

                Division  = CompanyInfo.DivisonInGovernment,
                Branch    = CompanyInfo.LongName,
                BillNumberAsString   = UnitOfWork.GovernmentBills.GetMaxNumber(DateTime.Now),
                AccountingManualList = UnitOfWork.AccountingManuals.GetAccountingManual().ToListAccounting(),
                SalaryBillItemsList  = salaryBillItemsList.ToList(),//Settings.PremiumAllSalaryFormListItem.ToDeserializedObject<List<AccountingSalaryFormListItem>>(),
                CreditManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks).ToList(),//UnitOfWork.AccountingManuals.GetAccountingManual().ToList(),
                 },
                DebtManualForm =
                {
                    Grid =UnitOfWork.AccountingManuals.GetAccountingManual().ToList(),
                },
            };
        }
        public void Refresh(GovernmentBillSalaryModel model)
        {
            int bankOrTreasuryId;
            bankOrTreasuryId =  Settings.Banks;
            
            model.CreditManualForm.Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(bankOrTreasuryId).ToList();

            if (model.Date != null)
            {
                model.BillNumberAsString = UnitOfWork.GovernmentBills.GetMaxNumber(model.Date.ToDateTime());
            }

            if (model.CreditAccountingManualId > 0)
            {
               
                model.FundBook = UnitOfWork.GovernmentBills.GetMaxFundBook(model.CreditAccountingManualId);

                model.FundBooks = UnitOfWork.GovernmentBills.GetMaxFundBook(model.CreditAccountingManualId, model.Date.ToDateTime());

            }
            else
            {
                model.FundBook = 0;
            }             
            var accountingManual = model.CreditAccountingManualId > 0
                ? UnitOfWork.AccountingManuals.FindAccountig(model.CreditAccountingManualId)
                : null;
            var accountingSalaryList = new Collection<AccountingSalaryFormListItem>();
            if (model.AccountingSalaryFormList.Any(p => p.IsSelected==true))
            {            
                foreach (var acc in model.AccountingSalaryFormList.Where(p => p.IsSelected))
                {
                    var dto = new AccountingSalaryFormListItem()
                    {
                        ID= acc.ID,
                        Name = acc.Name,
                        IsSelected = acc.IsSelected,
                        AccountingManualId = acc.AccountingManualId,
                        ManualName = acc.ManualName,
                        SalaryForm = acc.SalaryForm,
                        Value= acc.Value,
                    };
                    accountingSalaryList.Add(dto);
                }
                model.AccountingSalaryFormList = accountingSalaryList.ToList();
            }


        }


        public bool Create(GovernmentBillSalaryModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentBillSalary))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;



            //**Insert To Tbl GovernmentBill*****************************************************
            DateTime directlyDate = DateTime.MinValue.Date;
            DateTime monthDate = new DateTime(model.Year?? directlyDate.Year, model.Month?? directlyDate.Month, 1);

            model.Value = model.AccountingSalaryFormList?.Select(a=>a.Value)?.Sum()??0;

           var governmentBillSalary = GovernmentBillSalary.New(
                model.BillTitle,
                0,
                model.CreditAccountingManualId,
                model.DebtAccountingManualId ,
               Convert.ToInt32(model.Number),
              PaymentMethod.Bond,
                model.BillNumberAsString,
                model.BondDate.ToDateTime() ,
                Convert.ToInt32(model.BondNumber??0) ,
                Settings.CostCenter ,
                model.Date.ToDateTime(),
                 false,
                 null,
                 null,
               model.Value,
                 0,
                 model.FundBook,
                 model.FundBookAsString ,
                false,
                 false,
                 model.Receiver,
                 model.RecordNumber,
                 0,
                null,
                 model.Statement,
                "",
               ApprovementType.Non,
              ApprovementType.Non,
              ApprovementType.Non,
                null,
                0,false,monthDate
            );

            var governmentBillSalary2 = GovernmentBillSalary.New(
               model.BillTitle,    
               model.CreditAccountingManualId,
               model.DebtAccountingManualId,
              Convert.ToInt32(model.Number),
               model.Date.ToDateTime(),             
              model.Value,
                model.FundBook,
                model.FundBookAsString,model.Receiver, false, monthDate
            );

            UnitOfWork.GovernmentBillSalaries.Add(governmentBillSalary);
            UnitOfWork.Complete(n => n.GovernmentBillSalary_Create, "قام بالإضافه على  أذونات الصرف");

            model.BillId = UnitOfWork.GovernmentBillSalaries.GetAll().LastOrDefault().GovernmentBillSalaryId;// governmentBillSalary.GovernmentBillSalaryId;
            foreach (var acc in model.AccountingSalaryFormList.Where(p => p.IsSelected))
            {
                var gbDetails = GovernmentBillDetailSalary.New(
                    model.BillId, 
                    acc.Value??0, 
                    monthDate,
                    acc.AccountingManualId??0,
                    model.Statement,//تفاصيل إذن الصرف
                    acc.AccountingManualId
                    );               
               governmentBillSalary.GovernmentBillDetailSalaries.Add(gbDetails);
            }
            UnitOfWork.Complete(n => n.GovernmentBillSalary_Create, "قام بالإضافه على تفاصيل أذونات الصرف");
            //**********************************************************

            Clear(model);

            //*******************************************************
            return SuccessCreate();
        }


        private void Clear(GovernmentBillSalaryModel model)
        {
           
        }

        public bool Select(GovernmentBillSalaryModel model)
        {
            throw new NotImplementedException();
        }

        public bool Edit(GovernmentBillSalaryModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentBillSalary_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var governmentBill = UnitOfWork.GovernmentBillSalaries.Find(model.BillId);

            if (governmentBill == null)
                return Fail(RequestState.NotFound);

            if (model.Date != null)
            {
                model.BillNumberAsString = UnitOfWork.GovernmentBills.GetMaxNumber(model.Date.ToDateTime());
            }

            if (model.CreditAccountingManualId > 0)
            {

                model.FundBook = UnitOfWork.GovernmentBills.GetMaxFundBook(model.CreditAccountingManualId);

                model.FundBooks = UnitOfWork.GovernmentBills.GetMaxFundBook(model.CreditAccountingManualId, model.Date.ToDateTime());

            }
            else
            {
                model.FundBook = 0;
            }
            model.Value = model.AccountingSalaryFormGrid?.Select(a => a.Value)?.Sum() ?? 0;
            DateTime? _BoundDate = model.BondDate.ToDateTime();

            var modifier = governmentBill.Modify();
            modifier.Authorization(null)
                    .CreditAccount(model.CreditAccountingManualId, model.Value,model.FundBook,model.FundBooks, model.BillNumberAsString)
                    .CostCenter(Settings.CostCenter)
                    .Date(model.Date.ToDateTime())
                    .BondDate(_BoundDate)
                    .Receiver(model.Receiver)
                    .RecordNumber(model.RecordNumber)
                    .Statement(model.Statement)
                    .NoExtraDebtAccount()
                    .Date(model.Date.ToDateTime());

            modifier.Confirm();

            UnitOfWork.Complete(n => n.GovernmentBillSalary_Edit, "قام بالتعديل على أذونات الصرف");
            return SuccessEdit();
        }
        public bool EditDetail(GovernmentBillSalaryModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentBillSalary_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var governmentBillSalary = UnitOfWork.GovernmentBillSalaries.Find(model.BillId);

            if (governmentBillSalary == null)
                return Fail(RequestState.NotFound);

            DateTime directlyDate = DateTime.MinValue.Date;
            DateTime monthDate = new DateTime(model.Year ?? directlyDate.Year, model.Month ?? directlyDate.Month, 1);

            foreach (var acc in model.AccountingSalaryFormList.Where(p => p.IsSelected))
            {
                var gbDetails = GovernmentBillDetailSalary.New(
                    model.BillId,
                    acc.Value ?? 0,
                    monthDate,
                    acc.AccountingManualId ?? 0,
                    model.Statement,//تفاصيل إذن الصرف
                    acc.AccountingManualId
                    );
                governmentBillSalary.GovernmentBillDetailSalaries.Add(gbDetails);
            }
            

            UnitOfWork.Complete(n => n.GovernmentBillSalary_Edit, "قام بالتعديل على أذونات الصرف");
            return SuccessEdit();
        }

        public bool DeleteDetail(GovernmentBillSalaryModel model)
        {

            if (!HavePermission(ApplicationUser.Permissions.GovernmentBillSalary_Delete))
                return Fail(RequestState.NoPermission);

            if (model.BillDetailId <= 0)
                return Fail(RequestState.BadRequest);

            var gbDetails = UnitOfWork.GovernmentBillDetailSalaries.Find(model.BillDetailId);

            if (gbDetails == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.GovernmentBillDetailSalaries.Remove(gbDetails);
            if (!UnitOfWork.TryComplete(n => n.GovernmentBillSalary_Delete, "قام بحذف من تفاصيل أذونات الصرف"))
                return Fail(UnitOfWork.Message);

            return SuccessDelete();
        }
        public bool Delete(GovernmentBillSalaryModel model)
        {

            if (!HavePermission(ApplicationUser.Permissions.GovernmentBillSalary_Delete))
                return Fail(RequestState.NoPermission);

            if (model.BillId <= 0)
                return Fail(RequestState.BadRequest);

            var gBill = UnitOfWork.GovernmentBillSalaries.Find(model.BillId);

            if (gBill == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.GovernmentBillSalaries.Remove(gBill);
            if (!UnitOfWork.TryComplete(n => n.GovernmentBillSalary_Delete, "قام بحذف من أذنات الصرف"))
                return Fail(UnitOfWork.Message);

            return SuccessDelete();
        }
        public GovernmentBillIndexModel Index()
        {
            if (!HavePermission())
                return Null<GovernmentBillIndexModel>(RequestState.NoPermission);
            var acc = UnitOfWork.AccountingManuals.GetAllAccountig();
            var gBill = UnitOfWork.GovernmentBills.GetAllAccountig();
            return new GovernmentBillIndexModel()
            {
               
                BillGrid = UnitOfWork.GovernmentBillSalaries.GetBills().BillToGrid(acc,gBill),
                CanCreate = ApplicationUser.Permissions.GovernmentBillSalary,
                CanEdit = ApplicationUser.Permissions.GovernmentBillSalary_Edit,
                CanDelete = ApplicationUser.Permissions.GovernmentBillSalary_Delete,
                CanClose = ApplicationUser.Permissions.GovernmentBillSalary,
                CanDeport= ApplicationUser.Permissions.GovernmentBillSalary_Deport,
            };
        }

        public bool Deport(long id,GovernmentBillSalaryModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentBillSalary_Deport))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var governmentBill = UnitOfWork.GovernmentBillSalaries.GetWithBillById(id);

            if (governmentBill == null)
                return Fail(RequestState.NotFound);

            governmentBill.GovernmentBillDeport(true);

            //**Insert To Tbl GovernmentBill From AccountingDB*****************************************************
            var govBill = new GovernmentBill()
            {
                AuthorizationId = null,
                CreditAccountId = governmentBill.CreditAccountId,
                DebtAccountId = governmentBill.GovernmentBillDetailSalaries.FirstOrDefault().DebtAccountId,
                Number = governmentBill.Number,
                PaymentMethod = PaymentMethod.Bond,
                BillNumberAsString = governmentBill.BillNumberAsString,// "3-3",
                BondDate = governmentBill.BondDate,// DateTime.Now.Date,
                BondNumber = governmentBill.BondNumber,
                CostCenterId = Settings.CostCenter,
                Date = governmentBill.Date,// DateTime.Now.Date,
                DebtAccountIsReconciled = false,
                EntryId = null,
                ExtraValue = null,
                Value = governmentBill.Value,
                ExtraDebtAccountId = null,
                FundBook = governmentBill.FundBook,
                FundBookAsString = governmentBill.FundBookAsString,
                IsClosed = false,
                IsReconciled = false,
                Receiver = governmentBill.Receiver,
                RecordNumber = governmentBill.RecordNumber,
                StampTax = null,
                StampTaxAccountId = null,
                Statement = governmentBill.Statement,
                _CreatedBy = 1,
                _DateCreated = DateTime.Now.Date,
                _DateModified = DateTime.Now.Date,
                _ModifiedBy = 0,
                DebtBondNumber = "",
                AdminApproval = 0,
                ReferencesApproval = 0,
                TreasuryApproval = 0,
                RejectedReason = null,
                IsSalariesBill=true,
    };
            UnitOfWork.GovernmentBills.AddAccountig(govBill);
            UnitOfWork.Complete(n => n.GovernmentBillSalary_Create, "قام بـترحيل إذن الصرف");
            //***************************************************************
            long _governmentBillId = UnitOfWork.GovernmentBills.GetAllAccountig().LastOrDefault().GovernmentBillId;// governmentBillSalary.GovernmentBillSalaryId;
            foreach (var acc in governmentBill.GovernmentBillDetailSalaries.ToList())
            {
                var gbDetails = new GovernmentBillDetail()
                   {
                    GovernmentBillId= _governmentBillId,
                   Value= acc?.Value ?? 0,
                    DebtAccountId= acc?.DebtAccountId ?? 0,
                  Statement=  model.Statement,//تفاصيل إذن الصرف
                   ExtraDebtAccountId= acc?.DebtAccountId??0,
                   };
                govBill.AddDetails(gbDetails);
                //UnitOfWork.GovernmentBills.AddAccountig(govBill);
            }
            //**********************************************************
            governmentBill.UpdateGovernmentBillId(_governmentBillId);
            UnitOfWork.Complete(n => n.GovernmentBillSalary_Create, "قام بـترحيل إذن الصرف");

            return true;
        }

        public bool Deport(GovernmentBillSalaryModel model)
            => Deport(model.BillId,model) ? Success("تم ترحيل إذن صرف من المرتبات إلى نظام المحاسبة بنجاح") 
            : Fail("حدث خطأ أثناء محاولة ترحيل إذن صرف من المرتبات!!");

        public GovernmentBillSalaryModel Prepare(GovernmentBillSalaryModel model)
        {
                   
            var salaryBillItemsList = Settings.SalaryBillItems.ToDeserializedObject<List<SalaryBillItems>>();
            if (salaryBillItemsList == null)
            {
               return model;
            }

            return new GovernmentBillSalaryModel()
            {
                Month=model.Month,
                Year=model.Year,
                AccountingSalaryFormList=model.AccountingSalaryFormList,

                CanCreate = ApplicationUser.Permissions.GovernmentBillSalary,
                CanEdit = ApplicationUser.Permissions.GovernmentBillSalary_Edit,
                CanDelete = ApplicationUser.Permissions.GovernmentBillSalary_Delete,
                CanSubmit = ApplicationUser.Permissions.GovernmentBillSalary,
                CanDeport = ApplicationUser.Permissions.GovernmentBillSalary_Deport,
                Division = CompanyInfo.DivisonInGovernment,
                Branch = CompanyInfo.LongName,
                BillNumberAsString = UnitOfWork.GovernmentBills.GetMaxNumber(DateTime.Now),
                AccountingManualList = UnitOfWork.AccountingManuals.GetAccountingManual().ToListAccounting(),
                SalaryBillItemsList = salaryBillItemsList.ToList(),//Settings.PremiumAllSalaryFormListItem.ToDeserializedObject<List<AccountingSalaryFormListItem>>(),
                CreditManualForm =
                {
                    Grid = UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks).ToList(),//UnitOfWork.AccountingManuals.GetAccountingManual().ToList(),
                 },
                DebtManualForm =
                {
                    Grid =UnitOfWork.AccountingManuals.GetAccountingManual().ToList(),
                },
            };
        }

        public bool DeleteImage(long billSalaryImageId)
        {
            throw new NotImplementedException();
        }

        public GovernmentBillSalaryModel Find(long id)
        {
            if (!HavePermission(ApplicationUser.Permissions.GovernmentBillSalary_Edit))
                return Null<GovernmentBillSalaryModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<GovernmentBillSalaryModel>(RequestState.BadRequest);

            var governmentBill = UnitOfWork.GovernmentBillSalaries.GetWithBillById(id);

            if (governmentBill == null)
                return Null<GovernmentBillSalaryModel>(RequestState.NotFound);
            var acc = UnitOfWork.AccountingManuals.GetAllAccountig();
            var accountingSalaryFormGrid = UnitOfWork.GovernmentBillSalaries.GetBillsByDetails(id)
                .SelectMany(g=>g.GovernmentBillDetailSalaries).ToGridGBillDetail(acc); //Settings.PremiumAllSalaryFormListItem.ToDeserializedObject<List<AccountingSalaryFormListItem>>().ToList()

            return new GovernmentBillSalaryModel()
            {
                CanCreate = ApplicationUser.Permissions.GovernmentBillSalary,
                CanEdit = ApplicationUser.Permissions.GovernmentBillSalary_Edit,
                CanDelete = ApplicationUser.Permissions.GovernmentBillSalary_Delete,
                CanSubmit = ApplicationUser.Permissions.GovernmentBillSalary,
                CanDeport = ApplicationUser.Permissions.GovernmentBillSalary_Deport,
                BondDate = governmentBill.BondDate.FormatToString(),
                BillNumberAsString = governmentBill.BillNumberAsString ?? governmentBill.Number.ToString(),
                FundBookAsString = governmentBill.FundBookAsString ?? governmentBill.FundBook.ToString(),
                Number = governmentBill.Number,
                Date = governmentBill.Date.FormatToString(),
                AccountingManualList = UnitOfWork.AccountingManuals.GetAccountingManual().ToListAccounting(),
                BondNumber = governmentBill.BondNumber,

                BillId = governmentBill.GovernmentBillSalaryId,
                Receiver = governmentBill.Receiver,
                Value = governmentBill.Value,
                AccountingSalaryFormGrid = accountingSalaryFormGrid,//Settings.PremiumAllSalaryFormListItem.ToDeserializedObject<List<AccountingSalaryFormListItem>>(),
                CreditManualForm =
                {
                     AccountingManualId=governmentBill?.CreditAccountId??0,
                     Grid = governmentBill?.CreditAccountId==null?
                            UnitOfWork.AccountingManuals.GetManualWithChilds(Settings.Banks).ToList()
                            : UnitOfWork.AccountingManuals.GetManualWithChilds(governmentBill.CreditAccountId).ToList(),//UnitOfWork.AccountingManuals.GetAccountingManual().ToList(),
                 },
                DebtManualForm =
                {
                    Grid =UnitOfWork.AccountingManuals.GetAccountingManual().ToList(),
                },
                BillTitle= governmentBill.BillTitle,
                RecordNumber = governmentBill.RecordNumber,
                Division = CompanyInfo.DivisonInGovernment,
                Branch = CompanyInfo.LongName,
                FundBook = governmentBill.FundBook,
                Statement=governmentBill.Statement,
                Month= governmentBill?.MonthDate.Month??0,
                Year= governmentBill?.MonthDate.Year??0,
            };
        }

        public byte[] LoadImage(long billSalaryImageId)
        {
            throw new NotImplementedException();
        }

        public bool Save(GovernmentBillSalaryModel model) => model.BillId > 0
            ? Edit(model)
            : Create(model);

        public bool Search(GovernmentBillIndexModel model)
        {
            throw new NotImplementedException();
        }

    }
}