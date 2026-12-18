using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface ISocialSecurityFundReportBusiness
    {
        SocialSecurityFundReportModel Prepare();
        void Refresh(SocialSecurityFundReportModel model);
        bool View(SocialSecurityFundReportModel model);
    }
}