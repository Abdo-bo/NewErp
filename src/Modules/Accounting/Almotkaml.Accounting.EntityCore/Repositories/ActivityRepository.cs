using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class ActivityRepository : Repository<Activity>, IActivityRepository
    {
        private AccountingDbContext Context { get; }

        internal ActivityRepository(AccountingDbContext context, UnitOfWork unitOfWork)
            : base(context)
        {
            Context = context;
        }

        public IEnumerable<Activity> GetUserActivities(DateTime fromDate, DateTime toDate, int userId)
        {
            var userActivity = Context.Activities
              .Include(i => i.FiredBy_User)
              .Where(u => u.DateTime.Date >= fromDate && u.DateTime.Date <= toDate);

            if (userId > 0)
                userActivity = userActivity.Where(u => u.FiredBy_UserId == userId);

            return userActivity.OrderByDescending(a => a.DateTime);
        }
    }
}
