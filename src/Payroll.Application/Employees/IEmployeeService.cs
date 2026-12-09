using Payroll.Application.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Employees
{
    public interface IEmployeeService
    {
        Task<PagedResult<EmployeeDto>> ListAsync(EmployeeListQuery query, CancellationToken cancellationToken);

        Task<EmployeeDto> GetAsync(Guid id, CancellationToken cancellationToken);

        Task<EmployeeDto> CreateAsync(EmployeeRequest request, CancellationToken cancellationToken);

        Task<EmployeeDto> UpdateAsync(Guid id, EmployeeRequest request, CancellationToken cancellationToken);

        Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
