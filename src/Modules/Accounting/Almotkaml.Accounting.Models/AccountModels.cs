using Almotkaml.Accounting.Models.Resources;
using Almotkaml.Extensions;
using Almotkaml.Models;
using Almotkaml.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.Accounting.Models
{
    public class LoginModel : ILoginModel
    {
        [Required(ErrorMessageResourceType = typeof(SharedMessages)
                    , ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.UserName))]
        public string UserName { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages)
                    , ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Password))]
        public string Password { get; set; }

        [Range(1990, 3000, ErrorMessageResourceType = typeof(SharedMessages)
                    , ErrorMessageResourceName = nameof(SharedMessages.TrueYear))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.Year))]
        public int Year { get; set; }
        public IEnumerable<int> YearsList { get; set; } = new HashSet<int>();
        public bool IsValid() => true;

        public string ValidationMessage { get; set; }
    }


    public class ProfileModel : IProfileModel, IValidatable
    {
        public Permission Permissions { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages)
                    , ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.UserTitle))]
        public string Title { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages)
                    , ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.UserName))]
        public string UserName { get; set; }

        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.OldPassword))]
        public string OldPassword { get; set; }

        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.NewPassword))]
        public string NewPassword { get; set; }

        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.ConfirmPassword))]
        public string ConfirmPassword { get; set; }

        [Display(ResourceType = typeof(SharedTitles), Name = nameof(SharedTitles.ChangePassword))]
        public bool ChangePassword { get; set; }
        public void Validate(ModelState modelState)
        {
            if (!ChangePassword)
                return;

            if (string.IsNullOrWhiteSpace(NewPassword))
                modelState.AddError(
                    m => this.NewPassword,
                    string.Format(SharedMessages.IsRequired,
                        this.GetAttribute<DisplayAttribute>(nameof(NewPassword))?.Name));

            if (NewPassword != ConfirmPassword)
                modelState.AddError(m => this.ConfirmPassword, SharedMessages.PasswordNotMatch);
        }
    }

    public class NotificationEditModel
    {
        public Notify Notifications { get; set; } = new Notify();
    }

    public class NotificationShowItem
    {
        public int Number { get; set; }
        public string UserTitle { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public DateTime DateTime { get; set; }

        public string GetTime()
        {
            var differ = DateTime.Now - DateTime;

            if (differ.Days > 365)
                return string.Format(Title.SinceYears, (differ.Days * 365).ToString("0"));

            if (differ.Days > 30)
                return string.Format(Title.SinceMonths, (differ.Days * 30).ToString("0"));

            if (differ.Days > 1)
                return string.Format(Title.SinceDays, differ.Days);

            if (differ.Hours > 1)
                return string.Format(Title.SinceHours, differ.Hours);

            if (differ.Minutes > 1)
                return string.Format(Title.SinceMinutes, differ.Minutes);

            return Title.SinceMinute;
        }
    }
}