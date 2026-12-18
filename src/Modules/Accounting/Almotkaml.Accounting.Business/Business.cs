using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Accounting.Repository;

namespace Almotkaml.Accounting.Business
{
    public abstract class Business : Business<Accounting, LoginModel, IUnitOfWork, ApplicationManager, User, ApplicationUser, IApplicationUser, ISettings, Permission, ICompanyInfo>
    {
        protected Business(Accounting accounting)
            : base(accounting)
        {
        }

        protected bool YearNotExistedOrClosed(int year)
            => UnitOfWork.FiscalYears.YearNotExistedOrClosed(year) && !Fail(Messages.CannotModifyDocumentsOnThisYear);
    }
}