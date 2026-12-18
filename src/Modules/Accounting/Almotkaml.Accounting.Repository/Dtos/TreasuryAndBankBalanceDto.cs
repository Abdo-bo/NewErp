namespace Almotkaml.Accounting.Repository.Dtos
{
    public class TreasuryAndBankBalanceDto
    {
        public decimal Value { get; set; }
        public decimal ExchangeRate => Net / Value;
        public decimal Net { get; set; }
    }
}