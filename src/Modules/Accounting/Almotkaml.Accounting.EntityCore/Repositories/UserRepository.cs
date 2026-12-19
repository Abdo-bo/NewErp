using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Domain.UserFactory;
using Almotkaml.Accounting.Repository;
using Almotkaml.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        private AccountingDbContext Context { get; }
        internal UserRepository(AccountingDbContext context, UnitOfWork unitOfWork)
            : base(context)
        {
            Context = context;
        }

        public override void Remove(User domain)
        {
            var activities = Context.Activities.Where(u => u.FiredBy_UserId == domain.UserId);
            Context.RemoveRange(activities);
            base.Remove(domain);
        }

        public override void AddRange(IEnumerable<User> domains)
        {
            var users = domains as IList<User> ?? domains.ToList();

            foreach (var user in users)
            {
                user.SetValue(nameof(user.Password), user.Password.ToPasswordHash());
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
                .Include(u => u.UserGroup)
                .AsNoTracking()
                .Where(u => u.UserName == name)
                .Select(u => UserBuilder.Existed()
                    .WithUserId(u.UserId)
                    .WithUserName(u.UserName)
                    .WithPassword(u.Password)
                    .BelongsToGroup(UserGroup.Existed(u.UserGroupId, u.UserGroup.Name,
                        EF.Property<string>(u.UserGroup,
                            Column(nameof(UserGroup.Permissions))).ToDeserializedObject<Permission>()))
                    .WithTitle(u.Title)
                    .NotifyOn(EF.Property<string>(u, Column(nameof(User.Notify))).ToDeserializedObject<Notify>())
                    .Biuld())
                .FirstOrDefault();

            if (user == null || string.IsNullOrEmpty(password) || !user.Password.IsPasswordValid(password))
                return null;

            if (user.Password.NeedsRehash())
                UpgradePassword(user.UserId, password);

            Detache(user);

            Context.Attach(user);
            Context.LoggedInUserId = user.UserId;
            return user;
        }

        public IEnumerable<User> GetUsersWithGroups() => Context.Users
            .Include(u => u.UserGroup)
            .Select(u => UserBuilder.Existed()
                .WithUserId(u.UserId)
                .WithUserName(u.UserName)
                .WithPassword(u.Password)
                .BelongsToGroup(UserGroup.Existed(u.UserGroupId, u.UserGroup.Name,
                    EF.Property<string>(u.UserGroup,
                        Column(nameof(UserGroup.Permissions))).ToDeserializedObject<Permission>()))
                .WithTitle(u.Title)
                .NotifyOn(
                    EF.Property<string>(u, Column(nameof(User.Notify))).ToDeserializedObject<Notify>())
                .Biuld())
                .OrderBy(u => u.UserGroupId)
                .ThenBy(u => u.Title);

        public IEnumerable<User> GetUsersWithGroups(int userGroupId) => Context.Users
            .Include(u => u.UserGroup)
            .Where(u => u.UserGroupId == userGroupId)
            .Select(u => UserBuilder.Existed()
                .WithUserId(u.UserId)
                .WithUserName(u.UserName)
                .WithPassword(u.Password)
                .BelongsToGroup(UserGroup.Existed(u.UserGroupId, u.UserGroup.Name,
                    EF.Property<string>(u.UserGroup,
                        Column(nameof(UserGroup.Permissions))).ToDeserializedObject<Permission>()))
                .WithTitle(u.Title)
                .NotifyOn(
                    EF.Property<string>(u, Column(nameof(User.Notify))).ToDeserializedObject<Notify>())
                .Biuld())
                .OrderBy(u => u.UserGroupId)
                .ThenBy(u => u.Title);

        public IEnumerable<User> GetAllUsersNotifications() => Context.Users
            .Select(u => UserBuilder.Existed()
                .WithUserId(u.UserId)
                .WithUserName(u.UserName)
                .WithPassword(u.Password)
                .BelongsToGroup(UserGroup.Existed(u.UserGroupId, u.UserGroup.Name,
                    EF.Property<string>(u.UserGroup,
                        Column(nameof(UserGroup.Permissions))).ToDeserializedObject<Permission>()))
                .WithTitle(u.Title)
                .NotifyOn(
                    EF.Property<string>(u, Column(nameof(User.Notify))).ToDeserializedObject<Notify>())
                .Biuld())
                .OrderBy(u => u.UserGroupId)
                .ThenBy(u => u.Title);

        public bool NameIsExisted(string name) => Context.Users
            .Any(u => u.UserName == name);

        public bool NameIsExisted(string name, int idToExcept) => Context.Users
            .Any(u => u.UserName == name && u.UserId != idToExcept);

        public override User Find(object id)
        {
            var user = Context.Users
                .AsNoTracking()
                .Select(u => UserBuilder.Existed()
                    .WithUserId(u.UserId)
                    .WithUserName(u.UserName)
                    .WithPassword(u.Password)
                    .BelongsToGroup(UserGroup.Existed(u.UserGroupId, u.UserGroup.Name,
                        EF.Property<string>(u.UserGroup,
                            Column(nameof(UserGroup.Permissions))).ToDeserializedObject<Permission>()))
                    .WithTitle(u.Title)
                    .NotifyOn(
                        EF.Property<string>(u, Column(nameof(User.Notify))).ToDeserializedObject<Notify>())
                    .Biuld()).FirstOrDefault(u => u.UserId == (int)id);

            if (user == null)
                return null;

            Detache(user);

            Context.Attach(user);
            return user;
        }

        public override IEnumerable<User> GetAll() => Context.Users
            .Select(u => UserBuilder.Existed()
                .WithUserId(u.UserId)
                .WithUserName(u.UserName)
                .WithPassword(u.Password)
                .BelongsToGroup(UserGroup.Existed(u.UserGroupId, u.UserGroup.Name,
                    EF.Property<string>(u.UserGroup,
                        Column(nameof(UserGroup.Permissions))).ToDeserializedObject<Permission>()))
                .WithTitle(u.Title)
                .NotifyOn(
                    EF.Property<string>(u, Column(nameof(User.Notify))).ToDeserializedObject<Notify>())
                .Biuld())
                .OrderBy(u => u.UserGroupId)
                .ThenBy(u => u.Title);


        private void Detache(User user)
        {
            var userEntry = Context.ChangeTracker.Entries<User>()
            .FirstOrDefault(e => e.Entity.UserId == user.UserId);

            if (userEntry != null)
                userEntry.State = EntityState.Detached;
        }
    }
}
