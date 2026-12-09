using Payroll.Application.Abstractions;
using Payroll.Application.Common;
using Payroll.Application.Employees;
using Payroll.Domain.Employees;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.UnitTests.Fakes
{
    public sealed class InMemoryEmployeeRepository : IEmployeeRepository, IUnitOfWork
    {
        public List<Employee> Employees { get; } = [];
        public int SaveCount { get; private set; }
        public EmployeeListQuery? LastQuery { get; private set; }

        public Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Employees.FirstOrDefault(employee => employee.Id == id));

        public Task<bool> EmailExistsAsync(
            string email, Guid? excludedEmployeeId, CancellationToken cancellationToken) =>
            Task.FromResult(Employees.Any(employee => employee.Email == email && employee.Id != excludedEmployeeId));

        public Task<PagedResult<Employee>> SearchAsync(EmployeeListQuery query, CancellationToken cancellationToken)
        {
            LastQuery = query;

            var items = Employees
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();

            return Task.FromResult(new PagedResult<Employee>(items, query.Page, query.PageSize, Employees.Count));
        }

        public Task AddAsync(Employee employee, CancellationToken cancellationToken)
        {
            Employees.Add(employee);
            return Task.CompletedTask;
        }

        public void Remove(Employee employee) => Employees.Remove(employee);

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            SaveCount++;
            return Task.CompletedTask;
        }
    }
}
