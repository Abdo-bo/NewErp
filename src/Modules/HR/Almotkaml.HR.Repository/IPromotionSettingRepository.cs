using Almotkaml.HR.Domain;
using Almotkaml.Repository;
using System.Collections.Generic;

namespace Almotkaml.HR.Repository
{
    public interface IPromotionSettingRepository : IRepository<PromotionSetting>
    {
        IEnumerable<PromotionSetting> PromotionSettingsIsExisted(int From, int To);
    }
}