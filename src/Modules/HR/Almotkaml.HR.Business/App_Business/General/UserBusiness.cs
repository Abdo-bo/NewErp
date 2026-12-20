using System;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.General
{
    public class UserBusiness : Business, IUserBusiness
    {
        public UserBusiness(HumanResource humanResource) : base(humanResource)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.User && permission;

        public UserIndexModel Index() => Index(0);

        public UserIndexModel Index(int userGroupId)
        {
            if (!HavePermission())
                return Null<UserIndexModel>(RequestState.NoPermission);

            var users = userGroupId > 0
                ? UnitOfWork.Users.GetUsersWithGroups(userGroupId)
                : UnitOfWork.Users.GetUsersWithGroups();

            var adminUser = UnitOfWork.Users.Find(ApplicationUser.Id);
            if (adminUser == null)
                return Null<UserIndexModel>(RequestState.NotFound);

            var technicalSupportUser = UnitOfWork.Users.GetAll().FirstOrDefault(u => u.TechnicalSupport);
            var userGroupList = adminUser.TechnicalSupport || technicalSupportUser == null
                ? UnitOfWork.UserGroups.GetAll().ToList()
                : UnitOfWork.UserGroups.GetAll().ToList(technicalSupportUser.UserGroupId);

            return new UserIndexModel()
            {
                UserGrid = users.ToGrid(),
                CanCreate = ApplicationUser.Permissions.User_Create,
                CanEdit = ApplicationUser.Permissions.User_Edit,
                CanDelete = ApplicationUser.Permissions.User_Delete,
                UserGroupId = userGroupId,
                UserGroupList = userGroupList,

            };
        }


        public UserCreateModel Prepare()
        {
            if (!HavePermission(ApplicationUser.Permissions.User_Create))
                return Null<UserCreateModel>(RequestState.NoPermission);

            var adminUser = UnitOfWork.Users.Find(ApplicationUser.Id);
            if (adminUser == null)
                return Null<UserCreateModel>(RequestState.NotFound);

            var technicalSupportUser = UnitOfWork.Users.GetAll().FirstOrDefault(u => u.TechnicalSupport);
            var usersGroupList = adminUser.TechnicalSupport || technicalSupportUser == null
                ? UnitOfWork.UserGroups.GetAll().ToList()
                : UnitOfWork.UserGroups.GetAll().ToList(technicalSupportUser.UserGroupId);

            return new UserCreateModel()
            {
                UserGroupList = usersGroupList,
                EmployeeList = UnitOfWork.Employees.GetAll().ToEmployeeList(),
            };
        }

        public void Refresh(UserCreateModel model)
        {
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId ?? 0);

            if (employee == null)
                return;
            model.EmployeeName = employee.GetFullName();

        }
        public void Refresh(UserEditModel model)
        {
            var employee = UnitOfWork.Employees.GetEmployeeNameById(model.EmployeeId ?? 0);

            if (employee == null)
                return;
            model.EmployeeName = employee.GetFullName();
        }

        public bool Create(UserCreateModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.User_Create))
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (UnitOfWork.Users.NameIsExisted(model.UserName))
                return NameExisted(m => model.UserName);

            var user = User.New()
                .WithUserName(model.UserName)
                .WithPassword(model.Password)
                 .WithCheckPerm(model.CheckPerm)
                .BelongsToGroupId(model.UserGroupId)
                .WithTitle(model.Title)
                .WithTechnicalSupport(false)
                .NotifyOn(new Notify())
                .WithEmployeeId(model.EmployeeId)
                .Biuld();

            UnitOfWork.Users.Add(user);

            UnitOfWork.Complete(n => n.User_Create, "قام بإضافة مستخدم جديد" + " " + user.UserName);

            return SuccessCreate();
        }

        public UserEditModel Find(int id)
        {
            if (!HavePermission())
                return Null<UserEditModel>(RequestState.NoPermission);

            if (id <= 0)
                return Null<UserEditModel>(RequestState.BadRequest);

            var user = UnitOfWork.Users.Find(id);

            if (user == null)
                return Null<UserEditModel>(RequestState.NotFound);

            var adminUser = UnitOfWork.Users.Find(ApplicationUser.Id);
            if (adminUser == null)
                return Null<UserEditModel>(RequestState.NotFound);

            var technicalSupportUser = UnitOfWork.Users.GetAll().FirstOrDefault(u => u.TechnicalSupport);
            var userGroupList = adminUser.TechnicalSupport || technicalSupportUser == null
                ? UnitOfWork.UserGroups.GetAll().ToList()
                : UnitOfWork.UserGroups.GetAll().ToList(technicalSupportUser.UserGroupId);

            var employee = UnitOfWork.Employees.Find(user.EmployeeId ?? 0);
            return new UserEditModel()
            {
                UserName = user.UserName,
                Title = user.Title,
                UserGroupId = user.UserGroupId,
                UserGroupList = userGroupList,
                ChangePassword = false,
                CanSubmit = ApplicationUser.Permissions.User_Edit,
                EmployeeId = user.EmployeeId,
                EmployeeName = employee?.GetFullName(),
                EmployeeList = UnitOfWork.Employees.GetAll().ToEmployeeList(),
            };
        }

        public bool Edit(int id, UserEditModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.User_Edit))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            if (!ModelState.IsValid(model))
                return false;

            var user = UnitOfWork.Users.Find(id);

            if (user == null)
                return Fail(RequestState.NotFound);

            if (model.EmployeeId > 0)
                if (UnitOfWork.Users.NameIsExisted(model.UserName, id, model.EmployeeId ?? 0))
                    return NameExisted(m => model.UserName);

            if (UnitOfWork.Users.NameIsExisted(model.UserName, id))
                return NameExisted(m => model.UserName);
            if (model.ChangePassword)
            {

                user.Modify()
                    .UserName(model.UserName)
                    .Password(model.NewPassword)
                    .GroupId(model.UserGroupId)
                    .Title(model.Title)
                    .EemployeeId(model.EmployeeId)
                    .Confirm();
            }
            else
            {

                user.Modify()
                    .UserName(model.UserName)
                    .GroupId(model.UserGroupId)
                    .Title(model.Title)
                    .EemployeeId(model.EmployeeId)
                    .Confirm();
            }

            UnitOfWork.Complete(n => n.User_Edit, " قام بتحديث بيانات المستخدم" + " " + user.UserName);

            return SuccessEdit();
        }

        public bool Delete(int id, UserEditModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.User_Delete))
                return Fail(RequestState.NoPermission);

            if (id <= 0)
                return Fail(RequestState.BadRequest);

            var user = UnitOfWork.Users.Find(id);

            if (user == null)
                return Fail(RequestState.NotFound);

            UnitOfWork.Users.Remove(user);

            if (!UnitOfWork.TryComplete(n => n.User_Delete, "قام بحذف مستخدم" + " " + user.UserName))
                return Fail(UnitOfWork.Message);

            return SuccessDelete();
        }


    }
}