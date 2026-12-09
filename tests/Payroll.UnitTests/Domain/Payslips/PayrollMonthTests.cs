using Payroll.Domain.Payslips;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.UnitTests.Domain.Payslips
{
    public class PayrollMonthTests
    {
        [Fact]
        public void TryParse_WithValidValue_ReturnsMonth()
        {
            var parsed = PayrollMonth.TryParse("2026-03", out var month);

            Assert.True(parsed);
            Assert.Equal(new PayrollMonth(2026, 3), month);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("abc")]
        [InlineData("2026-13")]
        [InlineData("03-2026")]
        public void TryParse_WithInvalidValue_ReturnsFalse(string? value)
        {
            Assert.False(PayrollMonth.TryParse(value, out _));
        }

        [Fact]
        public void LastDay_HandlesLeapYear()
        {
            Assert.Equal(new DateOnly(2028, 2, 29), new PayrollMonth(2028, 2).LastDay);
        }
    }
}
