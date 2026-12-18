using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Models;
using System;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class RetirementBusiness : Business, IRetirementBusiness
    {
        public RetirementBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.Retirement && permission;

        public RetirementModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.Retirement))
                return Null<RetirementModel>(RequestState.NoPermission);
            var grid = UnitOfWork.Employees.GetEndContractEmployee()
                .Where(e => ((DateTime.Now.AddMonths(+1)).Date == e.JobInfo?.EmploymentValues?.ContractDateTo?.Date
                                || ((DateTime.Now.Date) >= e.JobInfo.EmploymentValues?.ContractDateTo?.Date))
                                && e.JobInfo.EmploymentValues?.ContractDateTo?.Date != DateTime.MinValue.Date);

            return new RetirementModel()
            {
                RetirementGrid = UnitOfWork.Employees.GetRetirementEmployee().ToRetirementGrid(),
                EndContractGrid = grid.ToEndContractGrid(),
            };
        }
    }
}