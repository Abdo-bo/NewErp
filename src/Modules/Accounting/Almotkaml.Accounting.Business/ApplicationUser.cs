using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using System;

namespace Almotkaml.Accounting.Business
{
    public class ApplicationUser : ApplicationUser<Permission, User, LoginModel, IApplicationUser>, IApplicationUser
    {
        public int Year { get; private set; }
        public Notify Notify { get; private set; }
        public DateTime BeginOfYear => new DateTime(Year, 1, 1);
        public DateTime BeginOfMonth => new DateTime(Year, DateTime.Now.Month, 1);
        public DateTime NowDate => new DateTime(Year, DateTime.Now.Month, DateTime.Now.Day);
        public DateTime EndOfYear => new DateTime(Year, 12, 31);
        public int LASTYear => Year - 1 ;
        // add by ali alherbade
        public DateTime SetDate(int year,int month , int day) => new DateTime(year, month, day);
        //
        public override void Set(User user, LoginModel model)
        {
            Check.NotNull(user, nameof(user));
            Check.NotNull(model, nameof(model));

            Id = user.UserId;
            UserName = user.UserName;
            Title = user.Title;
            Permissions = user.UserGroup.Permissions;
            Notify = user.Notify;
            Year = model.Year;
        }

        public override IApplicationUser AsInterface() => this;
    }
}