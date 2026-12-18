using Almotkaml.Accounting.Domain;

namespace Almotkaml.Accounting.Repository
{
    public interface ISettingRepository
    {
        Settings Load();
        void Save(Settings settings);
    }
}