using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class FiscalYearModel
    {
        public int FiscalYearId { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Range(1900, 3000, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.TrueYear))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Year))]
        public int Year { get; set; }
        public bool CanCreate { get; set; }
        public bool CanDelete { get; set; }
        public bool CanClose { get; set; }
        public bool CanOpen { get; set; }
        public IEnumerable<FiscalYearGridRow> Grid { get; set; } = new HashSet<FiscalYearGridRow>();
    }

    public class FiscalYearGridRow
    {
        public int FiscalYearId { get; set; }
        public int Year { get; set; }
        public bool IsClosed { get; set; }
    }
}