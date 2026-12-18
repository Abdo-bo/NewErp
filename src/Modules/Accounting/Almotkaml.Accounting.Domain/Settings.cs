using System;

namespace Almotkaml.Accounting.Domain
{
    public class Settings : ISettings
    {
        public Settings()
        {

        }

        public int Treasuries { get; set; }
        public int Banks { get; set; }
        public int EarnsAndLosses { get; set; }
        public int PastYearsEarnsAndLosses { get; set; }
        public int Revenues { get; set; }// Õ”«» «·«Ì—«œ« 
        public int Expenses { get; set; }// Õ”«» «·„’—Ê›« 
        public int Assets { get; set; } // Õ”«» «·√’Ê·
        public int Liabilities { get; set; }// Õ”«» «·Œ’Ê„
        public int Custodies { get; set; }
        //public int SaleInvoice { get; }
        //public int customers { get; }
        public bool SingleAnalyticalLevel { get; set; }
        public bool GovernmentShapeBill { get; set; }
        public decimal BillTaxRate { get; set; }
        public int TaxAccount { get; set; }
        // add by ali alherbade 09-07-2019
        public decimal StampTax { get; set; }// ÷—Ì»… «·œ„€… 
        public int StampTaxAccount { get; set; }
        // edit by ali alherbade 08-07-2019 
        public decimal GetTaxValue(decimal value)
            => Math.Round(value * BillTaxRate, 1);
        public decimal GetStampTaxValue(decimal value)
            => Math.Round(value * StampTax, 1);




        /// <summary>
        ///  ﬁÊ„ » ﬁ—Ì» «·ﬁÌ„… «· Ì »⁄œ «·›«’·… «·Ì «ﬁ—» 500 œ—Â„ 
        /// add by ali alherbade
        /// </summary>
        /// <param name="value">«·ﬁÌ„…</param>
        /// <param name="_taxType">‰Ê⁄ «·Ÿ—Ì»… 0 ÷—Ì»… «–‰ ’—› , 1 ÷—Ì»… «·œ„€…</param>
        /// <returns></returns>
        public decimal Round(decimal value,int _taxType)
        {
            decimal TaxValue = 0;
            if (_taxType == 0)
                TaxValue = GetTaxValue(value);
            else
                TaxValue = GetStampTaxValue(value);
            var absoluteValue = Math.Abs(TaxValue);
            var integralPart = (long)absoluteValue;
            var decimalPart =  absoluteValue - integralPart;
            var sign  = Math.Sign(TaxValue);

            var fifty = Convert.ToDecimal(0.5);
            decimal roundedNumber;

            if (decimalPart > fifty)
            {
                roundedNumber = integralPart + 1;
            }
            else if (decimalPart == 0)
            {
                roundedNumber = absoluteValue;
            }
            else
            {
                roundedNumber = integralPart + fifty;
            }

            return sign * roundedNumber;
        }

        // add by ali alherbade 09-07-2019
        //  ﬁÊ„ » ﬁ—Ì» «·ﬁÌ„… «· Ì »⁄œ «·›«’·… «·Ì «ﬁ—» 500 œ—Â„
        public decimal RoundStampTax(decimal value)
        {
            var TaxValue = Math.Round(value * BillTaxRate, 1);
            var absoluteValue = Math.Abs(TaxValue);
            var integralPart = (long)absoluteValue;
            var decimalPart = absoluteValue - integralPart;
            var sign = Math.Sign(TaxValue);

            var fifty = Convert.ToDecimal(0.5);
            decimal roundedNumber;

            if (decimalPart > fifty)
            {
                roundedNumber = integralPart + 1;
            }
            else if (decimalPart == 0)
            {
                roundedNumber = absoluteValue;
            }
            else
            {
                roundedNumber = integralPart + fifty;
            }

            return sign * roundedNumber;
        }
        //public decimal GetTaxValue(decimal value)
        //   => Math.Round(value * BillTaxRate, 1);

        //Math.Round(value* 2, MidpointRounding.AwayFromZero) / 2)
    }
}