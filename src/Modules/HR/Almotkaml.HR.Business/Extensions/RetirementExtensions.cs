using Almotkaml.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.Extensions
{
    public static class RetirementExtensions
    {
        public static IEnumerable<RetirementGridRow> ToRetirementGrid(this IEnumerable<Employee> employees)
            => employees.Select(d => new RetirementGridRow()
            {
                EmployeeId = d.EmployeeId,
                ArabicFullName = d.GetFullName(),
                DepartmentName = d.JobInfo?.Department?.Name,
                JobNumber = d.JobInfo?.JobNumber.ToString (),
                NationalNumber = d.NationalNumber,
                DivisionName = d.JobInfo?.Division?.Name,
                CenterName = d.JobInfo?.Center?.Name,
            });
        public static IEnumerable<EndContractGridRow> ToEndContractGrid(this IEnumerable<Employee> employees)
            => employees.Select(d => new EndContractGridRow()
            {
                EmployeeId = d.EmployeeId,
                ArabicFullName = d.GetFullName(),
                DepartmentName = d.JobInfo?.Department?.Name,
                JobNumber = d.JobInfo?.JobNumber.ToString() ?? "",
                NationalNumber = d.NationalNumber,
                DivisionName = d.JobInfo?.Division?.Name,
                CenterName = d.JobInfo?.Center?.Name,
                DateTo = d.JobInfo?.EmploymentValues?.ContractDateTo.FormatToString()
            });
    }
}