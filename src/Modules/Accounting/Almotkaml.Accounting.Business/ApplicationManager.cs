using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository;

namespace Almotkaml.Accounting.Business
{
    public class ApplicationManager : ApplicationManager<LoginModel, User, IUnitOfWork, ISettings, ICompanyInfo>
    {
        public override User LoginStart(LoginModel model)
            => UnitOfWork.Users.GetByNameAndPassword(model.UserName, model.Password);

        public override ISettings GetSettings()
            => UnitOfWork.Settings.Load();

        public override ICompanyInfo GetCompanyInfo()
            => UnitOfWork.CompanyInfo.Load();

        public override string ExtraCheck(LoginModel model, User user)
            => UnitOfWork.FiscalYears.YearExisted(model.Year) ? string.Empty : Messages.FiscalYearNotExisted;
    }
}