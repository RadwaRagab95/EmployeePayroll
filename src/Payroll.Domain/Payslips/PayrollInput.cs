using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Domain.Payslips
{
    public sealed record PayrollInput(decimal BaseSalary, decimal Gross);
}
