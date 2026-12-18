using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Attributes;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class AuthorizationTransferIndexModel
    {
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanConfirm { get; set; }
        public bool CanCancel { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.Door))]
        public int? BaseAccountId { get; set; }
        public IEnumerable<AccountingManualListItem> BaseAccounts { get; set; } = new HashSet<AccountingManualListItem>();
        public int Year { get; set; }

        public IEnumerable<AuthorizationTransferGridRow> Grid { get; set; } = new HashSet<AuthorizationTransferGridRow>();
        public IEnumerable<AuthorizationTransferReport> ReportGrid { get; set; } = new HashSet<AuthorizationTransferReport>();
    }

    public class AuthorizationTransferGridRow
    {
        public int AuthorizationTransferId { get; set; }
        public string Date { get; set; }
        public int Number { get; set; }
        public string BaseAccountName { get; set; }
        public string Statement { get; set; }
        public decimal Value { get; set; }
        public string AccountFromId { get; set; }
        public string AccountFromName { get; set; }
        public string AccountToName { get; set; }
        public string AuthorizationNumberFrom { get; set; }
        public string AuthorizationNumberTo { get; set; }
        public IEnumerable<AuthorizationTransferDetailGridRow> DetailsGrid { get; set; } = new HashSet<AuthorizationTransferDetailGridRow>();
    }

    public class AuthorizationTransferFormModel : IValidatable
    {
        public int AuthorizationTransferId { get; set; }
        public bool CanSubmit { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Door))]
        public int BaseAccountId { get; set; }
        public IEnumerable<AccountingManualListItem> BaseAccounts { get; set; } = new HashSet<AccountingManualListItem>();

        [Date]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Date))]
        public string Date { get; set; }
        public int Number { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Statement))]
        public string Statement { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        //[Range(0.01, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        //[Display(ResourceType = typeof(Title), Name = nameof(Title.Value))]
        public decimal? Value { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Display(ResourceType = typeof(Title), Name = nameof(Title.AuthorizationNumber))]
        public int? AuthorizationFromId { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Display(ResourceType = typeof(Title), Name = nameof(Title.AuthorizationNumber))]
        public int? AuthorizationToId { get; set; }
        public IEnumerable<AuthorizationListItem> AuthorizationList { get; set; } = new HashSet<AuthorizationListItem>();


        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Display(ResourceType = typeof(Title), Name = nameof(Title.Clause))]
        public int? AccountFromId { get; set; }

        public decimal? AccountFromFirstBalance { get; set; }
        public decimal? AccountFromNowBalance { get; set; }
        public decimal? AccountFromSpentBalance { get; set; }
        public decimal? AccountFromRemainingBalance => AccountFromNowBalance - AccountFromSpentBalance;

        public decimal? AccountToFirstBalance { get; set; }
        public decimal? AccountToNowBalance { get; set; }
        public decimal? AccountToSpentBalance { get; set; }
        public decimal? AccountToRemainingBalance => AccountToNowBalance - AccountToSpentBalance;

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        //[Display(ResourceType = typeof(Title), Name = nameof(Title.Clause))]
        public int? AccountToId { get; set; }

        public IEnumerable<AccountingManualListItem> AccountsList { get; set; } = new HashSet<AccountingManualListItem>();
        public AuthorizationTransferDetailForm DetailForm { get; set; } = new AuthorizationTransferDetailForm();

        public void Validate(ModelState modelState)
        {
            if (DetailForm.AuthorizationFromId == DetailForm.AuthorizationToId && DetailForm.AccountFromId == DetailForm.AccountToId)
                modelState.AddError(m => AccountToId, ValidationMessages.CantTransferToSameAuthorization);
        }
    }

    public class AuthorizationTransferDetailForm
    {
        public int AuthorizationTransferDetailId { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Range(0.01, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Value))]
        public decimal Value { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AuthorizationNumber))]
        public int AuthorizationFromId { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.AuthorizationNumber))]
        public int AuthorizationToId { get; set; }
        public IEnumerable<AuthorizationListItem> AuthorizationList { get; set; } = new HashSet<AuthorizationListItem>();


        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Clause))]
        public int AccountFromId { get; set; }

        public decimal AccountFromFirstBalance { get; set; }
        public decimal AccountFromNowBalance { get; set; }
        public decimal AccountFromSpentBalance { get; set; }
        public decimal AccountFromRemainingBalance => AccountFromNowBalance - AccountFromSpentBalance;

        public decimal AccountToFirstBalance { get; set; }
        public decimal AccountToNowBalance { get; set; }
        public decimal AccountToSpentBalance { get; set; }
        public decimal AccountToRemainingBalance => AccountToNowBalance - AccountToSpentBalance;

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Clause))]
        public int AccountToId { get; set; }
        public int Year { get; set; }
        public IEnumerable<AccountingManualListItem> AccountsList { get; set; } = new HashSet<AccountingManualListItem>();
        public IEnumerable<AuthorizationTransferDetailGridRow> DetailsGrid { get; set; } = new HashSet<AuthorizationTransferDetailGridRow>();
        public IEnumerable<AuthorizationTransferReport> ReportGrid { get; set; } = new HashSet<AuthorizationTransferReport>();

    }

    public class AuthorizationTransferDetailGridRow
    {
        public int AuthorizationTransferDetailId { get; set; }
        public int AuthorizationTransferId { get; set; }
        public string Date { get; set; }
        public int Number { get; set; }
        public string Statement { get; set; }
        public decimal Value { get; set; }
        public int AccountFromId { get; set; }
        public string AccountFromNumber { get; set; }
        public string AccountFromName { get; set; }
        public int AccountToId { get; set; }
        public string AccountToNumnber { get; set; }
        public string AccountToName { get; set; }
        public string AuthorizationNumberFrom { get; set; }
        public string AuthorizationNumberTo { get; set; }
        public int BaseAccountId { get; set; }
        public string BaseAccount { get; set; }
        public string AccountFromFirstBalance { get; set; }
        public decimal AccountFromNowBalance { get; set; }
        public decimal AccountFromSpentBalance { get; set; }
        public string AccountToFirstBalance { get; set; }
        public decimal AccountToNowBalance { get; set; }
        public decimal AccountToSpentBalance { get; set; }
    }

    public class AuthorizationTransferReport
    {
        public int AuthorizationTransferId { get; set; }
        public string Date { get; set; }
        public int Number { get; set; }
        public string Statement { get; set; }
        public decimal Value { get; set; }
        public string AccountFromName { get; set; }
        public AccountingManualForm AccountFrom { get; set; }
        public string AccountFromNumber { get; set; }
        public string AccountToName { get; set; }
        public string AccountToNumnber { get; set; }
        public AccountingManualForm AccountTo{ get; set; }
        public string AuthorizationNumberFrom { get; set; }
        public string AuthorizationNumberTo { get; set; }
        public int BaseAccountId { get; set; }
        public string BaseAccount { get; set; }
        public decimal AccountFromFirstBalance { get; set; }
        public decimal AccountFromNowBalance { get; set; }
        public decimal AccountFromSpentBalance { get; set; }
        public decimal AccountToFirstBalance { get; set; }
        public decimal AccountToNowBalance { get; set; }
        public decimal AccountToSpentBalance { get; set; }
    }
}