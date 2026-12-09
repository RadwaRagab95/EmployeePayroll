using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payroll.Domain.Employees;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Infrastructure.Persistence
{
    public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees");

            builder.HasKey(employee => employee.Id);
            builder.Property(employee => employee.Id).ValueGeneratedNever();

            builder.Property(employee => employee.FullName).IsRequired().HasMaxLength(Employee.FullNameMaxLength);
            builder.Property(employee => employee.Email).IsRequired().HasMaxLength(Employee.EmailMaxLength);
            builder.Property(employee => employee.JobTitle).IsRequired().HasMaxLength(Employee.JobTitleMaxLength);
            builder.Property(employee => employee.Department).IsRequired().HasMaxLength(Employee.DepartmentMaxLength);
            builder.Property(employee => employee.HireDate).IsRequired();
            builder.Property(employee => employee.BaseMonthlySalary).HasPrecision(18, 2);
            builder.Property(employee => employee.Status).HasConversion<string>().HasMaxLength(20);

            builder.HasIndex(employee => employee.Email).IsUnique();
            builder.HasIndex(employee => employee.Department);
        }
    }
}
