using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Domain.Payslips
{
    public sealed class SocialInsurance : IDeductionRule
    {
        private readonly decimal _rate;
        private readonly decimal? _maxInsurableSalary;

        public string Name => "Social insurance";

        public SocialInsurance(decimal rate, decimal? maxInsurableSalary = null)
        {
            if (rate is < 0 or > 1)
            {
                throw new ArgumentException("Insurance rate must be between 0 and 1.", nameof(rate));
            }

            if (maxInsurableSalary <= 0)
            {
                throw new ArgumentException("Maximum insurable salary must be greater than 0.", nameof(maxInsurableSalary));
            }

            _rate = rate;
            _maxInsurableSalary = maxInsurableSalary;
        }

        public decimal Calculate(PayrollInput input)
        {
            var insurableSalary = _maxInsurableSalary is { } cap
                ? Math.Min(input.BaseSalary, cap)
                : input.BaseSalary;

            return MoneyRounding.Round(insurableSalary * _rate);
        }
    }
}
