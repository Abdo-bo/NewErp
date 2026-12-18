namespace Almotkaml.HR.Domain.UserFactory
{
    public class UserBuilder : INameHolder, IPasswordHolder, ICheckPermHolder, IGroupHolder, ITitleHolder, ITechnicalSupportHolder
        , INotifyHolder
        , IEmployeeIdHolder, IBuild
        , IIdHolder
    {
        public static IIdHolder Existed()
        {
            return new UserBuilder();
        }
        internal UserBuilder() { }
        private User User { get; } = new User();
        public INameHolder WithUserId(int userId)
        {
            Check.MoreThanZero(userId, nameof(userId));
            User.UserId = userId;

            return this;
        }

        public IPasswordHolder WithUserName(string userName)
        {
            Check.NotEmpty(userName, nameof(userName));
            User.UserName = userName;

            return this;
        }

        public ICheckPermHolder WithPassword(string password)
        {
            Check.NotEmpty(password, nameof(password));

            User.Password = password;

            return this;
        }
        public IGroupHolder WithCheckPerm(int CheckPerm)
        {


            User.CheckUserPerm = CheckPerm;

            return this;
        }
        public ITitleHolder BelongsToGroupId(int userGroupId)
        {
            Check.MoreThanZero(userGroupId, nameof(userGroupId));
            User.UserGroupId = userGroupId;

            return this;
        }
        public ITitleHolder BelongsToGroup(UserGroup userGroup)
        {
            Check.NotNull(userGroup, nameof(userGroup));

            User.UserGroup = userGroup;
            User.UserGroupId = userGroup.UserGroupId;

            return this;
        }
        public ITechnicalSupportHolder WithTitle(string title)
        {
            Check.NotEmpty(title, nameof(title));
            User.Title = title;

            return this;
        }
        public INotifyHolder WithTechnicalSupport(bool technicalSupport)
        {
            Check.NotNull(technicalSupport, nameof(technicalSupport));
            User.TechnicalSupport = technicalSupport;

            return this;
        }
        public IEmployeeIdHolder NotifyOn(Notify notify)
        {
            Check.NotNull(notify, nameof(notify));
            User.Notify = notify;
            return this;
        }
        public IBuild WithEmployeeId(int? employeeId)
        {
            //Check.MoreThanZero(employeeId, nameof(employeeId));
            User.EmployeeId = employeeId;
            return this;
        }

        public IBuild WithEmployee(Employee employee)
        {
            Check.NotNull(employee, nameof(employee));
            User.EmployeeId = employee.EmployeeId;
            User.Employee = employee;
            return this;
        }

        public User Biuld()
        {
            return User;
        }

    }

}