namespace Almotkaml.HR.Reports
{
    public class SalaryCertificatReport
    {
        public decimal premiumValue { get; set; }
        public decimal DiscountValue { get; set; }
        public string premiumName { get; set; }
        public string DiscountName { get; set; }
        public string EmployeeName { get; set; }
        public string NationalNumber { get; set; }
        public string Degree { get; set; }
        public int Boun { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal SocialSecurityFund { get; set; }
        public decimal SolidarityFund { get; set; }
        public decimal JihadTax { get; set; }
        public decimal MawadaFund { get; set; }
        public string AdvancePaymentName { get; set; }
        public decimal AdvancePaymentValue { get; set; }
        public decimal SalaryTotal { get; set; }
        public decimal DiscountTotal { get; set; }
        public decimal NetSalary { get; set; }
        public decimal EmployeeShare { get; set; }
        public decimal BasicSalaries { get; set; }                  //ÇáãÑÊÈ ÇáÇÓÇÓí
        public decimal SickVacation { get; set; }           //  ÕäÏæÞ ÇáÖÇãä ÇáÇÌÊãÇÚí
        public decimal CompanyShareSocialSecurity { get; set; }     //ÍÕÉ ÇáÔÑßÉ ãä ÇáÖãÇä
        public decimal SafeShareSocialSecurity { get; set; }        //ÍÕÉ ÇáÎÒÇäÉ ãä ÇáÖãÇä ÇáÇÌÊãÇÚí
        public decimal AccumulatedValue { get; set; }
        public decimal RewindValue { get; set; }                 //ÇáãæÏÉ
        public decimal SalariesTotal { get; set; }                  //ÇÌãÇáí ÇáãÑÊÈ
        public decimal SalariesNet { get; set; }                    //ÕÇÝí ÇáãÑÊÈ
        public decimal DeducationTotal { get; set; }                //ãÌãæÚ ÇáÎÕã
        public int SalariesNumber { get; set; }                     //ÚÏÏ ÇáãÑÊÈÇÈ
        public decimal ContributionInSecurity { get; set; }         //ÇáãÓÇåãÉ Ýí ÇáÖãÇä
        public decimal StampTax { get; set; }                       //ÖÑíÈÉ ÇáÏãÛÉ
        public decimal Absence { get; set; }                        //ÎÕã ÇáÛíÇÈ
        public decimal Sanction { get; set; }                       // ÎÕã ÇáÌÒÇÁ
        public decimal OtherDiscount { get; set; }                  //ÎÕãíÇÊ ÇÎÑí
        public decimal IncomeTax { get; set; }                 // ضريبة الدخل
        public decimal GroupLife { get; set; }                       //الحياة الجماعي
        public decimal AdvancePayment { get; set; }               // السلف
        public decimal Clamp { get; set; }                        //åíÆÇÊ ÞÖÇÆíÉ
        public decimal Subsistence { get; set; }                       // ÇÚÇÔÉ
        public decimal Premium { get; set; }                  //ãßÇÝÆÇÊ
        public decimal TotalOtherDiscounts { get; set; }
        public decimal TotalOtherAdvance { get; set; }
        public decimal TotalOtherBonuses { get; set; }
        public decimal BonusesIsNotSubject { get; set; }
        public decimal DiscountsIsNotSubject { get; set; }
        public decimal Alimony { get; set; }                         // نفقة شرعية
        public decimal CompanyShare { get; set; }                    //خصم الجهة من الضمان
        public decimal SafeShare { get; set; }                      //خصم الخزانة من الضمان
        public decimal Mwada { get; set; }                        //دعم صندوق المودة
        public decimal MwadaPaymentValue { get; set; }            //مجموع اقساط سلف صندوق المودة المسترجعة
        public decimal LibyanArmyPaymentValue { get; set; }       //مجموع اقساط سلف صندوق الجيش الليبي المسترجعة
        public decimal ExtraWork { get; set; }        //العمل الإضافي
        public decimal ExtraGeneralValue { get; set; }     //الزيادة العامة 
        public decimal RewardValue { get; set; } //المكافآة
        public decimal ExtraValue { get; set; }
    }
}