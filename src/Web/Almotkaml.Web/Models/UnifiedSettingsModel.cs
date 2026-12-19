using AccCompanyInfo = Almotkaml.Accounting.Models.CompanyInfoModel;
using AccSettingsModel = Almotkaml.Accounting.Models.SettingsModel;
using HrSettingsForm = Almotkaml.HR.Models.SettingsFormModel;

namespace Almotkaml.Web.Models
{
    public class UnifiedSettingsModel
    {
        public bool CompanyAllowed { get; set; }
        public UnifiedCompanyModel Company { get; set; }

        public bool AccSettingAllowed { get; set; }
        public AccSettingsModel AccSettings { get; set; }
        public string AccSerialized { get; set; }

        public bool HrSettingAllowed { get; set; }
        public HrSettingsForm HrSettings { get; set; }

        public bool BackUpAllowed { get; set; }
        public bool CanBackUp { get; set; }
        public bool CanRestore { get; set; }
        public string DefaultBackUpPath { get; set; }
    }

    public class UnifiedCompanyModel
    {
        public AccCompanyInfo Company { get; set; } = new AccCompanyInfo();
        public bool HrAllowed { get; set; }
        public bool HrCanSave { get; set; }
        public string PayrollUnit { get; set; }
        public string References { get; set; }
        public string FinancialAuditor { get; set; }
        public string FinancialAffairs { get; set; }
        public string Department { get; set; }
    }
}
