using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface ISalariesFormReportBusiness

    {
        SalariesFormReportModel Prepare();
        SalaryCertificateReportModel PrepareCertificate();
        bool View(SalariesFormReportModel model);
        bool ViewStatic(SalariesFormReportModel model);
        void Refresh(SalariesFormReportModel model);
        bool View(SalaryCertificateReportModel model);
        void Refresh(SalaryCertificateReportModel model);
    }
}