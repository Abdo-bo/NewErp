namespace Almotkaml.Accounting.Domain
{
    public interface IAccountable
    {
        AccountStatement GetStatement();
    }
}