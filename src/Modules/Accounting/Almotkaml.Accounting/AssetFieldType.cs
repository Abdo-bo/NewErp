using Almotkaml.Accounting.Resources;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting
{
    public enum AssetFieldType
    {
        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.TextBox))]
        Non = 0,

        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.TextBox))]
        TextBox = 1,

        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.TextArea))]
        TextArea = 2,

        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.Numeric))]
        Numeric = 3,

        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.DropDownList))]
        DropDownList = 4,

        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.RadioButton))]
        RadioButton = 5,

        [Display(ResourceType = typeof(Titles), Name = nameof(Titles.CheckBox))]
        CheckBox = 6
    }
}