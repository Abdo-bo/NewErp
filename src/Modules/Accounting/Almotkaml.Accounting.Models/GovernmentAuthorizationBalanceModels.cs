using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class GovernmentAuthorizationBalanceModel
    {
        // add by ali alherbade 26-10-2019
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Clause))]
        public int? AccountingManualId => ManualForm.AccountingManualId;
        public AccountingManualForm ManualForm { get; set; } = new AccountingManualForm();
        //
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AuthorizationNumber))]
        public int? AuthorizationId { get; set; }
        public IEnumerable<AuthorizationListItem> AuthorizationList { get; set; } = new HashSet<AuthorizationListItem>();

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Door))]
        public int? BaseAccountId { get; set; }
        public IEnumerable<AccountingManualListItem> BaseAccounts { get; set; } = new HashSet<AccountingManualListItem>();
        public IList<GovernmentAuthorizationBalanceGridRow> ReportGrid { get; set; } = new List<GovernmentAuthorizationBalanceGridRow>();
        // add by ali alherbade 31-10-2019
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
    }

    public class GovernmentAuthorizationBalanceGridRow
    {
      
        public int? BaseAccountId { get; set; }
        public string AccountName { get; set; }
        public string AccountNumber { get; set; }

        public IList<AuthorizationBalanceColumn> Columns { get; set; } = new List<AuthorizationBalanceColumn>();
        public IList<GeneralbudgetModel> Generalbudget { get; set; } = new List<GeneralbudgetModel>();
    }

    public class AuthorizationBalanceColumn
    {
        public string AuthorizationNumber { get; set; }
        public decimal Balance { get; set; }
        public decimal SpentBalance { get; set; }
        public decimal NowBalance { get; set; }




    }
}