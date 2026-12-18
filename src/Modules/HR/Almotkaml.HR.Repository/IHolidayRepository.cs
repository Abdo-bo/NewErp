using System;
using Almotkaml.HR.Domain;
using Almotkaml.Repository;
using System.Collections.Generic;

namespace Almotkaml.HR.Repository
{
    public interface IHolidayRepository : IRepository<Holiday>, ICheckNameExisted
    {
        //int HolidayCount(DateTime dateFrom, DateTime dateTo);
        int HolidayCountWithOutWeeklyHoliday(DateTime dateFrom, DateTime dateTo);
        int HolidayCountWithOutWeeklyHoliday2(DateTime dateFrom, DateTime dateTo);
        int HolidayCount(DateTime dateFrom, DateTime dateTo, ISettings settings);
        IEnumerable<Holiday> HolidaysIsExisted(int From, int To);
    }
}