using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Almotkaml.HR.Resources;

namespace Almotkaml.HR.Models
{
    public class PositionModel
    {
        public IEnumerable<PositionGridRow> PositionGrid { get; set; } = new HashSet<PositionGridRow>();
        public IEnumerable<PositionListItem> PositionList { get; set; } = new HashSet<PositionListItem>();
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }

        public int PositionId { get; set; }
        [RegularExpression(@"^[a-zA-Z\u0600-\u06FF,-][ a-zA-Z-_\u0600-\u06FF,-]*$", ErrorMessage = "الرجاء ادخل حروف فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
          ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Position))]
        public string Name { get; set; }
        //IList <PositionListItem> List ;
    }

    public class PositionGridRow
    {
        public int PositionId { get; set; }
        public string Name { get; set; }
    }

    public class PositionListItem
    {
        public int PositionId { get; set; }
        public string Name { get; set; }
    }



}