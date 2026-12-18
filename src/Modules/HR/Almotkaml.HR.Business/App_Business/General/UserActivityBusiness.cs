using Almotkaml.Extensions;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Models;
using System;
using Almotkaml.HR.Abstraction;

namespace Almotkaml.HR.Business.App_Business.General
{
    public class UserActivityBusiness : Business, IUserActivityBusiness
    {
        public UserActivityBusiness(HumanResource humanResource) : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.UserActivity && permission;

        public UserActivityModel Index()
        {
            if (!HavePermission())
                return Null<UserActivityModel>(RequestState.NoPermission);
            //*****************************************
            var loginUser = ApplicationUser.Id;
            var adminUser = UnitOfWork.Users.Find(ApplicationUser.Id)?.Employee == null ? true : false;
            //*****************************************
            return new UserActivityModel()
            {
                ActivityDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).FormatToString(),
                DateTo = DateTime.Today.FormatToString(),
                UserListItems = (adminUser) ? UnitOfWork.Users.GetAllWithOutEmployee().ToList() : UnitOfWork.Users.GetAllWithEmployee().ToList(),
            };
        }

        public bool Search(UserActivityModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            model.GridRows = UnitOfWork.Activities
                .GetUserActivities(model.ActivityDate.ToDateTime(), model.DateTo.ToDateTime(), model.UserId ?? 0)
                .ToGrid();

            return true;
        }

        public void Refresh(UserActivityModel model)
        {

        }
    }
}
