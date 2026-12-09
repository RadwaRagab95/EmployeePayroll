using Payroll.Domain.Common;
using Payroll.Domain.Employees;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Domain.Payslips
{
    public sealed class PayslipCalculator
    {
        private readonly IReadOnlyList<PayrollLine> _allowances;
        private readonly IReadOnlyList<IDeductionRule> _deductionRules;

        public PayslipCalculator(IEnumerable<PayrollLine> allowances, IEnumerable<IDeductionRule> deductionRules)
        {
            var allowanceList = allowances.ToList();

            if (allowanceList.Any(allowance => allowance.Amount < 0))
            {
                throw new ArgumentException("Allowances cannot be negative.", nameof(allowances));
            }

            _allowances = allowanceList
                .Select(allowance => new PayrollLine(allowance.Name, MoneyRounding.Round(allowance.Amount)))
                .ToList();
            _deductionRules = deductionRules.ToList();
        }

        public Payslip Calculate(Employee employee, PayrollMonth month)
        {
            EnsureEmployeeIsPayable(employee, month);

            var baseSalary = MoneyRounding.Round(employee.BaseMonthlySalary);
            var totalAllowances = _allowances.Sum(allowance => allowance.Amount);
            var grossSalary = baseSalary + totalAllowances;

            var input = new PayrollInput(baseSalary, grossSalary);
            var deductions = _deductionRules
                .Select(rule => new PayrollLine(rule.Name, rule.Calculate(input)))
                .ToList();

            var totalDeductions = deductions.Sum(deduction => deduction.Amount);
            var netSalary = grossSalary - totalDeductions;

            if (netSalary < 0)
            {
                throw new BusinessRuleException(
                    "Total deductions exceed the gross salary, so a payslip cannot be produced.");
            }

            return new Payslip(
                employee.Id,
                employee.FullName,
                month,
                baseSalary,
                _allowances,
                totalAllowances,
                grossSalary,
                deductions,
                totalDeductions,
                netSalary);
        }

        private static void EnsureEmployeeIsPayable(Employee employee, PayrollMonth month)
        {
            if (employee.Status != EmployeeStatus.Active)
            {
                throw new BusinessRuleException("Cannot generate a payslip for an inactive employee.");
            }

            if (month.LastDay < employee.HireDate)
            {
                throw new BusinessRuleException("The employee was not hired yet in the requested month.");
            }
        }
    }
}
