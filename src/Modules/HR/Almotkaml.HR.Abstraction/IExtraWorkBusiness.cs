using Almotkaml.Business;
using Almotkaml.HR.Models;
using System;

namespace Almotkaml.HR.Abstraction
{
    public interface IExtraWorkBusiness : ISimpleBusiness<ExtraWorkModel, long>
    {
        int GetExtraWorkHours(DateTime dateFrom, DateTime dateTo, ISettings settings, ExtraWorkModel model);
        int GetVacationExtraWorkHours(DateTime dateFrom, DateTime dateTo, ISettings settings, ExtraWorkModel model);
    }
}
