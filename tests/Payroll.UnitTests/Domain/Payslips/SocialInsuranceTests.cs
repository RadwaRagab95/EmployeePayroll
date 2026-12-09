using Payroll.Domain.Payslips;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.UnitTests.Domain.Payslips
{
    public class SocialInsuranceTests
    {
        private static decimal InsuranceOn(SocialInsurance insurance, decimal baseSalary) =>
            insurance.Calculate(new PayrollInput(baseSalary, baseSalary));

        [Fact]
        public void Calculate_BelowCap_UsesFullBaseSalary()
        {
            Assert.Equal(600m, InsuranceOn(new SocialInsurance(0.10m, 8_000m), 6_000m));
        }

        [Fact]
        public void Calculate_ExactlyOnCap_UsesCap()
        {
            Assert.Equal(800m, InsuranceOn(new SocialInsurance(0.10m, 8_000m), 8_000m));
        }

        [Fact]
        public void Calculate_AboveCap_IsLimitedByCap()
        {
            Assert.Equal(800m, InsuranceOn(new SocialInsurance(0.10m, 8_000m), 20_000m));
        }

        [Fact]
        public void Calculate_WithoutCap_AppliesRateToFullSalary()
        {
            Assert.Equal(2_000m, InsuranceOn(new SocialInsurance(0.10m), 20_000m));
        }

        [Fact]
        public void Calculate_RoundsHalfAwayFromZero()
        {
            // 1000.05 * 10% = 100.005 -> 100.01
            Assert.Equal(100.01m, InsuranceOn(new SocialInsurance(0.10m), 1_000.05m));
        }

        [Theory]
        [InlineData(-0.01)]
        [InlineData(1.01)]
        public void Constructor_WithRateOutsideZeroAndOne_Throws(double rate)
        {
            Assert.Throws<ArgumentException>(() => new SocialInsurance((decimal)rate));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void Constructor_WithNonPositiveCap_Throws(int cap)
        {
            Assert.Throws<ArgumentException>(() => new SocialInsurance(0.10m, cap));
        }
    }
}
