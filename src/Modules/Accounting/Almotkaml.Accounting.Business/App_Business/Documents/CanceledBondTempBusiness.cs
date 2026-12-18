using Almotkaml.Accounting.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Domain;
using Almotkaml.Extensions;
using Almotkaml.Accounting.Business.Resources;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    // add by ali alherbade 20-05-2019
    class CanceledBondTempBusiness : Business, ICanceledBondTempBusiness
    {
        internal CanceledBondTempBusiness(Accounting accounting)
            : base(accounting)
        {
        }
        private bool HavePermission(bool permission = true)
           => ApplicationUser.Permissions.CanceledBondsTemp ;

        public  bool Find(CanceledBondsTempModel model,int id)
        {
            if (!HavePermission(ApplicationUser.Permissions.CanceledBondsTemp_Edit))
                return false;

            if (id <= 0)
                return false;

            var employee = UnitOfWork.CanceledBondsTemp.GetByID(Convert.ToInt32( id)).ToList();
            var grid = UnitOfWork.CanceledBondsTemp.GetAll().ToGrid();

            if (employee == null)
                return false;

            var datasources = new List<CanceledBondsTempReportGrid>();

            foreach (var item in employee)
            {
                
                    datasources.Add(new CanceledBondsTempReportGrid()
                    {
                        BondNumber = item.BondNumber,
                        Date = item.Date.FormatToString(),
                        Note = item.Note,
                        Receiver = item.Receiver,
                        Value = item.Value,
                        DetailGrid = grid,
                    });
                
            }
            model.CanceledBondsGridReport = datasources;
            return true;
        }



        /////////////////////////////////////////////////////////////////////////


        public CanceledBondsTempModel Index() => Index(0);

        public CanceledBondsTempModel Index(int bankAccountId)
        {
            if (!HavePermission())
                return Null<CanceledBondsTempModel>(RequestState.NoPermission);

            return new CanceledBondsTempModel()
            {
                BankAccountList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
                CanCreate = ApplicationUser.Permissions.CanceledBond_Create,
                CanEdit = ApplicationUser.Permissions.CanceledBond_Edit,
                CanDelete = ApplicationUser.Permissions.CanceledBond_Delete,
                Date = ApplicationUser.NowDate.FormatToString(),
                CanceledBondsGrid1 = bankAccountId > 0
                    ? UnitOfWork.CanceledBondsTemp.GetByBankAccountId(bankAccountId).ToGrid()
                    : new HashSet<CanceledBondsTempGrid>(),
                BankAccountId = bankAccountId
            };
        }

        public CanceledBondsTempModel Prepare()

        {
            if (!HavePermission(ApplicationUser.Permissions.AccountingManual_Create))
                return Null<CanceledBondsTempModel>(RequestState.NoPermission);
   
            return new CanceledBondsTempModel()
            {
                BankAccountList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
                CanCreate = ApplicationUser.Permissions.CanceledBondsTemp_Create,
                CanEdit = ApplicationUser.Permissions.CanceledBondsTemp_Edit,
                CanDelete = ApplicationUser.Permissions.CanceledBondsTemp_Delete,
                Confirm = ApplicationUser.Permissions.CanceledBondsTemp_Approve,
                CanClose = ApplicationUser.Permissions.CanceledBondsTemp_Close,
                Date = ApplicationUser.NowDate.FormatToString() ,
                CanceledBondsGrid1 = UnitOfWork.CanceledBondsTemp.GetAll().ToGrid(),/*.Where(c => c.Aprovel == false).ToGrid(),*/

                // CanceledBondsGrid2 = UnitOfWork.CanceledBondsTemp.GetAll().ToGrid(),
                //CanceledBondsGrid1 = bankAccountId > 0
                //    ? UnitOfWork.CanceledBondsTemp.GetByBankAccountId(bankAccountId).ToGrid()
                //    : new HashSet<CanceledBondsTempGrid>(),
                Division = CompanyInfo.DivisonInGovernment,
                Branch = CompanyInfo.LongName,
                ReceiverAccount =
                {
                     Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid(),
                    SingleAnalyticalLevel = Settings.SingleAnalyticalLevel,
                },
            };
        }
    
        public void Refresh(CanceledBondsTempModel model)
        {
            model.CanceledBondsGrid1 = model.BankAccountId > 0
                ? UnitOfWork.CanceledBondsTemp.GetByBankAccountId(model.BankAccountId).ToGrid()
                : new HashSet<CanceledBondsTempGrid>();


            //model.CanceledID = 0;
        }
        //code haithem 29-9-2019
        public bool Save(CanceledBondsTempModel model) => model.CanceledID > 0
            ? Edit(model)
            : Create(model);
        //code haithem 29-9-2019
        public bool Create(CanceledBondsTempModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.CanceledBondsTemp_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            //if (UnitOfWork.BankReconciliations.BondNumberExisted(model.BondNumber))
            //    return Fail(Messages.BondNumberUsed);
            if (!HavePermission(ApplicationUser.Permissions.CanceledBondsTemp_Create))
                      return Fail(RequestState.NoPermission);

                if (!ModelState.IsValid(model))
                    return false;
            var canceledBonds = CanceledBondesTemp.New(model.BondNumber, model.BankAccountId, Convert.ToDateTime(model.Date), model.Value, model.Receiver,1, model.Note,"", model.CancelDate.ToDateTime(),"");
            UnitOfWork.CanceledBondsTemp.Add(canceledBonds);

            UnitOfWork.Complete(n => n.CanceledBondsTemp_Create);
         
            Clear(model);
            return SuccessCreate();
        }
        //code haithem 29-9-2019
        public bool Edit(CanceledBondsTempModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.CanceledBondsTemp_Edit))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            var canceledBonds = UnitOfWork.CanceledBondsTemp.Find(model.CanceledID);

            if (canceledBonds == null)
                return Fail(RequestState.NotFound);

            //if (UnitOfWork.CanceledBondsTemp.BondNumberExisted(model.BondNumber, model.BankAccountId, model.Date.ToString(), model.Value, model.Receiver, model.Note))
            //    return Fail(Messages.BondNumberUsed);

            //if (canceledBonds.IsReconciled && model.Confirm == false)
            //{
            //    model.Confirm = true;
            //    return Fail(Messages.PastSuspendedBondIsReconciled);
            //}
            //if (UnitOfWork.CanceledBondsTemp.BondNumberExisted(model.BondNumber, model.BankAccountId, model.Date.ToString(), model.Value, model.Receiver, model.Note))
            //    return NameExisted();
            canceledBonds.Modify(model.BondNumber, model.BankAccountId, Convert.ToDateTime(model.Date), model.Value, model.Receiver,model.ReceiverAccountId, model.Note,model.Statement,model.CancelDate.ToDateTime(),"");

            var canceledBond = UnitOfWork.CanceledBonds.GetByBondNumber(model.BondNumber);

            if (canceledBonds == null)
                return Fail(RequestState.NotFound);
            canceledBond.Modify(model.BondNumber, model.BankAccountId, Convert.ToDateTime(model.Date), model.CancelDate.ToDateTime(), model.Value, model.Receiver, model.Note);

            UnitOfWork.Complete(n => n.CanceledBond_Edit);
            Clear(model);
            return SuccessEdit();
        }
        //code haithem 29-9-2019
        public bool Select(CanceledBondsTempModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.CanceledBondsTemp_Edit))
                return Fail(RequestState.NoPermission);

            if (model.CanceledID <= 0)
                return Fail(RequestState.BadRequest);

            var canceledBonds = UnitOfWork.CanceledBondsTemp.Find(model.CanceledID);

            if (canceledBonds == null)
                return Fail(RequestState.NotFound);

            model.Value = canceledBonds.Value;
            model.BankAccountId = canceledBonds.BankAccountId;

            model.BondNumber = canceledBonds.BondNumber;
            model.Date = canceledBonds.Date.FormatToString();
            model.CancelDate = canceledBonds.CancelDate.FormatToString();
            model.Note = canceledBonds.Note;
            model.Receiver = canceledBonds.Receiver;
            model.ReceiverAccount.AccountingManualId = canceledBonds.ReceiverAccountId??0;
            model.Statement = canceledBonds.Statement;
            model.Value = canceledBonds.Value;
            model.CanceledBondsGrid1 = UnitOfWork.CanceledBondsTemp.GetAll().ToGrid();


            return true;
        }
        //code haithem 29-9-2019
        public bool Delete(CanceledBondsTempModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.CanceledBond_Delete))
                return Fail(RequestState.NoPermission);

            if (model.CanceledID <= 0)
                return Fail(RequestState.BadRequest);

            var canceledBonds = UnitOfWork.CanceledBondsTemp.Find(model.CanceledID);

            if (canceledBonds == null)
                return Fail(RequestState.NotFound);

            if (canceledBonds.IsClosed)
                return Fail(Messages.CannotDeleteClosedDocument);
         
            UnitOfWork.CanceledBondsTemp.Remove(canceledBonds);

            if (!UnitOfWork.TryComplete(n => n.CanceledBondsTemp_Delete))
                return Fail(UnitOfWork.Message);
            Clear(model);

            return SuccessDelete();
        }


        private void Clear(CanceledBondsTempModel model)
        {
            model.CanceledID = 0;
            model.Date = DateTime.Now.FormatToString();
            model.CancelDate = DateTime.Now.FormatToString();
            model.Receiver = "";
            model.Value = 0;
            model.BondNumber = "";
            model.Note = "";
           
        }



        public bool Report(CanceledBondsTempModel model) => true;

        public CanceledBondsTempModel Report()
        {
            return new CanceledBondsTempModel()
            {
                CanceledBondsGridReport = UnitOfWork.CanceledBondsTemp.GetAll()
                .Select(b => new CanceledBondsTempReportGrid()
                {
                    Date = b.Date.FormatToString(),
                    CancelDate = b.CancelDate.FormatToString(),
                    BondNumber = b.BondNumber.ToString(),
                    Value = b.Value,
                    Note = b.Note,
                    Receiver = b.Receiver,
                  
                })
            };
        }

        public bool Approval(CanceledBondsTempModel model, int id)
        {
            if (!HavePermission(ApplicationUser.Permissions.CanceledBondsTemp_Approve))
                return Fail(RequestState.NoPermission);


            var canceledBonds = UnitOfWork.CanceledBondsTemp.Find(id);

            if (!ModelState.IsValid(model))
                return false;

            if (canceledBonds == null)
                return Fail(RequestState.NotFound);

            // canceledBonds.Modify(model.BondNumber, model.BankAccountId, Convert.ToDateTime(model.Date), model.Value, model.Receiver, model.Note);
            canceledBonds.AprovelBond();

           
           
            var canceledBonds1 = CanceledBondes.New(model.BondNumber, 
                                                    model.BankAccountId, 
                                                    Convert.ToDateTime(model.Date),
                                                    Convert.ToDateTime(model.CancelDate),
                                                    model.Value, 
                                                    model.Receiver, 
                                                    model.Note);
          
            UnitOfWork.Complete(n => n.CanceledBondsTemp_Approve);
            Clear(model);
            model.CanceledBondsGrid1 = UnitOfWork.CanceledBondsTemp.GetAll().ToGrid();
            return SuccessEdit();
        }
        public bool Close(int id)
        {
            if (!HavePermission(ApplicationUser.Permissions.CanceledBondsTemp_Close))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var _canceledBond = UnitOfWork.CanceledBondsTemp.GetWithDetailsById(id);

            if (_canceledBond == null)
                return Fail(RequestState.NotFound);

            if (_canceledBond.IsClosed)
                Fail(Messages.ErrorClose);

            _canceledBond.Close(UnitOfWork.Entries.GetMaxNumber(_canceledBond.CancelDate));

            UnitOfWork.Complete(n => n.CanceledBondsTemp_Close);

            return Success(Messages.SuccessClose);
        }

        public CanceledBondsTempModel Find(long id)
        {
            throw new NotImplementedException();
        }

        public CanceledBondsTempModel Find(int id)
        {
            throw new NotImplementedException();
        }
    }
}
