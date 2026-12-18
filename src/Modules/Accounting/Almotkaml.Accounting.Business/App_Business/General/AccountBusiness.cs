using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Models;
using Almotkaml.Attributes;
using Almotkaml.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.General
{
    public sealed class AccountBusiness : Business, IAccountBusiness
    {
        internal AccountBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        public LoginModel Prepare()
        {
            return new LoginModel()
            {
                Year = DateTime.Now.Year,
                YearsList = UnitOfWork.FiscalYears.GetAll().OrderByDescending(x=>x.Year).ToYearList()
            };
        }

        public bool Login(LoginModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var user = UnitOfWork.Users.GetByNameAndPassword(model.UserName, model.Password);

            if (user == null)
                return LoginFailed(m => model.UserName);

            if (!UnitOfWork.FiscalYears.YearExisted(model.Year))
                return Fail(Messages.FiscalYearNotExisted);

            return true;
        }

        public ProfileModel Profile()
        {
            return new ProfileModel()
            {
                UserName = ApplicationUser.UserName,
                Title = ApplicationUser.Title,
                ChangePassword = false,
                Permissions = ApplicationUser.Permissions
            };
        }

        public bool Update(ProfileModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var user = UnitOfWork.Users.Find(ApplicationUser.Id);

            if (user == null)
                return Fail(RequestState.NotFound);

            if (model.ChangePassword)
            {
                user.Modify()
                    .UserName(model.UserName)
                    .Title(model.Title)
                    .Password(model.NewPassword)
                    .Confirm();
            }
            else
            {
                user.Modify()
                    .UserName(model.UserName)
                    .Title(model.Title)
                    .Confirm();
            }

            UnitOfWork.Complete(null);

            return SuccessEdit();
        }

        public NotificationEditModel Notifications()
        {
            return new NotificationEditModel()
            {
                Notifications = ApplicationUser.Notify
            };
        }

        public bool Update(NotificationEditModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var user = UnitOfWork.Users.Find(ApplicationUser.Id);

            if (user == null)
                return Fail(RequestState.NotFound);

            user.Modify()
                .NotifyOn(model.Notifications)
                .Confirm();

            UnitOfWork.Complete(null);

            return SuccessEdit();
        }

        public void Logout() { }

        public IList<NotificationShowItem> ShowRecent()
            => UnitOfWork.Notifications
                .GetRecent(ApplicationUser.Id)
                .Select(n => new NotificationShowItem()
                {
                    Number = n.Notifications.Count,
                    Message = typeof(Notify).GetAttribute<PhraseAttribute>(n.Type)?.Display,
                    UserTitle = n.Receiver_User?.Title,
                    DateTime = n.DateTime ?? DateTime.Today,
                    IsRead = n.IsRead
                })
                .ToList();
    }
}
