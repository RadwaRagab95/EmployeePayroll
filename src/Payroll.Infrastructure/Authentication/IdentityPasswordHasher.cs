using Microsoft.AspNetCore.Identity;
using Payroll.Domain.Users;
using Payroll.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Infrastructure.Authentication
{
    public sealed class IdentityPasswordHasher : IPasswordHasher
    {
        private readonly PasswordHasher<User> _hasher = new();

        public string Hash(string password) => _hasher.HashPassword(null!, password);

        public bool Verify(string hash, string password) =>
            _hasher.VerifyHashedPassword(null!, hash, password) != PasswordVerificationResult.Failed;
    }
}
