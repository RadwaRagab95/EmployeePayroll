using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Employees
{
    public sealed record EmployeeListQuery(
        string? Search = null,
        string? Department = null,
        int Page = 1,
        int PageSize = 10)
    {
        public const int MaxPageSize = 100;

        public EmployeeListQuery Normalize() => this with
        {
            Search = string.IsNullOrWhiteSpace(Search) ? null : Search.Trim(),
            Department = string.IsNullOrWhiteSpace(Department) ? null : Department.Trim(),
            Page = Math.Max(Page, 1),
            PageSize = Math.Clamp(PageSize, 1, MaxPageSize)
        };
    }
}
