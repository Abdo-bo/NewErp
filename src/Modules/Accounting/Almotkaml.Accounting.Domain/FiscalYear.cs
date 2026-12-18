using System;

namespace Almotkaml.Accounting.Domain
{
    public class FiscalYear
    {
        public FiscalYear(int year)
        {
            if (year < 1900 || year > 3000)
                throw new ArgumentOutOfRangeException(nameof(year));

            Year = year;
        }

        private FiscalYear()
        {

        }

        public int FiscalYearId { get; private set; }
        public int Year { get; private set; }
        public bool IsClosed { get; private set; }

        public void Close() => IsClosed = true;
        public void Open() => IsClosed = false;
    }
}