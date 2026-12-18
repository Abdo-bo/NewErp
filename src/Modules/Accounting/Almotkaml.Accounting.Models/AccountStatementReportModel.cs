using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Extensions;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class AccountStatementReportModel
    {
        public IEnumerable<AccountStatementReportGridRow> Grid { get; set; } =
            new HashSet<AccountStatementReportGridRow>();

        [Date]
        [Required(ErrorMessage = nameof(SharedMessages.IsRequired), ErrorMessageResourceType = typeof(SharedMessages))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DateFrom))]
        public string DateFrom { get; set; }

        [Date]
        [Required(ErrorMessage = nameof(SharedMessages.IsRequired), ErrorMessageResourceType = typeof(SharedMessages))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.DateTo))]
        public string DateTo { get; set; }


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AccountingManualName))]
        public int AccountingManualId => ManualForm.AccountingManualId;
        public AccountingManualForm ManualForm { get; set; } = new AccountingManualForm();


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.CostCenter))]
        public int CostCenterId { get; set; }
        public string CostCenterName => CostCenterGrid?.FirstOrDefault(a => a.CostCenterId == CostCenterId)
            ?.Name;

        public IEnumerable<CostCenterGridRow> CostCenterGrid { get; set; } = new HashSet<CostCenterGridRow>();
        public RevenuesAndExpenses RevenuesAndExpenses { get; set; }
        public DateTime GetDateFrom() => DateFrom.ToDateTime();
        public DateTime GetDateTo() => DateTo.ToDateTime();

    }
    public class AccountStatementReportGridRow
    {
        public int LevelId { get; set; }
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
        public string AuthorizationNumber { get; set; }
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