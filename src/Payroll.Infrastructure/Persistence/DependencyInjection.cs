using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payroll.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Infrastructure.Persistence
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Default")
                ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

            services.AddDbContext<PayrollDbContext>(options => options.UseSqlServer(connectionString));
            services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<PayrollDbContext>());
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.Configure<Authentication.JwtSettings>(configuration.GetSection(Authentication.JwtSettings.SectionName));
            services.AddSingleton<IPasswordHasher, Authentication.IdentityPasswordHasher>();
            services.AddSingleton<ITokenGenerator, Authentication.JwtTokenGenerator>();
            services.AddScoped<IUserRepository, UserRepository>();
            return services;
        }
    }
}
