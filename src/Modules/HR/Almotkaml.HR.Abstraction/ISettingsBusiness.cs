using Almotkaml.Business;
using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface ISettingsBusiness : ISettingsBusiness<SettingsModel>
    {
        SettingsFormModel GetSettings();
        SettingsModel GetAll();
        void Refresh(SettingsModel model);
        void Refresh(SettingsReportsModel model);
        void Prepare(SettingsReportsModel model);
        bool SaveReport(SettingsReportsModel model);
        void Refresh(SettingsAccountingModel model);
        void Prepare(SettingsAccountingModel model);
        bool SaveAccounting(SettingsAccountingModel model);
    }
}