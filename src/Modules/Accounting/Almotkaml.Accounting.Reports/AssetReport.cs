using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almotkaml.Accounting.Reports
{
    //تقرير الاصول الجديدة / المستبعدة ali alherbade 23-10-2019
    public class AssetReport
    {
        public int AssetId { get; set; }                            //
        public int AssetGroupId { get; set; }                       //
        public string AssetGroupName { get; set; }                     //
        public string Number { get; set; }                             //رقم الاصل
        public string AssetName { get; set; }    //
        public string ShortDescription { get; set; }     //وصف الاصل
        public string PurchaseDate { get; set; }    // تاريخ الشراء
        public decimal cost { get; set; }    //التكلفة
        public int DepreciationRate { get; set; } // معدل الاستهلاك
        public decimal PastTotalDepreciationValue { get; set; }    //مجمع الإهلاك السابق
        public string UseDate { get; set; }    //تاريخ الاستعمال
        public decimal DepreciationValue { get; set; }                   //قسط الاهلاك
        public decimal TotalDepreciationValue { get; set; }         //مجمع الإهلاك
        public decimal TotalRemaining { get; set; }                 //صافي القيمة

        
    }

    //تقرير كل الاصول add by ali alherbade 23-10-2019
    public class AssetReportAll
    {
        public decimal FirstDurationBalance { get; set; }           // رصيد اول المدة
        public decimal NewBalance { get; set; }                     // الرصيد الجديد
        public decimal SupsendedBalance { get; set; }               // قيمة المستبعدة
        public decimal Result { get; set; }                         // النتيجة
    }
}
