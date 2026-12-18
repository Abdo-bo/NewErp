using Almotkaml.Accounting.Models.Resources;

namespace Almotkaml.Accounting.Models
{
    public class GovernmentAuthorizationReport
    {
        private string _otherAccountName;
        private string _otherAuthorizationNumber;
        private string _otherAccountNumber;
        public string AccountName { get; set; }
        public string AccountNumber { get; set; }
        public string AuthorizationNumber { get; set; }
        public string Date { get; set; }
        public int? DocumentNumber { get; set; }
        public string Statement { get; set; }
        public string OtherAccountName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_otherAccountName))
                    return _otherAccountName;

                return Value < 0
                    ? string.Format(Title.To, _otherAccountName)
                    : string.Format(Title.From, _otherAccountName);
            }
            set { _otherAccountName = value; }
        }

        public string OtherAccountNumber
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_otherAccountNumber))
                    return _otherAccountNumber;

                return Value < 0
                    ? string.Format(Title.To, _otherAccountNumber)
                    : string.Format(Title.From, _otherAccountNumber);
            }
            set { _otherAccountNumber = value; }
        }

        public string OtherAuthorizationNumber
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_otherAuthorizationNumber))
                    return _otherAuthorizationNumber;

                return Value < 0
                    ? string.Format(Title.ToAuthorization, _otherAuthorizationNumber)
                    : string.Format(Title.FromAuthorization, _otherAuthorizationNumber);
            }
            set { _otherAuthorizationNumber = value; }
        }

        public decimal Value { get; set; }
        public decimal Balance { get; set; }
    }
}