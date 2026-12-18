using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Models
{
    public class MonthValidator : ICollection<int>
    {
        public MonthValidator(IEnumerable<int> months)
        {
            _months = months as IList<int> ?? months.ToList();
        }

        private readonly IList<int> _months;


        public IEnumerator<int> GetEnumerator() => _months.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => _months.GetEnumerator();

        public bool TryAdd(int monthFrom, int monthTo)
        {
            if (monthTo > 12 || monthTo < monthFrom)
                return false;

            if (_months.Any(m => m > monthFrom))
                return false;

            var firstOrDefault = _months.OrderByDescending(m => m).FirstOrDefault();

            if (monthFrom != firstOrDefault + 1)
                return false;

            while (monthFrom <= monthTo)
            {
                _months.Add(monthFrom);
                monthFrom++;
            }

            return true;
        }

        public void Add(int item) => _months.Add(item);

        public void Clear() => _months.Clear();

        public bool Contains(int item) => _months.Contains(item);

        public void CopyTo(int[] array, int arrayIndex) => _months.CopyTo(array, arrayIndex);

        public bool Remove(int item) => _months.Remove(item);

        public int Count => _months.Count;
        public bool IsReadOnly => _months.IsReadOnly;
    }
}