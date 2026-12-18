using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class BillDetailsGridRow
    {
        public long BillDetailId { get; set; }
        public string FromAccountingManualName { get; set; }
        public string FromAccountingManualNumber { get; set; }
        public decimal Value { get; set; }
        public string ValueLyd() => Value.ToLyd();
        public decimal ExchangeRate { get; set; }
        public string ExchangeRateLyd() => ExchangeRate.ToLyd();
        public string AuthorizationNumber { get; set; }
        public string CostCenterName { get; set; }
        public string Notes { get; set; }
        public string DocumentNumber { get; set; }
        public decimal Net() => Value * ExchangeRate - Deduction;
        public decimal Deduction { get; set; }
        public string DeductionLyd() => Deduction.ToLyd();
        public string NetLyd() => Net().ToLyd();
        public long NetNumber() => (long)Net();
        public long FractionNumber() => Net().GetFraction();
    }


    public class BillDetailForm
    {
        public long BillDetailId { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.BillFromAccount))]
        public int FromAccountingManualId => FromManualForm.AccountingManualId;

        public AccountingManualForm FromManualForm { get; set; } = new AccountingManualForm();


        public IEnumerable<BillDetailsGridRow> BillDetailsGrid { get; set; } = new HashSet<BillDetailsGridRow>();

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
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Deduction))]
        public decimal Deduction { get; set; }
        public string DeductionLyd() => Deduction.ToLydTwo();
        public string ValueLyd() => Value.ToLydTwo();

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AuthorizationNumber))]
        public string AuthorizationNumber
        {
            get { return HaveAuthorizationNumber ? _authorizationNumber : string.Empty; }
            set { _authorizationNumber = value; }
        }

        private string _authorizationNumber;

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

        public decimal Net() => Value * ExchangeRate - Deduction;
        public string NetLyd() => Net().ToLyd();

        public IEnumerable<BillHistoryGridRow> HistoryGrid { get; set; }
            = new HashSet<BillHistoryGridRow>();

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.AuthorizationBalance))]
        public decimal AuthorizationBalance { get; set; }
        public decimal AuthorizationNet { get; set; }
        public string AuthorizationBalanceLyd() => AuthorizationBalance.ToLyd();
    }

    public class BillHistoryGridRow
    {
        public string BillType { get; set; }
        public long BillId { get; set; }
        public string BondNumber { get; set; }
        public string Date { get; set; }
        public long Number { get; set; }
        public string Receiver { get; set; }
    }
}