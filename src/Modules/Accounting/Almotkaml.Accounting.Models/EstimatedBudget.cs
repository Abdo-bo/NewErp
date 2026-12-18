using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class EstimatedBudgetIndexModel
    {
        public IEnumerable<EstimatedBudgetGridRow> Grid { get; set; } = new HashSet<EstimatedBudgetGridRow>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }
    public class EstimatedBudgetGridRow
    {
        public int EstimatedBudgetId { get; set; }
        [Date]
        [Required(ErrorMessage = nameof(SharedMessages.IsRequired), ErrorMessageResourceType = typeof(SharedMessages))]
        public string Date { get; set; }
        [Required]
        public string Title { get; set; }
    }
    public class EstimatedBudgetFormModel
    {
        public int EstimatedBudgetId { get; set; }

        [Date]
        [Required(ErrorMessage = nameof(SharedMessages.IsRequired), ErrorMessageResourceType = typeof(SharedMessages))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages), ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Resources.Title.Address))]
        public string Title { get; set; }
        public IList<CostCenterListItem> CostCenterList { get; set; } = new List<CostCenterListItem>();

        private readonly IEnumerable<int> _columns = new HashSet<int>() { 4, 5, 6, 7, 8, 9, 10 };
        public IEnumerable<int> Columns => _columns;
        public int NumberOfColumns { get; set; }
        public IList<EstimatedBudgetDetailGridRow> DetailGrid { get; set; } = new List<EstimatedBudgetDetailGridRow>();
        public EstimatedBudgetReportModel EstimatedBudgetReportModel { get; set; } = new EstimatedBudgetReportModel();
        public IEnumerable<EstimatedBudgetDetail> GetBudgetDetails
            => DetailGrid.Select(d => new EstimatedBudgetDetail()
            {
                EstimatedBudgetDetailId = d.EstimatedBudgetDetailId,
                Field1 = string.IsNullOrWhiteSpace(d.Rule1) ? d.Field1 : d.Rule1,
                Field2 = string.IsNullOrWhiteSpace(d.Rule2) ? d.Field2 : d.Rule2,
                Field3 = string.IsNullOrWhiteSpace(d.Rule3) ? d.Field3 : d.Rule3,
                Field4 = string.IsNullOrWhiteSpace(d.Rule4) ? d.Field4 : d.Rule4,
                Field5 = string.IsNullOrWhiteSpace(d.Rule5) ? d.Field5 : d.Rule5,
                Field6 = string.IsNullOrWhiteSpace(d.Rule6) ? d.Field6 : d.Rule6,
                Field7 = string.IsNullOrWhiteSpace(d.Rule7) ? d.Field7 : d.Rule7,
                Field8 = string.IsNullOrWhiteSpace(d.Rule8) ? d.Field8 : d.Rule8,
                Field9 = string.IsNullOrWhiteSpace(d.Rule9) ? d.Field9 : d.Rule9,
                Field10 = string.IsNullOrWhiteSpace(d.Rule10) ? d.Field10 : d.Rule10,
                IsRule1 = !string.IsNullOrWhiteSpace(d.Rule1),
                IsRule2 = !string.IsNullOrWhiteSpace(d.Rule2),
                IsRule3 = !string.IsNullOrWhiteSpace(d.Rule3),
                IsRule4 = !string.IsNullOrWhiteSpace(d.Rule4),
                IsRule5 = !string.IsNullOrWhiteSpace(d.Rule5),
                IsRule6 = !string.IsNullOrWhiteSpace(d.Rule6),
                IsRule7 = !string.IsNullOrWhiteSpace(d.Rule7),
                IsRule8 = !string.IsNullOrWhiteSpace(d.Rule8),
                IsRule9 = !string.IsNullOrWhiteSpace(d.Rule9),
                IsRule10 = !string.IsNullOrWhiteSpace(d.Rule10),
                CostCenterId1 = d.CostCenterId1,
                CostCenterId2 = d.CostCenterId2,
                CostCenterId3 = d.CostCenterId3,
                CostCenterId4 = d.CostCenterId4,
                CostCenterId5 = d.CostCenterId5,
                CostCenterId6 = d.CostCenterId6,
                CostCenterId7 = d.CostCenterId7,
                CostCenterId8 = d.CostCenterId8,
                CostCenterId9 = d.CostCenterId9,
                CostCenterId10 = d.CostCenterId10,
            });
        public int EstimatedBudgetDetailId { get; set; }
        public bool CanSubmit { get; set; }
    }

    public class EstimatedBudgetDetailGridRow
    {
        public int EstimatedBudgetDetailId { get; set; }
        public string Field1 { get; set; }
        public string Field2 { get; set; }
        public string Field3 { get; set; }
        public string Field4 { get; set; }
        public string Field5 { get; set; }
        public string Field6 { get; set; }
        public string Field7 { get; set; }
        public string Field8 { get; set; }
        public string Field9 { get; set; }
        public string Field10 { get; set; }
        public string Rule1 { get; set; }
        public string Rule2 { get; set; }
        public string Rule3 { get; set; }
        public string Rule4 { get; set; }
        public string Rule5 { get; set; }
        public string Rule6 { get; set; }
        public string Rule7 { get; set; }
        public string Rule8 { get; set; }
        public string Rule9 { get; set; }
        public string Rule10 { get; set; }
        public int? CostCenterId1 { get; set; }
        public int? CostCenterId2 { get; set; }
        public int? CostCenterId3 { get; set; }
        public int? CostCenterId4 { get; set; }
        public int? CostCenterId5 { get; set; }
        public int? CostCenterId6 { get; set; }
        public int? CostCenterId7 { get; set; }
        public int? CostCenterId8 { get; set; }
        public int? CostCenterId9 { get; set; }
        public int? CostCenterId10 { get; set; }
    }

    public class EstimatedBudgetDetail
    {
        public int EstimatedBudgetDetailId { get; set; }
        public string Field1 { get; set; }
        public string Field2 { get; set; }
        public string Field3 { get; set; }
        public string Field4 { get; set; }
        public string Field5 { get; set; }
        public string Field6 { get; set; }
        public string Field7 { get; set; }
        public string Field8 { get; set; }
        public string Field9 { get; set; }
        public string Field10 { get; set; }
        public bool IsRule1 { get; set; }
        public bool IsRule2 { get; set; }
        public bool IsRule3 { get; set; }
        public bool IsRule4 { get; set; }
        public bool IsRule5 { get; set; }
        public bool IsRule6 { get; set; }
        public bool IsRule7 { get; set; }
        public bool IsRule8 { get; set; }
        public bool IsRule9 { get; set; }
        public bool IsRule10 { get; set; }
        public int? CostCenterId1 { get; set; }
        public int? CostCenterId2 { get; set; }
        public int? CostCenterId3 { get; set; }
        public int? CostCenterId4 { get; set; }
        public int? CostCenterId5 { get; set; }
        public int? CostCenterId6 { get; set; }
        public int? CostCenterId7 { get; set; }
        public int? CostCenterId8 { get; set; }
        public int? CostCenterId9 { get; set; }
        public int? CostCenterId10 { get; set; }
    }
}