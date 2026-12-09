using Microsoft.EntityFrameworkCore;
using Payroll.Application.Abstractions;
using Payroll.Application.Common;
using Payroll.Application.Employees;
using Payroll.Domain.Employees;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Infrastructure.Persistence
{
    public sealed class EmployeeRepository(PayrollDbContext context) : IEmployeeRepository
    {
        public Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            context.Employees.FirstOrDefaultAsync(employee => employee.Id == id, cancellationToken);

        public Task<bool> EmailExistsAsync(string email, Guid? excludedEmployeeId, CancellationToken cancellationToken) =>
            context.Employees
                .AsNoTracking()
                .AnyAsync(employee => employee.Email == email && employee.Id != excludedEmployeeId, cancellationToken);

        public async Task<PagedResult<Employee>> SearchAsync(EmployeeListQuery query, CancellationToken cancellationToken)
        {
            var employees = context.Employees.AsNoTracking();

            if (query.Search is not null)
            {
                employees = employees.Where(employee =>
                    employee.FullName.Contains(query.Search) || employee.Email.Contains(query.Search));
            }

            if (query.Department is not null)
            {
                employees = employees.Where(employee => employee.Department == query.Department);
            }

            var totalCount = await employees.CountAsync(cancellationToken);

            var items = await employees
                .OrderBy(employee => employee.FullName)
                .ThenBy(employee => employee.Id)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<Employee>(items, query.Page, query.PageSize, totalCount);
        }

        public async Task AddAsync(Employee employee, CancellationToken cancellationToken) =>
            await context.Employees.AddAsync(employee, cancellationToken);

        public void Remove(Employee employee) => context.Employees.Remove(employee);
    }
}
