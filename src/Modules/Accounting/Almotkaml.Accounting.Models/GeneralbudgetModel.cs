using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almotkaml.Accounting.Models
{
    public class GeneralbudgetModel
    {
        public int GrangFatherNumber { get; set; }
        public string AccountName { get; set; }                             // اسم الحساب
        public string AccountNumber { get; set; }                           // رقم الحساب
        public string AuthorizationNumber { get; set; }                     // رقم التفويض
        public decimal Value { get; set; }                                  // قيمة التفويض
        public decimal SpentBalanceToLastMonth { get; set; }                //  قيمة المصروف من التفويض حتى الشهر الماضي
        public decimal SpentBalanceForThisMonth { get; set; }               // قيمة المصروف من التفويض للشهر الحالي
        public decimal TotalSpentBalance => SpentBalanceForThisMonth + SpentBalanceToLastMonth;  // اجمالي المصروفات حتى الشهر
        public decimal NowBalance { get; set; }                             // الرصيد الحالي
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public decimal CurrentCorrelations { get; set; }                    // الارتباطات الحالية
        public decimal CorrelationsAndBalance => TotalSpentBalance + CurrentCorrelations;         //  الارتباطات والمصروفات
    }
}
