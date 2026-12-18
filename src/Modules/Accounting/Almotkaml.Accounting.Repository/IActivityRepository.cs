using System;
using System.Collections.Generic;
using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;

namespace Almotkaml.Accounting.Repository
{
    public interface IActivityRepository : IRepository<Activity>
    {
        IEnumerable<Activity> GetUserActivities(DateTime fromDate, DateTime toDate, int userId);

    }
}