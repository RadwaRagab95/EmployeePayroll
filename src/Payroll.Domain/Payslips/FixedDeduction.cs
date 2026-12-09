using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Domain.Payslips
{
    public sealed class FixedDeduction : IDeductionRule
    {
        private readonly decimal _amount;

        public string Name { get; }

        public FixedDeduction(string name, decimal amount)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Deduction name is required.", nameof(name));
            }

            if (amount < 0)
            {
                throw new ArgumentException("Deduction amount cannot be negative.", nameof(amount));
            }

            Name = name.Trim();
            _amount = MoneyRounding.Round(amount);
        }

        public decimal Calculate(PayrollInput input) => _amount;
    }
}
