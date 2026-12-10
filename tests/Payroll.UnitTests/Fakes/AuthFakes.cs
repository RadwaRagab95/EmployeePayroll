using Payroll.Application.Abstractions;
using Payroll.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.UnitTests.Fakes
{
    public sealed class InMemoryUserRepository : IUserRepository
    {
        public List<User> Users { get; } = [];

        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken) =>
            Task.FromResult(Users.FirstOrDefault(user => user.Email == email));
    }

    public sealed class FakePasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => $"hashed:{password}";

        public bool Verify(string hash, string password) => hash == Hash(password);
    }

    public sealed class FakeTokenGenerator : ITokenGenerator
    {
        public AccessToken Generate(User user) =>
            new($"token-for-{user.Email}", new DateTimeOffset(2026, 3, 15, 12, 0, 0, TimeSpan.Zero));
    }
}
