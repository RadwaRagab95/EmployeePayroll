using Payroll.Domain.Payslips;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Settings
{
    public static class PayslipCalculatorFactory
    {
        public static PayslipCalculator Create(PayrollSettings settings)
        {
            var allowances = settings.Allowances
                .Select(allowance => new PayrollLine(allowance.Name, allowance.Amount));

            var rules = new List<IDeductionRule>
        {
            new ProgressiveIncomeTax(
                settings.TaxBrackets.Select(bracket => new TaxBracket(bracket.UpTo, bracket.Rate))),
            new SocialInsurance(settings.SocialInsurance.Rate, settings.SocialInsurance.MaxInsurableSalary)
        };

            rules.AddRange(settings.OtherDeductions
                .Select(deduction => new FixedDeduction(deduction.Name, deduction.Amount)));

            return new PayslipCalculator(allowances, rules);
        }
    }
}
