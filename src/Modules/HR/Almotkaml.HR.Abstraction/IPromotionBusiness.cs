using Almotkaml.Business;
using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface IPromotionBusiness : ISimpleBusiness<PromotionModel, int>
    {
        void Refresh(PromotionModel model, int id);


        void RefreshExtraordinary(ExtraordinaryPromotionModel model);
        bool SelectExtraordinary(ExtraordinaryPromotionModel model);
        bool CreateExtraordinary(ExtraordinaryPromotionModel model);
        bool EditExtraordinary(ExtraordinaryPromotionModel model);
        bool DeleteExtraordinary(ExtraordinaryPromotionModel model);
        //void ClearExtraordinary(ExtraordinaryPromotionModel model);


        void RefreshSettlement(PromotionModel model);
        bool SelectSettlement(PromotionModel model);
        bool CreateSettlement(PromotionModel model);
        bool EditSettlement(PromotionModel model);
        bool DeleteSettlement(PromotionModel model);
        //void ClearSettlement(PromotionModel model);


    }


}