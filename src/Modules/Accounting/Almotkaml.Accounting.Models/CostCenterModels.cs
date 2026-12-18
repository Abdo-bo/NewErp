using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class CostCenterIndexModel
    {
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public IEnumerable<CostCenterGridRow> CostCenterGrid { get; set; } = new HashSet<CostCenterGridRow>();
    }

    public class CostCenterGridRow
    {
        public int CostCenterId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }

    public class CostCenterFormModel
    {
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Name))]

        public string Name { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Code))]
        public string Code { get; set; }
        public bool CanSubmit { get; set; }
    }

    public class CostCenterListItem
    {
        public int CostCenterId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string NameWithCode => Name + "--" + Code;
    }
}