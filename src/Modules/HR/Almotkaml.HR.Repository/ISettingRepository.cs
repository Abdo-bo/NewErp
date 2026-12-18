using Almotkaml.HR.Domain;

namespace Almotkaml.HR.Repository
{
    public interface ISettingRepository
    {
        Settings Load();
        PremiumAllListItem LoadReport();
        void Save(Settings settings);
        void SaveReport(PremiumAllListItem settingsReport);
    }
}