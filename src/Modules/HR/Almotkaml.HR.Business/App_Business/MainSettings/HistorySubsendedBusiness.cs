using Almotkaml.Extensions;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using Almotkaml.HR.Repository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class HistorySubsendedBusiness : Business, IHistorySubsendedBusiness
    {
        public HistorySubsendedBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        protected bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.SalaryInfo && permission;

        public HistorySubsendedModel Index()
        {
            if (!HavePermission())
                return Null<HistorySubsendedModel>(RequestState.NoPermission);
            var grid1 = UnitOfWork.HistorySubsended.GetAll().Where(x=>x.IsClose==false).ToGridSingleSalary(Settings).ToList();
            var grid = UnitOfWork.HistorySubsended.GetAll().Where(s => s.IsClose == false).ToList();

            return new HistorySubsendedModel()
            {
                SingleSalaryGrid = grid1,
               
            };
        }

        public HistorySubsendedModel Index(HistorySubsendedModel model)
        {
            throw new System.NotImplementedException();
        }

        public void Refresh(HistorySubsendedModel model)
        {
            if (model == null)
                return;

            model.BankBranchList = model.BankId > 0
                ? UnitOfWork.BankBranches.GetBankBranchWithBank(model.BankId).ToList()
                : new HashSet<BankBranchListItem>();

        }

        public HistorySubsendedModel Find(int id)
        {
            throw new NotImplementedException();
        }

        public bool Save(int id, HistorySubsendedModel model)
        {
            throw new NotImplementedException();
        }

        public HistorySubsendedModel EndedSalary()
        {
            throw new NotImplementedException();
        }

        public bool CloseMonth(HistorySubsendedModel model, long suspendedTrueSalaryId, string suspendedNote)
        {
            if (!HavePermission(ApplicationUser.Permissions.Salary_Suspend))
                return false;

            if (suspendedTrueSalaryId <= 0)
                return false;
         
            var CloseHistorySubsended = UnitOfWork.HistorySubsended.GetAll().Where(s => s.HistorySubsendedId == suspendedTrueSalaryId).ToList();
           // var CloseSalary = UnitOfWork.Salaries.GetHistorySubsended().Where(x=>x.HistorySubsendedId==suspendedTrueSalaryId).ToGridSubsended().ToList();
            foreach (var g in CloseHistorySubsended)
            {
                g.Modify().IsClose(true)
                    .IsClipord(true)
                    .ISSubsended(false);
                g.ModifySalary().IsClose(g.Salary,true);


            }

            UnitOfWork.Complete(n => n.Salary_Edit);
            model.CanClose = ApplicationUser.Permissions.Salary_Edit;

            return SuccessEdit();
        }

        public bool Close(HistorySubsendedModel model)
        {
            throw new NotImplementedException();
        }
    }
}