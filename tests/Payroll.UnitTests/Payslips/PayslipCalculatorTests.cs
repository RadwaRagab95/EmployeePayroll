using Payroll.Domain.Common;
using Payroll.Domain.Employees;
using Payroll.Domain.Payslips;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.UnitTests.Payslips
{
    public class PayslipCalculatorTests
    {
        private static readonly DateOnly Today = new(2026, 12, 1);
        private static readonly PayrollMonth March = new(2026, 3);

        private static Employee CreateEmployee(
            decimal salary = 10_000m,
            EmployeeStatus status = EmployeeStatus.Active,
            DateOnly? hireDate = null) =>
            Employee.Create(
                "Radwa Ahmed", "radwa@example.com", "Developer", "IT",
                hireDate ?? new DateOnly(2024, 1, 1), salary, status, Today);

        private static PayslipCalculator CreateCalculator(
            IEnumerable<PayrollLine>? allowances = null,
            IEnumerable<IDeductionRule>? extraRules = null)
        {
            var rules = new List<IDeductionRule>
        {
            new ProgressiveIncomeTax(
            [
                new TaxBracket(5_000m, 0m),
                new TaxBracket(15_000m, 0.10m),
                new TaxBracket(null, 0.20m)
            ]),
            new SocialInsurance(0.10m, 8_000m)
        };

            if (extraRules is not null)
            {
                rules.AddRange(extraRules);
            }

            return new PayslipCalculator(allowances ?? Array.Empty<PayrollLine>(), rules);
        }

        private static decimal DeductionOf(Payslip payslip, string name) =>
            payslip.Deductions.Single(deduction => deduction.Name == name).Amount;

        [Fact]
        public void Calculate_WithAllowancesAndDeductions_ReturnsExpectedPayslip()
        {
            var calculator = CreateCalculator(
                allowances: [new PayrollLine("Transport", 500m), new PayrollLine("Housing", 1_500m)],
                extraRules: [new FixedDeduction("Union fee", 50m)]);

            var payslip = calculator.Calculate(CreateEmployee(salary: 10_000m), March);

            Assert.Equal(10_000m, payslip.BaseSalary);
            Assert.Equal(2_000m, payslip.TotalAllowances);
            Assert.Equal(12_000m, payslip.GrossSalary);
            Assert.Equal(700m, DeductionOf(payslip, "Income tax"));
            Assert.Equal(800m, DeductionOf(payslip, "Social insurance"));
            Assert.Equal(50m, DeductionOf(payslip, "Union fee"));
            Assert.Equal(1_550m, payslip.TotalDeductions);
            Assert.Equal(10_450m, payslip.NetSalary);
        }

        [Fact]
        public void Calculate_WithZeroAllowances_GrossEqualsBaseSalary()
        {
            var payslip = CreateCalculator().Calculate(CreateEmployee(salary: 10_000m), March);

            Assert.Empty(payslip.Allowances);
            Assert.Equal(0m, payslip.TotalAllowances);
            Assert.Equal(10_000m, payslip.GrossSalary);
            Assert.Equal(8_700m, payslip.NetSalary);
        }

        [Fact]
        public void Calculate_WhenSalaryIsExactlyOnTaxBracketBoundary_PaysNoTaxOnTheBoundary()
        {
            var payslip = CreateCalculator().Calculate(CreateEmployee(salary: 5_000m), March);

            Assert.Equal(0m, DeductionOf(payslip, "Income tax"));
            Assert.Equal(500m, DeductionOf(payslip, "Social insurance"));
            Assert.Equal(4_500m, payslip.NetSalary);
        }

        [Fact]
        public void Calculate_RoundsEachDeductionAndKeepsPayslipConsistent()
        {
            var payslip = CreateCalculator().Calculate(CreateEmployee(salary: 5_000.05m), March);

            Assert.Equal(0.01m, DeductionOf(payslip, "Income tax"));
            Assert.Equal(500.01m, DeductionOf(payslip, "Social insurance"));
            Assert.Equal(payslip.GrossSalary - payslip.TotalDeductions, payslip.NetSalary);
            Assert.Equal(4_500.03m, payslip.NetSalary);
        }

        [Fact]
        public void Calculate_ForInactiveEmployee_Throws()
        {
            var inactive = CreateEmployee(status: EmployeeStatus.Inactive);

            Assert.Throws<BusinessRuleException>(() => CreateCalculator().Calculate(inactive, March));
        }

        [Fact]
        public void Calculate_ForMonthBeforeHireDate_Throws()
        {
            var employee = CreateEmployee(hireDate: new DateOnly(2026, 4, 10));

            Assert.Throws<BusinessRuleException>(() => CreateCalculator().Calculate(employee, March));
        }

        [Fact]
        public void Calculate_ForHireMonth_PaysFullMonthWithoutProration()
        {
            var employee = CreateEmployee(hireDate: new DateOnly(2026, 3, 20));

            var payslip = CreateCalculator().Calculate(employee, March);

            Assert.Equal(10_000m, payslip.GrossSalary);
        }

        [Fact]
        public void Calculate_WhenDeductionsExceedGross_Throws()
        {
            var calculator = CreateCalculator(extraRules: [new FixedDeduction("Penalty", 500m)]);

            Assert.Throws<BusinessRuleException>(() => calculator.Calculate(CreateEmployee(salary: 100m), March));
        }

        [Fact]
        public void Constructor_WithNegativeAllowance_Throws()
        {
            Assert.Throws<ArgumentException>(() =>
                new PayslipCalculator([new PayrollLine("Transport", -1m)], []));
        }
    }
}
