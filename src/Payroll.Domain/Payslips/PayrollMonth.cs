using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Payroll.Domain.Payslips
{
    public readonly record struct PayrollMonth
    {
        public int Year { get; }
        public int Month { get; }

        public PayrollMonth(int year, int month)
        {
            if (year is < 1 or > 9999)
            {
                throw new ArgumentOutOfRangeException(nameof(year));
            }

            if (month is < 1 or > 12)
            {
                throw new ArgumentOutOfRangeException(nameof(month));
            }

            Year = year;
            Month = month;
        }

        public DateOnly FirstDay => new(Year, Month, 1);

        public DateOnly LastDay => FirstDay.AddMonths(1).AddDays(-1);

        public static bool TryParse(string? value, out PayrollMonth month)
        {
            if (DateTime.TryParseExact(value, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                month = new PayrollMonth(date.Year, date.Month);
                return true;
            }

            month = default;
            return false;
        }

        public override string ToString() => $"{Year:D4}-{Month:D2}";
    }
}
