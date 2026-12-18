using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR.Models
{
    public class AbstractClipboardBankingReportModel
    {
        public IEnumerable<AbstractClipboardBankingReportGridRow> Grid { get; set; } = new HashSet<AbstractClipboardBankingReportGridRow>();


        public int IsLegal { get; set; }

        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Month ))]
        public int Month { get; set; }

        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1950, 2250, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Year ))]
        public int Year { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Bank))]
        public int? BankId { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.BankBranch))]
        public int? BankBranchId { get; set; }

        public IEnumerable<BankListItem> BankList { get; set; } = new HashSet<BankListItem>();
        public IEnumerable<BankBranchListItem> BankBranchList { get; set; } = new HashSet<BankBranchListItem>();
    }
   

    

    public class AbstractClipboardBankingReportGridRow
    {
        public int BankId { get; set; }
        public string BankName { get; set; }
        public string JobNumber { get; set; }
        public string EmployeeName { get; set; }
        public string NationalNumber { get; set; }
        public string BondNumber { get; set; }
        public decimal FinalySalary { get; set; }
        public string BankBranchName { get; set; }
        public int BankBranchId { get; set; }
        public string FinancialNumber { get; set; }
        public string LICJobNumber { get; set; }
    }
}
