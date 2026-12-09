using Payroll.Application.Abstractions;
using Payroll.Application.Common;
using Payroll.Domain.Employees;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Employees
{
    public sealed class EmployeeService(
        IEmployeeRepository employees,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider) : IEmployeeService
    {
        public async Task<PagedResult<EmployeeDto>> ListAsync(
            EmployeeListQuery query, CancellationToken cancellationToken)
        {
            var page = await employees.SearchAsync(query.Normalize(), cancellationToken);
            return page.Map(employee => employee.ToDto());
        }

        public async Task<EmployeeDto> GetAsync(Guid id, CancellationToken cancellationToken)
        {
            var employee = await FindAsync(id, cancellationToken);
            return employee.ToDto();
        }

        public async Task<EmployeeDto> CreateAsync(EmployeeRequest request, CancellationToken cancellationToken)
        {
            var employee = Employee.Create(
                request.FullName,
                request.Email,
                request.JobTitle,
                request.Department,
                request.HireDate,
                request.BaseMonthlySalary,
                request.Status,
                Today());

            await EnsureEmailIsUniqueAsync(employee.Email, null, cancellationToken);

            await employees.AddAsync(employee, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return employee.ToDto();
        }

        public async Task<EmployeeDto> UpdateAsync(
            Guid id, EmployeeRequest request, CancellationToken cancellationToken)
        {
            var employee = await FindAsync(id, cancellationToken);

            employee.Update(
                request.FullName,
                request.Email,
                request.JobTitle,
                request.Department,
                request.HireDate,
                request.BaseMonthlySalary,
                request.Status,
                Today());

            await EnsureEmailIsUniqueAsync(employee.Email, employee.Id, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return employee.ToDto();
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var employee = await FindAsync(id, cancellationToken);

            employees.Remove(employee);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private async Task<Employee> FindAsync(Guid id, CancellationToken cancellationToken) =>
            await employees.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), id);

        private async Task EnsureEmailIsUniqueAsync(
            string email, Guid? excludedEmployeeId, CancellationToken cancellationToken)
        {
            if (await employees.EmailExistsAsync(email, excludedEmployeeId, cancellationToken))
            {
                throw new ConflictException("An employee with this email already exists.");
            }
        }

        private DateOnly Today() => DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
    }
}
