using System;

namespace Almotkaml.Accounting.Repository.Dtos
{
    public class AuthorizationSearchDto
    {
        public int AuthorizationId { get; set; }
        public int AccountingManualId { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime BeginOfMonthFrom => new DateTime(DateFrom.Year, DateFrom.Month, 1);
        public DateTime DateTo { get; set; }

        public AuthorizationSearchDto GetForFirstPeriodBalance
        {
            get
            {
                var dateFrom = new DateTime(DateFrom.Year, 1, 1);
                var dateTo = DateFrom.AddDays(-1);

                if (dateTo < dateFrom)
                {
                    dateTo = DateTime.MinValue;
                    dateFrom = DateTime.MinValue;
                }

                return new AuthorizationSearchDto()
                {
                    DateTo = dateTo,
                    DateFrom = dateFrom,
                    AccountingManualId = AccountingManualId,
                    AuthorizationId = AuthorizationId,
                };
            }
        }
    }
}