using Payroll.Application.Common;
using Payroll.Application.Payslips;
using Payroll.Application.Settings;
using Payroll.Domain.Common;
using Payroll.Domain.Employees;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.UnitTests.Fakes
{
    public class PayslipServiceTests
    {
        private static readonly DateOnly Today = new(2026, 12, 1);

        private readonly InMemoryEmployeeRepository _repository = new();
        private readonly PayslipService _service;

        public PayslipServiceTests()
        {
            var calculator = PayslipCalculatorFactory.Create(TestPayrollSettings.Create());
            _service = new PayslipService(_repository, calculator);
        }

        private Employee Seed(EmployeeStatus status = EmployeeStatus.Active)
        {
            var employee = Employee.Create(
                "Radwa Ahmed", "radwa@example.com", "Developer", "IT",
                new DateOnly(2024, 1, 1), 10_000m, status, Today);
            _repository.Employees.Add(employee);
            return employee;
        }

        [Fact]
        public async Task Get_ForActiveEmployee_ReturnsPayslipBuiltFromConfiguration()
        {
            var employee = Seed();

            var payslip = await _service.GetAsync(employee.Id, "2026-03", CancellationToken.None);

            Assert.Equal("2026-03", payslip.Month);
            Assert.Equal(2, payslip.Allowances.Count);
            Assert.Equal(12_000m, payslip.GrossSalary);
            Assert.Equal(1_500m, payslip.TotalDeductions);
            Assert.Equal(10_500m, payslip.NetSalary);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("2026-13")]
        [InlineData("March")]
        public async Task Get_WithInvalidMonth_ThrowsValidation(string? month)
        {
            var employee = Seed();

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                _service.GetAsync(employee.Id, month, CancellationToken.None));

            Assert.Contains("month", exception.Errors.Keys);
        }

        [Fact]
        public async Task Get_UnknownEmployee_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFoundException>(() =>
                _service.GetAsync(Guid.NewGuid(), "2026-03", CancellationToken.None));
        }

        [Fact]
        public async Task Get_ForInactiveEmployee_ThrowsBusinessRule()
        {
            var employee = Seed(EmployeeStatus.Inactive);

            await Assert.ThrowsAsync<BusinessRuleException>(() =>
                _service.GetAsync(employee.Id, "2026-03", CancellationToken.None));
        }
    }
}
