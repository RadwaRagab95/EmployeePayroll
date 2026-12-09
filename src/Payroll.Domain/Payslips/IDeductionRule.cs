using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Domain.Payslips
{
    public interface IDeductionRule
    {
        string Name { get; }

        decimal Calculate(PayrollInput input);
    }
}
