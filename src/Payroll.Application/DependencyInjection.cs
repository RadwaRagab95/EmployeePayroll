using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Payroll.Application.Auth;
using Payroll.Application.Employees;
using Payroll.Application.Payslips;
using Payroll.Application.Settings;

namespace Payroll.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.TryAddSingleton(TimeProvider.System);

            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IPayslipService, PayslipService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddSingleton(provider =>
                PayslipCalculatorFactory.Create(provider.GetRequiredService<IOptions<PayrollSettings>>().Value));

            return services;
        }
    }
}
