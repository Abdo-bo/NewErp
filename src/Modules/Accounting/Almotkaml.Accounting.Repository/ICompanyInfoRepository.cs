using Almotkaml.Accounting.Domain;

namespace Almotkaml.Accounting.Repository
{
    public interface ICompanyInfoRepository
    {
        CompanyInfo Load();
        void Save(CompanyInfo companyInfo);
    }
}