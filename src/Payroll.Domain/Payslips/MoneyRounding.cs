using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Domain
{
    public static class MoneyRounding
    {
        public const int Decimals = 2;

        public static decimal Round(decimal amount) =>
            Math.Round(amount, Decimals, MidpointRounding.AwayFromZero);
    }
}
