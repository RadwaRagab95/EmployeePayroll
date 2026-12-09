using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Payslips
{
    public sealed record PayrollLineDto(string Name, decimal Amount);

    public sealed record PayslipDto(
        Guid EmployeeId,
        string EmployeeName,
        string Month,
        decimal BaseSalary,
        IReadOnlyList<PayrollLineDto> Allowances,
        decimal TotalAllowances,
        decimal GrossSalary,
        IReadOnlyList<PayrollLineDto> Deductions,
        decimal TotalDeductions,
        decimal NetSalary);
}
