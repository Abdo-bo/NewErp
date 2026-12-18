using Almotkaml.Accounting.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Repository.Dtos;
using Almotkaml.Extensions;
using Almotkaml.Accounting.Business.Resources;

namespace Almotkaml.Accounting.Business.App_Business.Documents
{
    // add by ali alherbade 20-05-2019
    class CanceledBondBusiness : Business, ICanceledBondBusiness
    {
        internal CanceledBondBusiness(Accounting accounting)
            : base(accounting)
        {
        }
        private bool HavePermission(bool permission = true)
           => ApplicationUser.Permissions.CanceledBonds ;

        public CanceledBondsModel Find(long id)
        {
            throw new NotImplementedException();
        }

        public CanceledBondsModel Index()
        {
            if (!HavePermission())
                return Null<CanceledBondsModel>(RequestState.NoPermission);

            return new CanceledBondsModel()
            {
                //_CreatedBy = UnitOfWork.s
                DateFrom = ApplicationUser.BeginOfYear.FormatToString(),
                DateTo = ApplicationUser.EndOfYear.FormatToString(),
                BankAccountList = UnitOfWork.AccountingManuals.GetChildrenFromManual(Settings.Banks).ToList(),
                CanceledBondsGrid = UnitOfWork.CanceledBonds.GetWithAccountingName().ToGrid()
                
            };
        }
        public bool Search(CanceledBondsModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            model.CanceledBondsGrid = UnitOfWork.CanceledBonds.GetBy(new CanceledBondSearchDto()
            {
                DateTo = model.DateTo.ToDateTime(),
                DateFrom = model.DateFrom.ToDateTime(),
                BondNumber = model.BondNumber ,
                BankAccountId = model.BankAccountId ?? 0,
            }).ToGrid();

            return model.CanceledBondsGrid.Any() || Fail(Messages.NoResults);
        }
    }
}
