namespace Almotkaml.Accounting
{
    public interface ICompanyInfo
    {
        string ShortName { get; }
        string DivisonInGovernment { get; }
        string LongName { get; }
        string EnglishName { get; }
        string Phone { get; }
        string Mobile { get; }
        string Email { get; }
        string Website { get; }
        string Address { get; }
        string LogoPath { get; }
    }
}