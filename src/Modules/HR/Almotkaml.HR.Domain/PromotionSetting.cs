using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Domain
{
    public class PromotionSetting
    {
        public static PromotionSetting New(int fromDegree, int toDegree, int yearsCount,bool IsDeleted)
        {
            Check.MoreThanZero (fromDegree, nameof(fromDegree));
            Check.MoreThanZero (toDegree, nameof(toDegree));
            var promotionSetting = new PromotionSetting()
            {
                FromDegree = fromDegree,
                ToDegree = toDegree,
                YearsCount = yearsCount,
                IsDeleted = IsDeleted,
        };


            return promotionSetting;
        }
        internal PromotionSetting()
        {

        }

        public int PromotionSettingId { get; private set; }
        public int FromDegree { get; internal set; }
        public int ToDegree { get; internal set; }
        public int? YearsCount { get; internal set; }
        public bool IsDeleted { get; internal set; }

        public void Modify(int fromDegree, int toDegree, int yearsCount)
        {
            Check.MoreThanZero (fromDegree, nameof(fromDegree));
            Check.MoreThanZero (toDegree, nameof(toDegree));
            FromDegree = fromDegree;
            ToDegree = toDegree;
            YearsCount = yearsCount;

        }
        public void Modify(bool isDeleted)
        {
            IsDeleted = isDeleted;

        }
    }



}