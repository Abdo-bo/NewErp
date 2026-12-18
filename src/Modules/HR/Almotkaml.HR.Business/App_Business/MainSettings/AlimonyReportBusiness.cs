using Almotkaml.HR.Models;
using System.Collections.Generic;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Repository;
using System.Linq;
using Almotkaml.HR.Domain;
using Almotkaml.Extensions;
using System;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class AlimonyReportBusiness : Business, IAlimonyReportBusiness
    {
        public AlimonyReportBusiness(HumanResource humanResource) : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
          => ApplicationUser.Permissions.AlimonyReport && permission;
        public AlimonyReportModel Prepare()
        {


            return new AlimonyReportModel()
            {
                CourtList  = UnitOfWork.Courts .GetAll().ToList(),
             
            };
        }

        public bool Refresh(AlimonyReportModel model)
        {
            model.CourtList = UnitOfWork.Courts .GetAll().ToList();
            return true ;
        }
      
        public bool View(AlimonyReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetAlimony(model.CourtId??0,model.Year, model.Month);
            var filter = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);
            if (filter.Select(p => p.IsImportExcel).FirstOrDefault() == true)
            {
                salaries = salaries.Where(s => (s.IsImportExcel == true) && (s.IsRealSalary == false) && (s.IsSuspended == false)).ToList();
            }
            else
            {
                salaries = salaries.Where(s => (s.IsImportExcel == false) && (s.IsRealSalary == true) && (s.IsSuspended == false)).ToList();
            }
            if (salaries.Count() == 0)
                return false;

            var grid = new HashSet<AlimonyReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new AlimonyReportGridRow()
                {
                     EmployeeName = salary.Employee?.GetFullName() ?? "",
                     BankBranchId = salary.Employee?.SalaryInfo?.BankBranch.BankBranchId  ??0,
                     BankBranchName =salary.Employee?.SalaryInfo?.BankBranch.Name  ??"",
                     BankId = salary.Employee?.SalaryInfo?.BankBranch.Bank .BankId  ?? 0,
                     BondNumber = salary.Employee?.SalaryInfo?.BondNumber  ?? "",
                    CourtName = salary.Employee?.SalaryInfo?.Court?.CourtName ??"",
                     JobNumber = salary.Employee?.JobInfo? .JobNumber.ToString () ?? "",
                     NationalNumber = salary.Employee ?.NationalNumber ??"",
                     Value =salary.AlimonyValue ??0,



                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }
    }

}
