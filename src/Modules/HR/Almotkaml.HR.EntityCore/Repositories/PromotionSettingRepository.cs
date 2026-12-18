using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using System.Linq;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class PromotionSettingRepository : Repository<PromotionSetting>, IPromotionSettingRepository
    {
        private HrDbContext Context { get; }

        internal PromotionSettingRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }

        public IEnumerable<PromotionSetting> PromotionSettingsIsExisted(int From, int To)
    => Context.PromotionSettings
              .Where(v => v.IsDeleted == false);

        public bool NameIsExisted(string name, int idToExcept)
        {
            throw new NotImplementedException();
        }
    }
}