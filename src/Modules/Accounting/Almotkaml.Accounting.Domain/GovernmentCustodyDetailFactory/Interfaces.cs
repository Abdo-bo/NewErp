
namespace Almotkaml.Accounting.Domain.GovernmentCustodyDetailFactory
{
    public interface IGovernmentCustodyHolder
    {
        IDebtAccountHolder RelatedToGovernmentCustodyId(long governmentCustodyId);
        IDebtAccountHolder RelatedToGovernmentCustody(GovernmentCustody governmentCustody);
    }

    public interface IDebtAccountHolder
    {
        IAuthorizationHolder WithDebtAccountId(int accountingManualId);
        IAuthorizationHolder WithDebtAccount(AccountingManual accountingManual);
    }

    public interface IAuthorizationHolder
    {
        IValueHolder WithAuthorizationId(int? authorizationId);
        IValueHolder WithAuthorization(Authorization authorization);
    }

    public interface IValueHolder
    {
        INoteHolder WithValue(decimal value);
    }

    public interface INoteHolder
    {
        IBuild WithNote(string note);
    }

    public interface IBuild
    {
        GovernmentCustodyDetail Build();
    }
}
