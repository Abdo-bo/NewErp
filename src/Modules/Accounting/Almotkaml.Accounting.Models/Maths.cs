namespace Almotkaml.Accounting.Models
{
    public static class Maths
    {
        public static int GetFraction(this decimal number)
        {
            var stringNumber = number.ToString();
            var regex = new System.Text.RegularExpressions.Regex("(?<=[\\.])[0-9]+");
            if (regex.IsMatch(stringNumber))
            {
                int value;
                int.TryParse(regex.Match(stringNumber).Value, out value);
                return value;
            }

            return 0;
        }
    }
}