using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Payslips
{
    public interface IPayslipService
    {
        Task<PayslipDto> GetAsync(Guid employeeId, string? month, CancellationToken cancellationToken);
    }
}
