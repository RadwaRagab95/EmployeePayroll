using Payroll.Domain.Common;
using Payroll.Domain.Employees;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.UnitTests
{
    public class EmployeeTests
    {
        private static readonly DateOnly Today = new(2026, 3, 15);

        private static Employee CreateEmployee(
            string? fullName = "Radwa Ahmed",
            string? email = "radwa@example.com",
            string? jobTitle = "Developer",
            string? department = "IT",
            DateOnly? hireDate = null,
            decimal salary = 10_000m,
            EmployeeStatus status = EmployeeStatus.Active) =>
            Employee.Create(
                fullName, email, jobTitle, department,
                hireDate ?? new DateOnly(2024, 1, 1), salary, status, Today);

        private static IReadOnlyDictionary<string, string[]> ErrorsOf(Action action) =>
            Assert.Throws<DomainValidationException>(action).Errors;

        [Fact]
        public void Create_WithValidData_CreatesEmployee()
        {
            var employee = CreateEmployee();

            Assert.NotEqual(Guid.Empty, employee.Id);
            Assert.Equal("Radwa Ahmed", employee.FullName);
            Assert.Equal(EmployeeStatus.Active, employee.Status);
        }

        [Fact]
        public void Create_TrimsTextAndNormalizesEmail()
        {
            var employee = CreateEmployee(fullName: "  Radwa Ahmed  ", email: "  Radwa@Example.COM ");

            Assert.Equal("Radwa Ahmed", employee.FullName);
            Assert.Equal("radwa@example.com", employee.Email);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Create_WithMissingFullName_Fails(string? fullName)
        {
            var errors = ErrorsOf(() => CreateEmployee(fullName: fullName));

            Assert.Contains("fullName", errors.Keys);
        }

        [Fact]
        public void Create_WithFullNameOfExactly100Characters_Succeeds()
        {
            var employee = CreateEmployee(fullName: new string('a', 100));

            Assert.Equal(100, employee.FullName.Length);
        }

        [Fact]
        public void Create_WithFullNameOver100Characters_Fails()
        {
            var errors = ErrorsOf(() => CreateEmployee(fullName: new string('a', 101)));

            Assert.Contains("fullName", errors.Keys);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("not-an-email")]
        [InlineData("a@")]
        [InlineData("@b.com")]
        [InlineData("a b@c.com")]
        [InlineData("a@b")]
        public void Create_WithInvalidEmail_Fails(string? email)
        {
            var errors = ErrorsOf(() => CreateEmployee(email: email));

            Assert.Contains("email", errors.Keys);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("  ")]
        public void Create_WithMissingJobTitleOrDepartment_Fails(string? value)
        {
            var errors = ErrorsOf(() => CreateEmployee(jobTitle: value, department: value));

            Assert.Contains("jobTitle", errors.Keys);
            Assert.Contains("department", errors.Keys);
        }

        [Fact]
        public void Create_WithHireDateToday_Succeeds()
        {
            var employee = CreateEmployee(hireDate: Today);

            Assert.Equal(Today, employee.HireDate);
        }

        [Fact]
        public void Create_WithFutureHireDate_Fails()
        {
            var errors = ErrorsOf(() => CreateEmployee(hireDate: Today.AddDays(1)));

            Assert.Contains("hireDate", errors.Keys);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-0.01)]
        public void Create_WithNonPositiveSalary_Fails(decimal salary)
        {
            var errors = ErrorsOf(() => CreateEmployee(salary: salary));

            Assert.Contains("baseMonthlySalary", errors.Keys);
        }

        [Fact]
        public void Create_WithSmallestPositiveSalary_Succeeds()
        {
            var employee = CreateEmployee(salary: 0.01m);

            Assert.Equal(0.01m, employee.BaseMonthlySalary);
        }

        [Fact]
        public void Create_WithInvalidStatus_Fails()
        {
            var errors = ErrorsOf(() => CreateEmployee(status: (EmployeeStatus)99));

            Assert.Contains("status", errors.Keys);
        }

        [Fact]
        public void Create_WithSeveralInvalidFields_ReportsAllOfThem()
        {
            var errors = ErrorsOf(() => CreateEmployee(fullName: "", email: "bad", salary: 0));

            Assert.Contains("fullName", errors.Keys);
            Assert.Contains("email", errors.Keys);
            Assert.Contains("baseMonthlySalary", errors.Keys);
        }

        [Fact]
        public void Update_WithValidData_ChangesEmployee()
        {
            var employee = CreateEmployee();

            employee.Update("Sara Ali", "sara@example.com", "Manager", "HR",
                new DateOnly(2023, 5, 1), 20_000m, EmployeeStatus.Inactive, Today);

            Assert.Equal("Sara Ali", employee.FullName);
            Assert.Equal("HR", employee.Department);
            Assert.Equal(EmployeeStatus.Inactive, employee.Status);
        }

        [Fact]
        public void Update_WithInvalidData_ThrowsAndKeepsOriginalValues()
        {
            var employee = CreateEmployee();

            Assert.Throws<DomainValidationException>(() =>
                employee.Update("", "radwa@example.com", "Developer", "IT",
                    new DateOnly(2024, 1, 1), 10_000m, EmployeeStatus.Active, Today));

            Assert.Equal("Radwa Ahmed", employee.FullName);
        }

        [Fact]
        public void Create_WithoutHireDate_Fails()
        {
            var errors = ErrorsOf(() => Employee.Create(
                "Radwa Ahmed", "radwa@example.com", "Developer", "IT",
                null, 10_000m, EmployeeStatus.Active, Today));

            Assert.Contains("hireDate", errors.Keys);
        }
    }
}
