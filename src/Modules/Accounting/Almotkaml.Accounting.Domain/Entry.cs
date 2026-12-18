using Almotkaml.Accounting.Domain.Resources;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Domain
{
    public class Entry
    {
        internal Entry() { }

        public static Entry New(DateTime date, int number, string statement)
        {
            Check.MoreThanZero(number, nameof(number));
            Check.IsValidDate(date, nameof(date));

            return new Entry()
            {
                Date = date,
                Number = number,
                Type = EntryType.Manual,
                IsDeported = false,
                Statement = statement,
            };
        }

        public static Entry NewClosingEntry(IList<AccountingManual> revenues, IList<AccountingManual> expenses, int year, int number, ISettings settings)
        {
            Check.MoreThanZero(number, nameof(number));

            if (year < 1900 || year > 3000)
                throw new ArgumentOutOfRangeException(nameof(year));

            if (!revenues.Any() && !expenses.Any())
                return null;

            var dateFrom = new DateTime(year, 1, 1);
            var dateTo = new DateTime(year, 12, 31);

            var entry = new Entry()
            {
                Type = EntryType.Close,
                Date = new DateTime(year, 12, 31),
                IsDeported = true,
                Number = number,
                Statement = Phrases.ClosingEntryStatement + " " + year,
            };

            foreach (var accountingManual in revenues)
            {
                var credit = accountingManual.GetTotalCredit(dateFrom, dateTo)
                    - accountingManual.GetTotalDebt(dateFrom, dateTo);
                decimal debt = 0;

                if (credit < 0)
                {
                    debt = Math.Abs(credit);
                    credit = 0;
                }

                if (credit == 0 && debt == 0)
                    continue;

                entry.EntryDetails.Add(new EntryDetail()
                {
                    AccountingManual = accountingManual,
                    AccountingManualId = accountingManual.AccountingManualId,
                    Credit = credit,
                    Debt = debt,
                    Entry = entry,
                });

                entry.EntryDetails.Add(new EntryDetail()
                {
                    AccountingManualId = settings.EarnsAndLosses,
                    Credit = debt,
                    Debt = credit,
                    Entry = entry,
                });
            }

            foreach (var accountingManual in expenses)
            {
                var debt = accountingManual.GetTotalDebt(dateFrom, dateTo)
                    - accountingManual.GetTotalCredit(dateFrom, dateTo);

                decimal credit = 0;

                if (debt < 0)
                {
                    credit = Math.Abs(debt);
                    debt = 0;
                }

                if (debt == 0 && credit == 0)
                    continue;

                entry.EntryDetails.Add(new EntryDetail()
                {
                    AccountingManual = accountingManual,
                    AccountingManualId = accountingManual.AccountingManualId,
                    Credit = credit,
                    Debt = debt,
                    Entry = entry,
                });

                entry.EntryDetails.Add(new EntryDetail()
                {
                    AccountingManualId = settings.EarnsAndLosses,
                    Credit = debt,
                    Debt = credit,
                    Entry = entry,
                });
            }

            return entry.EntryDetails.Any() ? entry : null;
        }

        public static Entry NewDeportEntry(AccountingManual earnsAndLosses, AccountingManual pastYearsEarnsAndLosses,
            int year, int number)
        {
            Check.NotNull(earnsAndLosses, nameof(earnsAndLosses));
            Check.NotNull(pastYearsEarnsAndLosses, nameof(pastYearsEarnsAndLosses));

            Check.MoreThanZero(number, nameof(number));

            if (year < 1900 || year > 3000)
                throw new ArgumentOutOfRangeException(nameof(year));

            var dateFrom = new DateTime(year, 1, 1);
            var dateTo = new DateTime(year, 12, 31);

            var entry = new Entry()
            {
                Type = EntryType.Deport,
                Date = new DateTime(year + 1, 1, 1),
                IsDeported = true,
                Number = number,
                Statement = Phrases.DeportEntryStatement + " " + year,
            };

            var credit = earnsAndLosses.GetTotalCredit(dateFrom, dateTo)
                            - earnsAndLosses.GetTotalDebt(dateFrom, dateTo);
            decimal debt = 0;

            if (debt < 0)
            {
                credit = Math.Abs(debt);
                debt = 0;
            }

            if (debt == 0 && credit == 0)
                return null;

            entry.EntryDetails.Add(new EntryDetail()
            {
                Entry = entry,
                AccountingManual = earnsAndLosses,
                AccountingManualId = earnsAndLosses.AccountingManualId,
                Credit = debt,
                Debt = credit,
            });

            entry.EntryDetails.Add(new EntryDetail()
            {
                Entry = entry,
                AccountingManual = pastYearsEarnsAndLosses,
                AccountingManualId = pastYearsEarnsAndLosses.AccountingManualId,
                Credit = credit,
                Debt = debt,
            });

            return entry;
        }

        // ReSharper disable once UnusedAutoPropertyAccessor.Local
        public long EntryId { get; private set; }
        public DateTime Date { get; internal set; }
        public EntryType Type { get; internal set; }
        public int Number { get; internal set; }
        public bool IsDeported { get; internal set; }
        public string Statement { get; internal set; }
        public ICollection<EntryDetail> EntryDetails { get; set; } = new HashSet<EntryDetail>();
        public ICollection<EntryImage> EntryImages { get; } = new HashSet<EntryImage>();
        public string GetNumber() => Date.Month + "-" + Number;

        public void Modify(string statement)
        {
            if (IsDeported)
                throw new Exception("Cannot modify deported entry");

            Statement = statement;
        }

        public bool TryDeport()
        {
            if (IsDeported)
                return false;

            var sumDebt = EntryDetails.Sum(d => d.Debt);

            var sumCredit = EntryDetails.Sum(d => d.Credit);

            if (sumCredit != sumDebt)
                throw new Exception("sumCredit != sumDebt");

            IsDeported = true;

            return true;
        }

        public bool TryReDeport()
        {
            if (!IsDeported)
                return false;

            var sumDebt = EntryDetails.Sum(d => d.Debt);

            var sumCredit = EntryDetails.Sum(d => d.Credit);

            if (sumCredit != sumDebt)
                throw new Exception("sumCredit != sumDebt");

            IsDeported = false;

            return true;
        }
    }
}