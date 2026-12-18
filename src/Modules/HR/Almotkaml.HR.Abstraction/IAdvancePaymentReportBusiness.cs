using Almotkaml.HR.Models;

namespace Almotkaml.HR.Abstraction
{
    public interface IAdvancePaymentReportBusiness
    {
        AdvancePaymentReportModels Prepare();
        AdvancePaymentReportModels Index(AdvancePaymentReportModels model);
        //bool View(AdvancePaymentReportModel model);

        void Refresh(AdvancePaymentReportModels model);
        bool View(AdvanceDetectionReportModel model);
        bool View(EmployeeAdvanceDetectionReportModel model);
    }
}