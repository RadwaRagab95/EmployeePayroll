using Payroll.Application.Abstractions;
using Payroll.Application.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Application.Auth
{
    public sealed class AuthService(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        ITokenGenerator tokenGenerator) : IAuthService
    {
        public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            var email = request.Email?.Trim().ToLowerInvariant();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(request.Password))
            {
                throw new InvalidCredentialsException();
            }

            var user = await users.GetByEmailAsync(email, cancellationToken);

            // Same error for "unknown email" and "wrong password" so the API does not reveal which emails exist.
            if (user is null || !passwordHasher.Verify(user.PasswordHash, request.Password))
            {
                throw new InvalidCredentialsException();
            }

            var token = tokenGenerator.Generate(user);

            return new LoginResponse(token.Value, token.ExpiresAt, user.Email, user.Role.ToString(), user.EmployeeId);
        }
    }
}
