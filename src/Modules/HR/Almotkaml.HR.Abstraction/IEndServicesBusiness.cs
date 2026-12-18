using Almotkaml.Business;
using Almotkaml.HR.Models;
using System;

namespace Almotkaml.HR.Abstraction
{
    public interface IEndServicesBusiness : IDefaultBusiness<EndServicesIndexModel, EndServicesFormModel, int>
    {
        bool View(SettlementReportModel model);
        bool GetLastSalariesReport(EndServicesIndexModel model, int id, DateTime dataFrom, DateTime datato);

    }
}
