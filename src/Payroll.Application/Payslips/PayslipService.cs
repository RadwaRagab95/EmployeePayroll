using Payroll.Application.Abstractions;
using Payroll.Application.Common;
using Payroll.Domain.Common;
using Payroll.Domain.Employees;
using Payroll.Domain.Payslips;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Payslips
{
    public sealed class PayslipService(
        IEmployeeRepository employees,
        PayslipCalculator calculator) : IPayslipService
    {
        public async Task<PayslipDto> GetAsync(
            Guid employeeId, string? month, CancellationToken cancellationToken)
        {
            if (!PayrollMonth.TryParse(month, out var payrollMonth))
            {
                throw new DomainValidationException(new Dictionary<string, string[]>
                {
                    ["month"] = ["Month is required in yyyy-MM format, for example 2026-03."]
                });
            }

            var employee = await employees.GetByIdAsync(employeeId, cancellationToken)
                ?? throw new NotFoundException(nameof(Employee), employeeId);

            return calculator.Calculate(employee, payrollMonth).ToDto();
        }
    }
}
