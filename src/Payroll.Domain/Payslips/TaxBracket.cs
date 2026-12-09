using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Domain.Payslips
{
    /// <param name="UpTo">Upper limit of the bracket; null means no upper limit.</param>
    /// <param name="Rate">Tax rate as a fraction, e.g. 0.10 for 10%.</param>
    public sealed record TaxBracket(decimal? UpTo, decimal Rate);
}
