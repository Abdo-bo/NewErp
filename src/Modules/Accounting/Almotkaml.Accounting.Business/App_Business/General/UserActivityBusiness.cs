using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;

namespace Almotkaml.Accounting.Business.App_Business.General
{
    public sealed class UserActivityBusiness : Business, IUserActivityBusiness
    {
        internal UserActivityBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.UserActivity && permission;

        public UserActivityModel Index()
        {
            if (!HavePermission())
                return Null<UserActivityModel>(RequestState.NoPermission);

            return new UserActivityModel()
            {
                DateFrom = ApplicationUser.BeginOfMonth.FormatToString(),
                DateTo = ApplicationUser.NowDate.FormatToString(),
                UserList = UnitOfWork.Users.GetAll().ToList()
            };
        }

        public bool Search(UserActivityModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            model.GridRows = UnitOfWork.Activities
                .GetUserActivities(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime(), model.UserId ?? 0)
                .ToGrid();

            return true;
        }

        public void Refresh(UserActivityModel model)
        {

        }
    }
}
