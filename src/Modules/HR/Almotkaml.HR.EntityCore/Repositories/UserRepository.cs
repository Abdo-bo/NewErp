using Almotkaml.Extensions;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Domain.UserFactory;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        private HrDbContext Context { get; }
        internal UserRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }

        public override void Remove(User domain)
        {
            var activities = Context.Activities.Where(a => a.FiredBy_UserId == domain.UserId);
            Context.RemoveRange(activities);
            base.Remove(domain);
        }

        public override void AddRange(IEnumerable<User> domains)
        {
            var users = domains as IList<User> ?? domains.ToList();

            foreach (var user in users)
            {
                user.SetValue(u => u.Password, user.Password.ToPasswordHash());
            }
            base.AddRange(users);
        }

                private void UpgradePassword(int userId, string plainPassword)
        {
            var entity = Context.Users.FirstOrDefault(u => u.UserId == userId);
            if (entity == null)
                return;
            entity.SetValue(u => u.Password, plainPassword.ToPasswordHash());
            Context.SaveChanges();
        }

public User GetByNameAndPassword(string name, string password)
        {
            var user = Context.Users
                .Include(u => u.Employee)
                .Include(u => u.UserGroup)
                .AsNoTracking()
                .Where(u => u.UserName == name)
                .Select(u => UserBuilder.Existed()
                    .WithUserId(u.UserId)
                    .WithUserName(u.UserName)

                    .WithPassword(u.Password)
                .WithCheckPerm(u.CheckUserPerm)
                    .BelongsToGroup(UserGroup.Existed(u.UserGroupId, u.UserGroup.Name,
                        EF.Property<string>(u.UserGroup,
                            Column(nameof(UserGroup.Permissions))).ToDeserializedObject<Permission>()))
                    .WithTitle(u.Title)
                    .WithTechnicalSupport(u.TechnicalSupport)
                    .NotifyOn(EF.Property<string>(u, Column(nameof(User.Notify))).ToDeserializedObject<Notify>())
                    .WithEmployeeId(u.EmployeeId)
                    .Biuld())
                .FirstOrDefault();

            if (user == null || string.IsNullOrEmpty(password) || !user.Password.IsPasswordValid(password))
                return null;

            if (user.Password.NeedsRehash())
                UpgradePassword(user.UserId, password);

            Detache(user);

            Context.Attach(user);
            Context.LoggedInUserId = user.UserId;
            user.Employee = user?.EmployeeId > 0 ? Context.Employees.Find(user.EmployeeId) : user.Employee;
            return user;
        }

        public IEnumerable<User> GetUsersWithGroups() => Context.Users
            .Include(u => u.Employee)
            .Include(u => u.UserGroup);

        public IEnumerable<User> GetUsersWithGroups(int userGroupId) => Context.Users
            .Include(u => u.Employee)
            .Include(u => u.UserGroup)
            .Where(u => u.UserGroupId == userGroupId)
            .Select(u => UserBuilder.Existed()
                .WithUserId(u.UserId)
                .WithUserName(u.UserName)
                .WithPassword(u.Password)
                .WithCheckPerm(u.CheckUserPerm)
                .BelongsToGroup(UserGroup.Existed(u.UserGroupId, u.UserGroup.Name,
                        EF.Property<string>(u.UserGroup,
                        Column(nameof(UserGroup.Permissions))).ToDeserializedObject<Permission>()))
                .WithTitle(u.Title)
            .WithTechnicalSupport(u.TechnicalSupport)
                .NotifyOn(
                    EF.Property<string>(u, Column(nameof(User.Notify))).ToDeserializedObject<Notify>())
             .WithEmployeeId(u.EmployeeId)
                .Biuld());

        public IEnumerable<User> GetAllUsersNotifications() => Context.Users
            .Include(u => u.Employee)
            .Select(u => UserBuilder.Existed()
                .WithUserId(u.UserId)
                .WithUserName(u.UserName)
                .WithPassword(u.Password)
            .WithCheckPerm(u.CheckUserPerm)
                .BelongsToGroup(UserGroup.Existed(u.UserGroupId, u.UserGroup.Name,
                    EF.Property<string>(u.UserGroup,
                        Column(nameof(UserGroup.Permissions))).ToDeserializedObject<Permission>()))
                .WithTitle(u.Title)
            .WithTechnicalSupport(u.TechnicalSupport)
                .NotifyOn(
                    EF.Property<string>(u, Column(nameof(User.Notify))).ToDeserializedObject<Notify>())
           .WithEmployeeId(u.EmployeeId)
                .Biuld());

        public bool NameIsExisted(string name) => Context.Users
            .Any(u => u.UserName == name);

        public bool NameIsExisted(string name, int idToExcept) => Context.Users
            .Any(u => u.UserName == name && u.UserId != idToExcept);
        public bool NameIsExisted(string name, int idToExcept, int idEmployee) => Context.Users
            .Include(u => u.Employee)
            .Any(u => u.UserName == name && u.UserId != idToExcept && u.EmployeeId != idEmployee);
        public override User Find(object id)
        {
            var user = Context.Users
                .Include(u => u.Employee).AsNoTracking()
                .Select(u => UserBuilder.Existed()
                    .WithUserId(u.UserId)
                    .WithUserName(u.UserName)
                    .WithPassword(u.Password)
                    .WithCheckPerm(u.CheckUserPerm)
                    .BelongsToGroup(UserGroup.Existed(u.UserGroupId, u.UserGroup.Name,
                        EF.Property<string>(u.UserGroup,
                            Column(nameof(UserGroup.Permissions))).ToDeserializedObject<Permission>()))
                    .WithTitle(u.Title)
                    .WithTechnicalSupport(u.TechnicalSupport)
                    .NotifyOn(
                        EF.Property<string>(u, Column(nameof(User.Notify))).ToDeserializedObject<Notify>())
                         .WithEmployeeId(u.EmployeeId)
                    .Biuld()).FirstOrDefault(u => u.UserId == (int)id);

            if (user == null)
                return null;

            Detache(user);

            Context.Attach(user);
            return user;
        }

        public override IEnumerable<User> GetAll() => Context.Users
            .Include(u => u.Employee).Select(u => UserBuilder.Existed()
                .WithUserId(u.UserId)
                .WithUserName(u.UserName)
                .WithPassword(u.Password)
            .WithCheckPerm(u.CheckUserPerm)
                .BelongsToGroup(UserGroup.Existed(u.UserGroupId, u.UserGroup.Name,
                    EF.Property<string>(u.UserGroup,
                        Column(nameof(UserGroup.Permissions))).ToDeserializedObject<Permission>()))
                .WithTitle(u.Title)
            .WithTechnicalSupport(u.TechnicalSupport)
                .NotifyOn(EF.Property<string>(u, Column(nameof(User.Notify))).ToDeserializedObject<Notify>())
              .WithEmployeeId(u.EmployeeId)
                .Biuld());
        public IEnumerable<User> GetAllWithEmployee() =>
            Context.Users
           .Include(u => u.Employee).Where(u => u.EmployeeId != null || u.EmployeeId > 0);
        public IEnumerable<User> GetAllWithOutEmployee() =>
          Context.Users
         .Include(u => u.Employee);
        private void Detache(User user)
        {
            var userEntry = Context.ChangeTracker.Entries<User>()
            .FirstOrDefault(e => e.Entity.UserId == user.UserId);

            if (userEntry != null)
                userEntry.State = EntityState.Detached;
        }



        public IEnumerable<User> GetUserPerm(int ID)
        {
            return Context.Users
                .Include(u => u.Employee).Where(s => s.UserId == ID);
        }
    }
}
