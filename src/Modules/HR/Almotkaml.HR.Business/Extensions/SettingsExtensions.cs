using Almotkaml.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.Extensions
{
    public static class SettingsExtensions
    {
        public static IList<SalaryFormReportListItem> ToList(this IEnumerable<SalaryFormReportList> sf)
        => sf.Select(s => new SalaryFormReportListItem()
        {
            ID = s.GetHashCode(),
            Name = typeof(SalaryFormReportList).DisplayFieldName(s.ToString()),
            SalaryForm = s,
            IsSelected = false,
        }).ToList();
        public static IList<AccountingSalaryFormListItem> ToList(this IEnumerable<SalariesItems> sf)
     => sf.Select(s => new AccountingSalaryFormListItem()
     {
         ID = s.GetHashCode(),
         Name = typeof(SalariesItems).DisplayFieldName(s.ToString()),
         SalaryForm = s,
         IsSelected = false,
     }).ToList();

        public static IList<AccountsListItem> ToListSalaryBill(this IEnumerable<SalariesItems> sf)
         => sf.Select(s => new AccountsListItem()
         {
             ID = s.GetHashCode(),
             Name = typeof(SalariesItems).DisplayFieldName(s.ToString()),
             SalaryBill = s,
             AccountingManualId = 0,
             AccountName = "",
         }).ToList();
    }
}
