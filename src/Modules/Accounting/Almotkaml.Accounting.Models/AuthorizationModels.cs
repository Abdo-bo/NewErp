using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class AuthorizationModel : IValidatable
    {
        public bool CanChangeBaseAccount { get; set; }
        public bool CanSave { get; set; }
        public bool CanDelete { get; set; }
        public bool Confirm { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.ShouldSelected))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.Door))]
        public int BaseAccountId { get; set; }
        public IEnumerable<AccountingManualListItem> BaseAccounts { get; set; } = new HashSet<AccountingManualListItem>();
        public int Year { get; set; }
        public IEnumerable<int> MonthList { get; } = new HashSet<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
        public IList<AuthorizationSheet> AuthorizationSheets { get; set; } = new List<AuthorizationSheet>();
        public int AuthorizationIdToBeRemoved { get; set; }
        public int IndexToBeRemoved { get; set; }
        public bool BaseAuthorizationRemove { get; set; }

        public void Validate(ModelState modelState)
        {
            var row = AuthorizationSheets[0].AuthorizedForAccounts.Count;
            var column = AuthorizationSheets.Count;
            var rowCycle = 0;
            var confirm = Confirm;

            while (rowCycle < row)
            {
                var columnCycle = 1;
                var total = AuthorizationSheets[0].AuthorizedForAccounts[rowCycle].Value;
                var accountName = AuthorizationSheets[0].AuthorizedForAccounts[rowCycle].AccountingManualName;
                decimal value = 0;
                while (columnCycle < column)
                {
                    value += AuthorizationSheets[columnCycle].AuthorizedForAccounts[rowCycle].Value;
                    columnCycle++;
                }


                //if (value > total && Confirm == false)
                //{
                //    var cycle = rowCycle;
                //    modelState.AddError(
                //        m => this.AuthorizationSheets[0].AuthorizedForAccounts[cycle].Value,
                //        string.Format(ValidationMessages.AuthorizationOutOfRange, accountName));

                //    confirm = true;
                //}

                rowCycle++;
            }

            Confirm = confirm;

            var emptyNumberSheet =
                AuthorizationSheets.FirstOrDefault(
                    r => r.ForWholeYear == false && string.IsNullOrWhiteSpace(r.Number));

            if (emptyNumberSheet != null)
            {
                var index = AuthorizationSheets.IndexOf(emptyNumberSheet);
                modelState.AddError(
                    m => this.AuthorizationSheets[index].Number,
                    string.Format(SharedMessages.IsRequired, Title.AuthorizationNumber));
            }

            //////////////////////////////

            var invalidMonthSheet =
                AuthorizationSheets.FirstOrDefault(
                    r => r.ForWholeYear == false && (r.MonthFrom == null || r.MonthTo == null || r.MonthTo < r.MonthFrom));

            if (invalidMonthSheet != null)
            {
                var index = AuthorizationSheets.IndexOf(emptyNumberSheet);
                modelState.AddError(m => this.AuthorizationSheets[index].Number, ValidationMessages.InvalidMonths);
            }

            //////////////////////////////

            //if (AuthorizationSheets.Where(r => r.ForWholeYear)
            //        .Any(sheet => sheet.AuthorizedForAccounts.Sum(r => r.Value) <= 0))
            //    modelState.AddError(ValidationMessages.AuthorizationValuesNotValid);

            //////////////////////////////

            var months = new HashSet<int>();
            foreach (var sheet in AuthorizationSheets.Where(r => r.ForWholeYear == false))
            {
                var index = AuthorizationSheets.IndexOf(sheet);

                if (sheet.AuthorizedForAccounts.Sum(r => r.Value) <= 0 )
                    modelState.AddError(ValidationMessages.AuthorizationValuesNotValid);

                if (sheet.MonthFrom == null)
                {
                    modelState.AddError(m => this.AuthorizationSheets[index].MonthFrom, ValidationMessages.InvalidMonths);
                    return;
                }

                if (sheet.MonthTo == null)
                {
                    modelState.AddError(m => this.AuthorizationSheets[index].MonthTo, ValidationMessages.InvalidMonths);
                    return;
                }

                var monthValidator = new MonthValidator(months);

                if (!monthValidator.TryAdd(sheet.MonthFrom.Value, sheet.MonthTo.Value))
                {
                    modelState.AddError(ValidationMessages.InvalidMonths);
                    return;
                }

                months = new HashSet<int>(monthValidator);
            }
        }
    }

    public class AuthorizationSheet
    {
        public bool CanChange { get; set; }
        public int AuthorizationId { get; set; }
        public bool ForWholeYear { get; set; }

        [Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.FromMonth))]
        public int? MonthFrom { get; set; }

        [Range(1, 12, ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        [Display(ResourceType = typeof(Title), Name = nameof(Title.FromMonth))]
        public int? MonthTo { get; set; }

        [Display(ResourceType = typeof(Title), Name = nameof(Title.AuthorizationNumber))]
        public string Number { get; set; }

        public IList<AuthorizedForAccount> AuthorizedForAccounts { get; set; } = new List<AuthorizedForAccount>();
    }

    public class AuthorizedForAccount
    {
        public int AccountingManualId { get; set; }
        public string AccountingManualName { get; set; }
        public string AccountingManualNumber { get; set; }

        //[Range(0, double.MaxValue, ErrorMessageResourceType = typeof(SharedMessages),
        //    ErrorMessageResourceName = nameof(SharedMessages.InvalidNumber))]
        public decimal Value { get; set; }
    }

    public class AuthorizationListItem
    {
        public int AuthorizationId { get; set; }
        public string AuthorizationNumber { get; set; }
    }
}