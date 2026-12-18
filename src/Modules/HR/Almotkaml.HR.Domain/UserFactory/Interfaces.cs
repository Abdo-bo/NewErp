namespace Almotkaml.HR.Domain.UserFactory
{
    public interface IIdHolder
    {
        INameHolder WithUserId(int userId);
    }
    public interface INameHolder
    {
        IPasswordHolder WithUserName(string userName);
    }
    public interface IPasswordHolder
    {
        ICheckPermHolder WithPassword(string password);
    }
    public interface ICheckPermHolder
    {
        IGroupHolder WithCheckPerm(int CheckPerm);
    }
    public interface IGroupHolder
    {
        ITitleHolder BelongsToGroupId(int userGroupId);
        ITitleHolder BelongsToGroup(UserGroup userGroup);
    }

    public interface ITitleHolder
    {
        ITechnicalSupportHolder WithTitle(string title);
    }
    public interface ITechnicalSupportHolder
    {
        INotifyHolder WithTechnicalSupport(bool technicalSupport);
    }
    public interface INotifyHolder
    {
        IEmployeeIdHolder NotifyOn(Notify notify);
    }
    public interface IEmployeeIdHolder
    {
        IBuild WithEmployeeId(int? employeeId);
        IBuild WithEmployee(Employee employee);
    }
    public interface IBuild
    {
        User Biuld();
    }
}