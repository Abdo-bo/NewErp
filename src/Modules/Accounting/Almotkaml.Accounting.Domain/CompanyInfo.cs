namespace Almotkaml.Accounting.Domain
{
    public class CompanyInfo : ICompanyInfo
    {
        public string ShortName { get; set; }
        public string DivisonInGovernment { get; set; }
        public string LongName { get; set; }
        public string EnglishName { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string Address { get; set; }
        public string LogoPath { get; set; }
    }
}