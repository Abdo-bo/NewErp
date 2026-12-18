using Almotkaml.Business;
using Almotkaml.HR.Models;
using System;
using System.Collections.Generic;

namespace Almotkaml.HR.Abstraction
{
    public interface IVacationBusiness : ISimpleBusiness<VacationModel, int>
    {
        bool VacationBalancYear(VacationModel model);
        bool VacationReport(VacationModel model, int id);
        void Refresh2(VacationModel model);
        List<SalaryMonthsListItem> CountDaysFrom(DateTime dateFrom, DateTime dateTo, VacationModel model);
    }
}