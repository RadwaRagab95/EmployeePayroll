using Payroll.Domain.Common;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace Payroll.Domain.Employees
{
    public sealed class Employee
    {
        public const int FullNameMaxLength = 100;
        public const int EmailMaxLength = 254;
        public const int JobTitleMaxLength = 100;
        public const int DepartmentMaxLength = 100;

        public Guid Id { get; private set; }
        public string FullName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string JobTitle { get; private set; } = string.Empty;
        public string Department { get; private set; } = string.Empty;
        public DateOnly? HireDate { get; private set; }
        public decimal BaseMonthlySalary { get; private set; }
        public EmployeeStatus Status { get; private set; }

        // Required by EF Core to materialize entities.
        private Employee()
        {
        }

        public static Employee Create(
            string? fullName,
            string? email,
            string? jobTitle,
            string? department,
            DateOnly? hireDate,
            decimal baseMonthlySalary,
            EmployeeStatus status,
            DateOnly today)
        {
            var employee = new Employee { Id = Guid.NewGuid() };
            employee.ApplyChanges(fullName, email, jobTitle, department, hireDate, baseMonthlySalary, status, today);
            return employee;
        }

        public void Update(
            string? fullName,
            string? email,
            string? jobTitle,
            string? department,
            DateOnly? hireDate,
            decimal baseMonthlySalary,
            EmployeeStatus status,
            DateOnly today)
        {
            ApplyChanges(fullName, email, jobTitle, department, hireDate, baseMonthlySalary, status, today);
        }

        private void ApplyChanges(
            string? fullName,
            string? email,
            string? jobTitle,
            string? department,
            DateOnly? hireDate,
            decimal baseMonthlySalary,
            EmployeeStatus status,
            DateOnly today)
        {
            var errors = new ValidationErrors();

            var validFullName = RequireText(errors, "fullName", "Full name", fullName, FullNameMaxLength);
            var validEmail = RequireEmail(errors, email);
            var validJobTitle = RequireText(errors, "jobTitle", "Job title", jobTitle, JobTitleMaxLength);
            var validDepartment = RequireText(errors, "department", "Department", department, DepartmentMaxLength);

            var validHireDate = RequireHireDate(errors, hireDate, today);

            if (baseMonthlySalary <= 0)
            {
                errors.Add("baseMonthlySalary", "Base monthly salary must be greater than 0.");
            }

            if (!Enum.IsDefined(status))
            {
                errors.Add("status", "Status must be Active or Inactive.");
            }

            errors.ThrowIfAny();

            FullName = validFullName;
            Email = validEmail;
            JobTitle = validJobTitle;
            Department = validDepartment;
            HireDate = hireDate;
            BaseMonthlySalary = baseMonthlySalary;
            Status = status;
        }
        private static DateOnly RequireHireDate(ValidationErrors errors, DateOnly? hireDate, DateOnly today)
        {
            if (hireDate is null)
            {
                errors.Add("hireDate", "Hire date is required.");
                return default;
            }

            if (hireDate.Value > today)
            {
                errors.Add("hireDate", "Hire date cannot be in the future.");
            }

            return hireDate.Value;
        }
        private static string RequireText(
            ValidationErrors errors, string field, string label, string? value, int maxLength)
        {
            var trimmed = value?.Trim() ?? string.Empty;

            if (trimmed.Length == 0)
            {
                errors.Add(field, $"{label} is required.");
            }
            else if (trimmed.Length > maxLength)
            {
                errors.Add(field, $"{label} must not exceed {maxLength} characters.");
            }

            return trimmed;
        }

        private static string RequireEmail(ValidationErrors errors, string? email)
        {
            var normalized = email?.Trim().ToLowerInvariant() ?? string.Empty;

            if (normalized.Length == 0)
            {
                errors.Add("email", "Email is required.");
            }
            else if (normalized.Length > EmailMaxLength)
            {
                errors.Add("email", $"Email must not exceed {EmailMaxLength} characters.");
            }
            else if (!IsValidEmailFormat(normalized))
            {
                errors.Add("email", "Email format is invalid.");
            }

            return normalized;
        }

        private static bool IsValidEmailFormat(string email) =>
            MailAddress.TryCreate(email, out var address)
            && address.Address == email
            && address.Host.Contains('.');
    }
}
