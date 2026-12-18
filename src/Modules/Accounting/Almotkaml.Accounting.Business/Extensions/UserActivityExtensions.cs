using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Attributes;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class UserActivityExtensions
    {
        public static IEnumerable<UserActivityGridrow> ToGrid(this IEnumerable<Activity> inventories)
         => inventories.Select(i => new UserActivityGridrow()
         {
             DateTime = i.DateTime.ToString(),
             ActivityId = i.ActivityId,
             Type = typeof(Notify).GetAttribute<PhraseAttribute>(i.Type)?.Display,
             UserTitle = i.FiredBy_User.Title
         });
    }
}
