using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class ReceiptDetailsGridRow
    {
        public long ReceiptDetailId { get; set; }
        public string ToAccountingManualName { get; set; }
        public string ToAccountingManualNumber { get; set; }
        public decimal Value { get; set; }
        public string ValueLyd() => Value.ToLyd();
        public decimal ExchangeRate { get; set; }
        public string ExchangeRateLyd() => ExchangeRate.ToLyd();
        public string AuthorizationNumber { get; set; }
        public string CostCenterName { get; set; }
        public string Notes { get; set; }
        public string DocumentNumber { get; set; }
        public decimal Net() => Value * ExchangeRate;
        public string NetLyd() => Net().ToLyd();
        //==============Staco start
        public string BondNumberStaco { get; set; }
        public string BankNameStaco { get; set; }
        public string AccountNumberStaco { get; set; }
        public string BankSupplyNumberStaco { get; set; }
        public string AccountNumberListStaco { get; set; }
        public string OtherStaco { get; set; }
        public string ThatAboutStaco { get; set; }

        //==============Staco end
    }


    public class ReceiptDetailForm
    {
        public long ReceiptDetailId { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.ReceiptToAccount))]
        public int ToAccountingManualId => ToManualForm.AccountingManualId;
        public AccountingManualForm ToManualForm { get; set; } = new AccountingManualForm();


        public IEnumerable<ReceiptDetailsGridRow> ReceiptDetailsGrid { get; set; } = new HashSet<ReceiptDetailsGridRow>();


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(0.1, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.ExchangeRate))]
        public decimal ExchangeRate { get; set; } = 1;
        public string ExchangeRateLyd() => ExchangeRate.ToLydTwo();


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Range(0.1, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Value))]
        public decimal Value { get; set; }
        public string ValueLyd() => Value.ToLydTwo();


        private string _authorizationNumber;
        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AuthorizationNumber))]
        public string AuthorizationNumber
        {
            get
            {
                return HaveAuthorizationNumber ? _authorizationNumber : string.Empty;
            }
            set { _authorizationNumber = value; }
        }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.HaveAuthorizationNumber))]
        public bool HaveAuthorizationNumber { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.DocumentNumber))]
        public string DocumentNumber { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Notes))]
        public string Notes { get; set; }

        [Range(1, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.CostCenter))]
        public int CostCenterId
        {
            get { return CostCenterList.Count == 1 ? CostCenterList.First().CostCenterId : _costCenterId; }
            set { _costCenterId = value; }
        }
        private int _costCenterId;
        public IList<CostCenterListItem> CostCenterList { get; set; } = new List<CostCenterListItem>();

        public decimal Net() => Value * ExchangeRate;
        public string NetLyd() => Net().ToLyd();
        public IEnumerable<ReceiptHistoryGridRow> HistoryGrid { get; set; }
            = new HashSet<ReceiptHistoryGridRow>();

        [Display(ResourceType = typeof(Title),
    Name = nameof(Title.AuthorizationBalance))]
        public decimal AuthorizationBalance { get; set; }
        public decimal AuthorizationNet { get; set; }
        public string AuthorizationBalanceLyd() => AuthorizationBalance.ToLyd();
        //==============Staco start
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.BondNumberStaco))]
        public string BondNumberStaco { get; set; }

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.BankNameStaco))]
        public string BankNameStaco { get; set; }

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.AccountNumberStaco))]
        public string AccountNumberStaco { get; set; }

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.BankSupplyNumberStaco))]
        public string BankSupplyNumberStaco { get; set; }

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.AccountNumberListStaco))]
        public string AccountNumberListStaco { get; set; }

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.OtherStaco))]
        public string OtherStaco { get; set; }

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.ThatAboutStaco))]
        public string ThatAboutStaco { get; set; }

        //==============Staco end

    }

    public class ReceiptHistoryGridRow
    {
        public string ReceiptType { get; set; }
        public long ReceiptId { get; set; }
        public string BondNumber { get; set; }
        public string Date { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
    }
}