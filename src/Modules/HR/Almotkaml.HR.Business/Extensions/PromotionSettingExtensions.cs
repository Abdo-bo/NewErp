using Almotkaml.HR.Domain;
using Almotkaml.HR.Models;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.Business.Extensions
{
    public static class PromotionSettingExtensions
    {
        public static IEnumerable<PromotionSettingListItem> ToList(this IEnumerable<PromotionSetting> promotionSettings)
            => promotionSettings.Select(d => new PromotionSettingListItem()
            {
                FromDegree  = d.FromDegree ,
                ToDegree  = d.ToDegree ,
                YearsCount=d.YearsCount??0 ,
            });

        public static IEnumerable<PromotionSettingGridRow> ToGrid(this IEnumerable<PromotionSetting> promotionSettings)
            => promotionSettings.Select(d => new PromotionSettingGridRow()
            {
                PromotionSettingId = d.PromotionSettingId,
                FromDegree = d.FromDegree,
                ToDegree = d.ToDegree,
                YearsCount = d.YearsCount ?? 0,
            });
    }
}