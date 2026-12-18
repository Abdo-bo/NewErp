using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class GovernmentAuthorizationReportModel : IValidatable
    {
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Clause))]
        public int? AccountingManualId => ManualForm.AccountingManualId;
        public AccountingManualForm ManualForm { get; set; } = new AccountingManualForm();

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Door))]
        public int? BaseAccountId { get; set; }
        public IEnumerable<AccountingManualListItem> BaseAccountsList { get; set; } = new HashSet<AccountingManualListItem>();

        [Display(ResourceType = typeof(Title), Name = nameof(Title.AuthorizationNumber))]
        public int? AuthorizationId { get; set; }
        public IEnumerable<AuthorizationListItem> AuthorizationList { get; set; } = new HashSet<AuthorizationListItem>();

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.FromDate))]
        public string DateFrom { get; set; }

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.ToDate))]
        public string DateTo { get; set; }

        public IList<GovernmentAuthorizationReportGridRow> ReportGrid { get; set; } = new List<GovernmentAuthorizationReportGridRow>();

        public Dictionary<string, decimal> Balance { get; set; } = new Dictionary<string, decimal>();

        public decimal FirstBalance { get; set; }

        public bool SingleAccountAuthorizationRequested
            => AccountingManualId > 0 && BaseAccountId > 0 && AuthorizationId > 0;

        internal bool FirstBalanceRecorded { get; set; }

        public void Validate(ModelState modelState)
        {
            if (DateFrom.ToDateTime() > DateTo.ToDateTime())
                modelState.AddError(m => DateFrom, SharedMessages.InvalidDateRange);
        }
    }

    public class GovernmentAuthorizationReportGridRow
    {
        private readonly GovernmentAuthorizationReportModel _model;

        public GovernmentAuthorizationReportGridRow(GovernmentAuthorizationReportModel model)
        {
            _model = model;
        }

        public string AccountName { get; set; }
        public string AccountNumber { get; set; }
        public string AuthorizationNumber { get; set; }
        public string Date { get; set; }
        public int? DocumentNumber { get; set; }
        public string Statement { get; set; }
        public string OtherAccountName { get; set; }
        public string OtherAccountNumber { get; set; }
        public string OtherAuthorizationNumber { get; set; }
        public bool IsFirstPart => Value < 0 && !string.IsNullOrWhiteSpace(OtherAccountNumber);
        public decimal Value { get; set; }
        public decimal Balance { get; private set; }

        public void SetBalance()
        {
            var key = GetAccountAuthorizationKey(AccountNumber, AuthorizationNumber);

            if (!_model.FirstBalanceRecorded && _model.FirstBalance > 0)
            {
                _model.Balance.Add(key, _model.FirstBalance);
                _model.FirstBalanceRecorded = true;
            }

            if (!_model.Balance.ContainsKey(key))
            {
                _model.Balance.Add(key, Value);
                Balance = Value;
                return;
            }

            var previousBalance = _model.Balance[key];
            Balance = previousBalance + Value;
            _model.Balance[key] = Balance;
        }

        private static string GetAccountAuthorizationKey(string accountNumber, string authorizationNumber)
            => accountNumber.Trim() + "-" + authorizationNumber;
    }
}