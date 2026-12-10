using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Domain.Users
{
    public sealed class User
    {
        public Guid Id { get; private set; }
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public UserRole Role { get; private set; }
        public Guid? EmployeeId { get; private set; }

        private User()
        {
        }

        public static User Create(string email, string passwordHash, UserRole role, Guid? employeeId)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email is required.", nameof(email));
            }

            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new ArgumentException("Password hash is required.", nameof(passwordHash));
            }

            if (!Enum.IsDefined(role))
            {
                throw new ArgumentException("Role is not valid.", nameof(role));
            }

            if (role == UserRole.Employee && employeeId is null)
            {
                throw new ArgumentException("An employee account must be linked to an employee record.", nameof(employeeId));
            }

            return new User
            {
                Id = Guid.NewGuid(),
                Email = email.Trim().ToLowerInvariant(),
                PasswordHash = passwordHash,
                Role = role,
                EmployeeId = employeeId
            };
        }
    }
}
