using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class HolidayRepository : Repository<Holiday>, IHolidayRepository
    {
        private HrDbContext Context { get; }

        internal HolidayRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }

        public bool NameIsExisted(string name) => Context.Holidays
            .Any(e => e.Name == name);

        public bool NameIsExisted(string name, int idToExcept) => Context.Holidays
            .Any(e => e.Name == name && e.HolidayId != idToExcept);

        //public int HolidayCount(DateTime dateFrom, DateTime dateTo)
        //{
        //    var count = 0;
        //    var holidays = Context.Holidays;
        //    foreach (var holiday in holidays)
        //    {
        //        var holidayStart = new DateTime(DateTime.Now.Year, holiday.MonthFrom, holiday.DayFrom);
        //        var holidayEnd = new DateTime(DateTime.Now.Year, holiday.MonthTo, holiday.DayTo);

        //        for (var i = dateFrom; i <= dateTo;)
        //        {
        //            if (holidayStart <= holidayEnd 
        //                && holidayStart == i 
        //                && !(i.DayOfWeek == DayOfWeek.Friday
        //                || i.DayOfWeek == DayOfWeek.Saturday))
        //            {
        //                holidayStart = holidayStart.AddDays(1);
        //                count += 1;
        //            }
        //            i = i.AddDays(1);
        //        }
        //    }
        //    return count;
        //}

        public int HolidayCountWithOutWeeklyHoliday(DateTime dateFrom, DateTime dateTo)
        {
            var count = 0;
            var holidays = Context.Holidays;
            foreach (var holiday in holidays)
            {
                var holidayStart = new DateTime(DateTime.Now.Year, holiday.MonthFrom, holiday.DayFrom);
                var holidayEnd = new DateTime(DateTime.Now.Year, holiday.MonthTo, holiday.DayTo);

                for (var i = dateFrom; i <= dateTo;)
                {
                    if (holidayStart <= holidayEnd && holidayStart == i) 
                    {
                        holidayStart = holidayStart.AddDays(1);
                        count += 1;
                    }
                    i = i.AddDays(1);
                }
            }
            return count;
        }
        public int HolidayCountWithOutWeeklyHoliday2(DateTime dateFrom, DateTime dateTo)
        {
            var count = 0;
            var holidays = Context.Holidays;
            foreach (var holiday in holidays)
            {
                var holidayStart = new DateTime(DateTime.Now.Year, holiday.MonthFrom, holiday.DayFrom);
                var holidayEnd = new DateTime(DateTime.Now.Year, holiday.MonthTo, holiday.DayTo);
                if (holidayStart < dateFrom)
                { 
                    holidayStart = dateFrom;
                }
                for (var i = dateFrom; i <= dateTo;)
                {
                    if (holidayStart <= holidayEnd && holidayStart == i)
                    {
                        holidayStart = holidayStart.AddDays(1);
                        count += 1;
                    }
                    i = i.AddDays(1);
                }
            }
            return count;
        }
        public int HolidayCount(DateTime dateFrom, DateTime dateTo, ISettings settings)
        {
            var count = 0;
            var holidays = Context.Holidays;
            foreach (var holiday in holidays)
            {
                var holidayStart = new DateTime(DateTime.Now.Year, holiday.MonthFrom, holiday.DayFrom);
                var holidayEnd = new DateTime(DateTime.Now.Year, holiday.MonthTo, holiday.DayTo);

                for (var i = dateFrom; i <= dateTo;)
                {
                    switch (dateFrom.DayOfWeek)
                    {
                        case DayOfWeek.Friday:
                            if (holidayStart <= holidayEnd && holidayStart == i
                                   && !settings.Friday)
                            {
                                holidayStart = holidayStart.AddDays(1);
                                count += 1;
                            }
                            i = i.AddDays(1);
                            break;                       

                        case DayOfWeek.Saturday:
                            if (holidayStart <= holidayEnd && holidayStart == i
                                    && !settings.Saturday)
                            {
                                holidayStart = holidayStart.AddDays(1);
                                count += 1;
                            }
                            i = i.AddDays(1);
                            break;

                        case DayOfWeek.Sunday:
                            if (holidayStart <= holidayEnd && holidayStart == i
                                   && !settings.Sunday)
                            {
                                holidayStart = holidayStart.AddDays(1);
                                count += 1;
                            }
                            i = i.AddDays(1);
                            break;

                        case DayOfWeek.Monday:
                            if (holidayStart <= holidayEnd && holidayStart == i
                                    && !settings.Monday)
                            {
                                holidayStart = holidayStart.AddDays(1);
                                count += 1;
                            }
                            i = i.AddDays(1);
                            break;

                        case DayOfWeek.Thursday:
                            if (holidayStart <= holidayEnd && holidayStart == i
                                   && !settings.Thursday)
                            {
                                holidayStart = holidayStart.AddDays(1);
                                count += 1;
                            }
                            i = i.AddDays(1);
                            break;                                                

                        case DayOfWeek.Wednesday:
                            if (holidayStart <= holidayEnd && holidayStart == i
                                   && !settings.Wednesday)
                            {
                                holidayStart = holidayStart.AddDays(1);
                                count += 1;
                            }
                            i = i.AddDays(1);
                            break;

                        case DayOfWeek.Tuesday:
                            if (holidayStart <= holidayEnd && holidayStart == i
                                    && !settings.Tuesday)
                            {
                                holidayStart = holidayStart.AddDays(1);
                                count += 1;
                            }
                            i = i.AddDays(1);
                            break;
                     
                    }
                   
                }
            }
            return count;
        }


        public IEnumerable<Holiday > HolidaysIsExisted(int From, int To)
              => Context.Holidays 
              .Where(v => v.Name  != null);

    }
}