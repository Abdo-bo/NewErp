namespace Almotkaml.Accounting.Models
{
    public struct EntryNumberResult
    {
        public EntryNumberResult(string number)
        {
            if (number == null)
            {
                Month = null;
                Number = null;
                IsValid = true;
                return;
            }

            if (number.Contains("-"))
            {
                var value = number.Split('-');
                Month = ToNumber(value[0]);
                Number = ToNumber(value[1]);
                IsValid = false;
                return;
            }

            Number = ToNumber(number);
            Month = null;
            IsValid = Number.HasValue;
        }
        public int? Month { get; }
        public int? Number { get; }
        public bool IsValid { get; }
        private static int? ToNumber(string value)
        {
            int number;

            if (int.TryParse(value, out number))
                return number;

            return null;
        }
    }
}