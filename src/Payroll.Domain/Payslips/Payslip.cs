using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Domain.Payslips
{
    public sealed record Payslip(
      Guid EmployeeId,
      string EmployeeName,
      PayrollMonth Month,
      decimal BaseSalary,
      IReadOnlyList<PayrollLine> Allowances,
      decimal TotalAllowances,
      decimal GrossSalary,
      IReadOnlyList<PayrollLine> Deductions,
      decimal TotalDeductions,
      decimal NetSalary);
}
