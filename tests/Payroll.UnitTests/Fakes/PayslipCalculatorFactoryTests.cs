using Payroll.Application.Settings;
using Payroll.Domain.Employees;
using Payroll.Domain.Payslips;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.UnitTests.Fakes
{
    public class PayslipCalculatorFactoryTests
    {
        private static readonly PayrollMonth March = new(2026, 3);

        private static Employee CreateEmployee() =>
            Employee.Create(
                "Radwa Ahmed", "radwa@example.com", "Developer", "IT",
                new DateOnly(2024, 1, 1), 10_000m, EmployeeStatus.Active, new DateOnly(2026, 12, 1));

        [Fact]
        public void Create_IncludesConfiguredExtraDeductions()
        {
            var settings = TestPayrollSettings.Create();
            settings.OtherDeductions.Add(new NamedAmountSetting { Name = "Union fee", Amount = 50m });

            var payslip = PayslipCalculatorFactory.Create(settings).Calculate(CreateEmployee(), March);

            Assert.Contains(payslip.Deductions, deduction => deduction.Name == "Union fee" && deduction.Amount == 50m);
            Assert.Equal(10_450m, payslip.NetSalary);
        }

        [Fact]
        public void Create_ChangingConfigurationChangesResult_WithoutTouchingCode()
        {
            var settings = TestPayrollSettings.Create();
            settings.SocialInsurance.MaxInsurableSalary = null;

            var payslip = PayslipCalculatorFactory.Create(settings).Calculate(CreateEmployee(), March);

            Assert.Equal(1_000m, payslip.Deductions.Single(d => d.Name == "Social insurance").Amount);
        }

        [Fact]
        public void Create_WithoutTaxBrackets_FailsFast()
        {
            var settings = TestPayrollSettings.Create();
            settings.TaxBrackets.Clear();

            Assert.Throws<ArgumentException>(() => PayslipCalculatorFactory.Create(settings));
        }
    }
}
