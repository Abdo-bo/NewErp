using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace Almotkaml.HR.Models
{
    public class AlimonyReportModel
    {
        public IEnumerable<AlimonyReportGridRow> Grid { get; set; } = new HashSet<AlimonyReportGridRow>();

        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Month))]
        public int Month { get; set; }
        public int IsLegal { get; set; }

        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1950, 2250, ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Year ))]
        public int Year { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Court ))]
        public int? CourtId { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BookNumber))]
        public string BookNumber { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BookDate))]
        public string  BookDate { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.InstrumentNumber ))]
        public string InstrumentNumber { get; set; }
        public decimal? Sumtion { get; set; }

        public IEnumerable<CourtListItem> CourtList { get; set; } = new HashSet<CourtListItem>();
       
    }

    public class AlimonyReportGridRow
    {
        public int BankId { get; set; }
        public string JobNumber { get; set; }
        public string EmployeeName { get; set; }
        public string NationalNumber { get; set; }
        public string BondNumber { get; set; }
        public decimal Value { get; set; }
        public decimal Rest { get; set; }
        public string BankBranchName { get; set; }
        public int BankBranchId { get; set; }
        public string CourtName { get; set; }
        public string LICJobNumber { get; set; }
    }
}
