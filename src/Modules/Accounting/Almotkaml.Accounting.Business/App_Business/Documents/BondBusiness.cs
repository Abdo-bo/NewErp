using Almotkaml.Accounting.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Resources;
using Almotkaml.Accounting.Business.Resources;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    // add by ali alherbade 20-05-2019
    class BondBusiness : Business, IBondBusiness
    {
        internal BondBusiness(Accounting accounting)
            : base(accounting)
        {
        }
        private bool HavePermission(bool permission = true)
           => ApplicationUser.Permissions.Bond ;

        public  bool Find(BondModel model,int id)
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
                        Date = item.Date.ToString(),
                        Note = item.Note,
                        Receiver = item.Receiver,
                        Value = item.Value,
                        DetailGrid = grid,
                    });
                
            }
            model.CanceledBondsGridReport = datasources;
            return true;
        }

      //  public BondModel Index() => Index(0);

        public BondModel Index(long? bondNumber, int? bankAccountId)
        {
            if (!HavePermission())
                return Null<BondModel>(RequestState.NoPermission);

            var grid = UnitOfWork.GovernmentBills.GetByBondNumberOrBank(bondNumber ?? 0, bankAccountId ?? 0)
                .Select(r => new BondGrid
                {
                    BondID = r.GovernmentBillId,
                    BankAccountId = r.CreditAccountId,
                    BankAccountName = r.CreditAccount?.Name,
                    BondNumber = r.BondNumber.ToString(),
                    Date = r.Date.ToString(),
                    Value = r.Value,
                    Category = nameof(GovernmentBill),
                    Note = Titles.GovernmentBills,
                }).ToList();
            var grid2 = UnitOfWork.GovernmentCustodies.GetByBondNumberOrBank(bondNumber ?? 0, bankAccountId ?? 0)
               .Select(r => new BondGrid
               {
                   BondID = r.GovernmentCustodyId,
                   BankAccountId = r.CreditAccountId??0,
                   BankAccountName = r.CreditAccount?.Name,
                   BondNumber = r.BondNumber.ToString(),
                   Date = r.Date.ToString(),
                   Value = 0,
                   Category = nameof(GovernmentCustody),
                   Note =r.Note + Titles.GovernmentCustodies,
               }).ToList();
            grid.AddRange(grid2);
            return new BondModel()
            {
                BankAccountList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
                CanCreate = ApplicationUser.Permissions.Bond_Create,
                CanEdit = ApplicationUser.Permissions.Bond_Edit,
                CanDelete = ApplicationUser.Permissions.Bond_Delete,
                Date = ApplicationUser.NowDate,
                BondGrid=grid,
        //        BondGrid = UnitOfWork.GovernmentBills.GetByBondNumberOrBank(bondNumber ?? 0, bankAccountId ?? 0)
        //        .Select(r => new BondGrid {
        //            BondID= r.GovernmentBillId,
        //            BankAccountId=r.CreditAccountId,
        //            BankAccountName=r.CreditAccount?.Name,
        //            BondNumber=r.BondNumber.ToString(),
        //            Date=r.Date.ToString(),
        //            Value=r.Value,
        //            Note= Titles.GovernmentBills,
        //}),
                //BondGrid =  new HashSet<BondGrid>(),
                BankAccountId = bankAccountId??0,
            };
        }

        public BondModel Prepare()

        {
            if (!HavePermission(ApplicationUser.Permissions.AccountingManual_Create))
                return Null<BondModel>(RequestState.NoPermission);
            var grid = UnitOfWork.GovernmentBills.GetAll().Where(s=>s.BondNumber != null)
                        .Select(r => new BondGrid
                        {
                            BondID = r.GovernmentBillId,
                            BankAccountId = r.CreditAccountId,
                            BankAccountName = r.CreditAccount?.Name,
                            BondNumber = r.BondNumber.ToString(),
                            Date = r.Date.ToString(),
                            Value = r.Value,
                            Category= nameof(GovernmentBill),
                            Note = Titles.GovernmentBills,
                        }).ToList();
            var grid2 = UnitOfWork.GovernmentCustodies.GetAll().Where(s => s.BondNumber != null)
               .Select(r => new BondGrid
               {
                   BondID = r.GovernmentCustodyId,
                   BankAccountId = r.CreditAccountId ?? 0,
                   BankAccountName = r.CreditAccount?.Name,
                   BondNumber = r.BondNumber.ToString(),
                   Date = r.Date.ToString(),
                   Value = 0,
                   Category = nameof(GovernmentCustody),
                   Note = r.Note + Titles.GovernmentCustodies,
               }).ToList();
            grid.AddRange(grid2);
            return new BondModel()
            {
                BankAccountList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
                CanCreate = ApplicationUser.Permissions.CanceledBondsTemp_Create,
                CanEdit = ApplicationUser.Permissions.CanceledBondsTemp_Edit,
                CanDelete = ApplicationUser.Permissions.CanceledBondsTemp_Delete,
                Date = ApplicationUser.NowDate,
                BondGrid = grid.OrderBy(g=>g.BondNumber),/*.Where(c => c.Aprovel == false).ToGrid(),*/

                // CanceledBondsGrid2 = UnitOfWork.CanceledBondsTemp.GetAll().ToGrid(),
                //CanceledBondsGrid1 = bankAccountId > 0
                //    ? UnitOfWork.CanceledBondsTemp.GetByBankAccountId(bankAccountId).ToGrid()
                //    : new HashSet<CanceledBondsTempGrid>(),
            };
        }

        public bool Search(BondModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;
            if (Settings.GovernmentShapeBill== true)
            {
                var grid = UnitOfWork.GovernmentBills.GetByBondNumberOrBank(model.BondNumber, model.BankAccountId)
                .Select(r => new BondGrid
                {
                BondID = r.GovernmentBillId,
                BankAccountId = r.CreditAccountId,
                BankAccountName = r.CreditAccount?.Name,
                BondNumber = r.BondNumber.ToString(),
                Date = r.Date.ToString(),
                Value = r.Value,
                Category = nameof(GovernmentBill),
                Note = Titles.GovernmentBills,
                }).ToList();
                var grid2 = UnitOfWork.GovernmentCustodies.GetByBondNumberOrBank(model.BondNumber, model.BankAccountId)
                   .Select(r => new BondGrid
                   {
                       BondID = r.GovernmentCustodyId,
                       BankAccountId = r.CreditAccountId ?? 0,
                       BankAccountName = r.CreditAccount?.Name,
                       BondNumber = r.BondNumber.ToString(),
                       Date = r.Date.ToString(),
                       Value = 0,
                       Category = nameof(GovernmentCustody),
                       Note = r.Note + Titles.GovernmentCustodies,
                   }).ToList();
                grid.AddRange(grid2);

                model.BondGrid = grid;

                return model.BondGrid.Any() || Fail(Messages.NoResults);
            }
            else
            {
                var grid = UnitOfWork.BillBonds.GetByBondNumberOrBankBillBond(model.BondNumber, model.BankAccountId)
               .Select(r => new BondGrid
               {
                   BondID = r.BillBondId,
                   BankAccountId = r.ToAccountingManualId,
                   BankAccountName = r.ToAccountingManual?.Name,
                   BondNumber = r.BondNumber.ToString(),
                   Date = r.Date.ToString(),
                   Value = r.BillBondDetails?.Sum(g=>g.Value)??0,
                   Category = nameof(GovernmentBill),
                   Note = Titles.GovernmentBills,
               }).ToList();
             
                model.BondGrid = grid;
                return model.BondGrid.Any() || Fail(Messages.NoResults);

            }

        }
        //public void Refresh(BondModel model)
        //{
        //    model.CanceledBondsGrid1 = model.BankAccountId > 0
        //        ? UnitOfWork.CanceledBondsTemp.GetByBankAccountId(model.BankAccountId).ToGrid()
        //        : new HashSet<CanceledBondsTempGrid>();


        //    //model.CanceledID = 0;
        //}

        //public bool Select(BondModel model)
        //{
        //    if (!HavePermission(ApplicationUser.Permissions.CanceledBondsTemp_Edit))
        //        return Fail(RequestState.NoPermission);

        //    if (model.CanceledID <= 0)
        //        return Fail(RequestState.BadRequest);

        //    var canceledBonds = UnitOfWork.CanceledBondsTemp.Find(model.CanceledID);

        //    if (canceledBonds == null)
        //        return Fail(RequestState.NotFound);

        //    model.Value = canceledBonds.Value;
        //    model.BankAccountId = canceledBonds.AccountingManualId;

        //    model.BondNumber = canceledBonds.BondNumber;
        //    model.Date = canceledBonds.Date;
        //    model.Note = canceledBonds.Note;
        //    model.Receiver = canceledBonds.Receiver;

        //    model.CanceledBondsGrid1 = UnitOfWork.CanceledBondsTemp.GetAll().ToGrid();


        //    return true;
        //}

        //private void Clear(BondModel model)
        //{
        //    model.CanceledID = 0;
        //    model.Date = DateTime.Now;
        //    model.Receiver = "";
        //    model.Value = 0;
        //    model.BondNumber = "";
        //    model.Note = "";

        //}



        //public bool Report(BondModel model) => true;

        //public BondModel Report()
        //{
        //    return new BondModel()
        //    {
        //        CanceledBondsGridReport = UnitOfWork.CanceledBondsTemp.GetAll()
        //        .Select(b => new CanceledBondsTempReportGrid()
        //        {
        //            Date = b.Date.ToString(),
        //            BondNumber = b.BondNumber.ToString(),
        //            Value = b.Value,
        //            Note = b.Note,
        //            Receiver = b.Receiver,

        //        })
        //    };
        //}

        //public BondModel Find(long id)
        //{
        //    throw new NotImplementedException();
        //}

        //public BondModel Find(int id)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
