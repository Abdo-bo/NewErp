using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class AuthorizationReportModel
    {
        public IEnumerable<AuthorizationReportGridRow> Grid { get; set; } = new HashSet<AuthorizationReportGridRow>();
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DateFrom))]
        public string DateFrom { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DateTo))]
        public string DateTo { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AuthorizationNumber))]
        public string AuthorizationNumber { get; set; }
    }
    public class AuthorizationReportGridRow
    {
        public string DocumentNumber { get; set; }
        public decimal TotalDebt { get; set; }
        public string TotalDebtLyd() => TotalDebt.ToLyd();
        public decimal TotalCredit { get; set; }
        public string TotalCreditLyd() => TotalCredit.ToLyd();
        public string Date { get; set; }
        public string AccountingManualName { get; set; }
        public string AccountingManualNumber { get; set; }
        public string CostCenterName { get; set; }
        public decimal Value { get; set; }
        public string ValueLyd() => Value.ToLyd();
        public decimal ExchangeRate { get; set; }
        public string ExchangeRateLyd() => ExchangeRate.ToLyd();
        //public string AuthorizationNumber { get; set; }
        public string Notes { get; set; }
        public string Statement { get; set; }
        public long Number { get; set; }
        public string BondNumber { get; set; }
        public decimal BalanceTransfer { get; set; }
        public string BalanceTransferLyd() => BalanceTransfer.ToLyd();
        public decimal Balance { get; set; }
        public string BalanceLyd() => Balance.ToLyd();
    }
}