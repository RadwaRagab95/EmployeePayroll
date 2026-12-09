using Payroll.Domain.Payslips;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.UnitTests.Domain.Payslips
{

    public class ProgressiveIncomeTaxTests
    {
        // 0% up to 5,000 | 10% from 5,000 to 15,000 | 20% above 15,000
        private static ProgressiveIncomeTax CreateTax() => new(
        [
            new TaxBracket(5_000m, 0m),
            new TaxBracket(15_000m, 0.10m),
            new TaxBracket(null, 0.20m)
        ]);

        private static decimal TaxOn(decimal gross) =>
            CreateTax().Calculate(new PayrollInput(gross, gross));

        [Theory]
        [InlineData(4_000, 0)]
        [InlineData(5_000, 0)]        // exactly on the first boundary
        [InlineData(10_000, 500)]
        [InlineData(15_000, 1_000)]   // exactly on the second boundary
        [InlineData(20_000, 2_000)]
        public void Calculate_AppliesEachRateOnlyToItsOwnBracket(decimal gross, decimal expectedTax)
        {
            Assert.Equal(expectedTax, TaxOn(gross));
        }

        [Fact]
        public void Calculate_RoundsHalfAwayFromZero()
        {
            // 0.05 * 10% = 0.005 -> 0.01 (banker's rounding would give 0.00)
            Assert.Equal(0.01m, TaxOn(5_000.05m));
        }

        [Fact]
        public void Constructor_WithNoBrackets_Throws()
        {
            Assert.Throws<ArgumentException>(() => new ProgressiveIncomeTax([]));
        }

        [Fact]
        public void Constructor_WithLimitsNotIncreasing_Throws()
        {
            Assert.Throws<ArgumentException>(() => new ProgressiveIncomeTax(
            [
                new TaxBracket(10_000m, 0.1m),
            new TaxBracket(5_000m, 0.2m),
            new TaxBracket(null, 0.3m)
            ]));
        }

        [Fact]
        public void Constructor_WhenLastBracketHasLimit_Throws()
        {
            Assert.Throws<ArgumentException>(() => new ProgressiveIncomeTax(
            [
                new TaxBracket(5_000m, 0m),
            new TaxBracket(10_000m, 0.1m)
            ]));
        }

        [Fact]
        public void Constructor_WhenMiddleBracketHasNoLimit_Throws()
        {
            Assert.Throws<ArgumentException>(() => new ProgressiveIncomeTax(
            [
                new TaxBracket(null, 0m),
            new TaxBracket(null, 0.1m)
            ]));
        }

        [Fact]
        public void Constructor_WithRateAboveOne_Throws()
        {
            Assert.Throws<ArgumentException>(() => new ProgressiveIncomeTax(
            [
                new TaxBracket(null, 1.5m)
            ]));
        }
    }
}
