using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface IAlimonyReportBusiness

    {
        AlimonyReportModel Prepare();
        bool View(AlimonyReportModel model);
        bool Refresh(AlimonyReportModel model);
    }
}