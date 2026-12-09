using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Domain.Payslips
{
    public sealed class ProgressiveIncomeTax : IDeductionRule
    {
        private readonly IReadOnlyList<TaxBracket> _brackets;

        public string Name => "Income tax";

        public ProgressiveIncomeTax(IEnumerable<TaxBracket> brackets)
        {
            _brackets = brackets.ToList();
            Validate(_brackets);
        }

        public decimal Calculate(PayrollInput input)
        {
            var tax = 0m;
            var lowerLimit = 0m;

            foreach (var bracket in _brackets)
            {
                if (input.Gross <= lowerLimit)
                {
                    break;
                }

                var upperLimit = bracket.UpTo ?? decimal.MaxValue;
                var amountInBracket = Math.Min(input.Gross, upperLimit) - lowerLimit;

                tax += amountInBracket * bracket.Rate;
                lowerLimit = upperLimit;
            }

            return MoneyRounding.Round(tax);
        }

        private static void Validate(IReadOnlyList<TaxBracket> brackets)
        {
            if (brackets.Count == 0)
            {
                throw new ArgumentException("At least one tax bracket is required.", nameof(brackets));
            }

            var previousLimit = 0m;

            for (var index = 0; index < brackets.Count; index++)
            {
                var bracket = brackets[index];
                var isLast = index == brackets.Count - 1;

                if (bracket.Rate is < 0 or > 1)
                {
                    throw new ArgumentException("Tax rate must be between 0 and 1.", nameof(brackets));
                }

                if (isLast && bracket.UpTo is not null)
                {
                    throw new ArgumentException("The last tax bracket must have no upper limit.", nameof(brackets));
                }

                if (!isLast && bracket.UpTo is null)
                {
                    throw new ArgumentException("Only the last tax bracket can have no upper limit.", nameof(brackets));
                }

                if (bracket.UpTo is { } limit)
                {
                    if (limit <= previousLimit)
                    {
                        throw new ArgumentException("Tax bracket limits must be strictly increasing.", nameof(brackets));
                    }

                    previousLimit = limit;
                }
            }
        }
    }
}
