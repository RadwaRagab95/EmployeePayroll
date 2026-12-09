using Payroll.Domain.Payslips;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Payslips
{
    public static class PayslipMappings
    {
        public static PayslipDto ToDto(this Payslip payslip) => new(
            payslip.EmployeeId,
            payslip.EmployeeName,
            payslip.Month.ToString(),
            payslip.BaseSalary,
            payslip.Allowances.Select(ToDto).ToList(),
            payslip.TotalAllowances,
            payslip.GrossSalary,
            payslip.Deductions.Select(ToDto).ToList(),
            payslip.TotalDeductions,
            payslip.NetSalary);

        private static PayrollLineDto ToDto(PayrollLine line) => new(line.Name, line.Amount);
    }
}
