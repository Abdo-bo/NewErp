namespace Almotkaml.Accounting
{
    public interface ISettings
    {
        int Treasuries { get; }
        int Banks { get; }
        int EarnsAndLosses { get; }
        int Assets { get; }
        int Liabilities { get; }
        int PastYearsEarnsAndLosses { get; }
        int Revenues { get; }
        int Expenses { get; }
        int Custodies { get; }
        bool SingleAnalyticalLevel { get; }
        bool GovernmentShapeBill { get; }
        decimal BillTaxRate { get; set; }
        int TaxAccount { get; set; }
        // add by ali alherbade 09-07-2019
        decimal StampTax { get; set; }// ÷—Ì»… «·œ„€… 
        int StampTaxAccount { get; set; }
        decimal GetTaxValue(decimal value);
        decimal GetStampTaxValue(decimal value);
        decimal Round(decimal value,int _typeTax);
        //    int SaleInvoice { get; }
        //    int customers { get; }
    }
}