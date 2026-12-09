using Payroll.Application.Common;
using Payroll.Application.Employees;
using Payroll.Domain.Employees;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Abstractions
{
    public interface IEmployeeRepository
    {
        Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        Task<bool> EmailExistsAsync(string email, Guid? excludedEmployeeId, CancellationToken cancellationToken);

        Task<PagedResult<Employee>> SearchAsync(EmployeeListQuery query, CancellationToken cancellationToken);

        Task AddAsync(Employee employee, CancellationToken cancellationToken);

        void Remove(Employee employee);
    }
}
