using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Payroll.Application.Abstractions;
using Payroll.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Infrastructure.Authentication
{
    public sealed class JwtTokenGenerator(IOptions<JwtSettings> options, TimeProvider timeProvider) : ITokenGenerator
    {
        public AccessToken Generate(User user)
        {
            var settings = options.Value;
            var now = timeProvider.GetUtcNow();
            var expiresAt = now.AddMinutes(settings.ExpiryMinutes);

            var claims = new Dictionary<string, object>
            {
                ["sub"] = user.Id.ToString(),
                ["email"] = user.Email,
                ["role"] = user.Role.ToString()
            };

            if (user.EmployeeId is { } employeeId)
            {
                claims["employeeId"] = employeeId.ToString();
            }

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = settings.Issuer,
                Audience = settings.Audience,
                Claims = claims,
                NotBefore = now.UtcDateTime,
                Expires = expiresAt.UtcDateTime,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                    SecurityAlgorithms.HmacSha256)
            };

            return new AccessToken(new JsonWebTokenHandler().CreateToken(descriptor), expiresAt);
        }
    }
}
