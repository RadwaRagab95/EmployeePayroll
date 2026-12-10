using Payroll.Application.Auth;
using Payroll.Application.Common;
using Payroll.Domain.Users;
using Payroll.UnitTests.Fakes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.UnitTests.Auth
{
    public class AuthServiceTests
    {
        private readonly InMemoryUserRepository _users = new();
        private readonly FakePasswordHasher _hasher = new();
        private readonly AuthService _service;

        public AuthServiceTests()
        {
            _service = new AuthService(_users, _hasher, new FakeTokenGenerator());
        }

        private void AddUser(string email, string password, UserRole role, Guid? employeeId = null) =>
            _users.Users.Add(User.Create(email, _hasher.Hash(password), role, employeeId));

        [Fact]
        public async Task Login_WithValidCredentials_ReturnsTokenAndRole()
        {
            var employeeId = Guid.NewGuid();
            AddUser("radwa@example.com", "secret", UserRole.Employee, employeeId);

            var response = await _service.LoginAsync(new LoginRequest("radwa@example.com", "secret"), CancellationToken.None);

            Assert.Equal("token-for-radwa@example.com", response.Token);
            Assert.Equal("Employee", response.Role);
            Assert.Equal(employeeId, response.EmployeeId);
        }

        [Fact]
        public async Task Login_IgnoresEmailCaseAndSurroundingSpaces()
        {
            AddUser("hr@example.com", "secret", UserRole.HR);

            var response = await _service.LoginAsync(new LoginRequest("  HR@Example.com ", "secret"), CancellationToken.None);

            Assert.Equal("HR", response.Role);
            Assert.Null(response.EmployeeId);
        }

        [Fact]
        public async Task Login_WithWrongPassword_Throws()
        {
            AddUser("hr@example.com", "secret", UserRole.HR);

            await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
                _service.LoginAsync(new LoginRequest("hr@example.com", "wrong"), CancellationToken.None));
        }

        [Fact]
        public async Task Login_WithUnknownEmail_ThrowsTheSameError()
        {
            var exception = await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
                _service.LoginAsync(new LoginRequest("nobody@example.com", "secret"), CancellationToken.None));

            Assert.Equal("Invalid email or password.", exception.Message);
        }

        [Theory]
        [InlineData(null, "secret")]
        [InlineData("", "secret")]
        [InlineData("hr@example.com", null)]
        [InlineData("hr@example.com", "")]
        public async Task Login_WithMissingFields_Throws(string? email, string? password)
        {
            AddUser("hr@example.com", "secret", UserRole.HR);

            await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
                _service.LoginAsync(new LoginRequest(email, password), CancellationToken.None));
        }
    }
}
