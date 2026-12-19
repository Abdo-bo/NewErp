using System.Collections.Generic;
using AccForm = Almotkaml.Accounting.Models.UserGroupFormModel;
using HrForm = Almotkaml.HR.Models.UserGroupFormModel;

namespace Almotkaml.Web.Models
{
    public class UnifiedPermissionsModel
    {
        public bool AccAllowed { get; set; }
        public bool HrAllowed { get; set; }
        public bool AccCanEdit { get; set; }
        public bool HrCanEdit { get; set; }
        public bool AccCanCreate { get; set; }
        public bool HrCanCreate { get; set; }
        public bool AccCanDelete { get; set; }
        public bool HrCanDelete { get; set; }
        public List<UnifiedGroupModel<AccForm>> AccGroups { get; set; } = new List<UnifiedGroupModel<AccForm>>();
        public List<UnifiedGroupModel<HrForm>> HrGroups { get; set; } = new List<UnifiedGroupModel<HrForm>>();
    }

    public class UnifiedGroupModel<TForm>
    {
        public int Id { get; set; }
        public TForm Form { get; set; }
        public bool IsCreate { get; set; }
        public bool CanDelete { get; set; }
    }
}
