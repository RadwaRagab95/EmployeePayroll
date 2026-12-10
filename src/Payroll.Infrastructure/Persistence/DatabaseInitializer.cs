using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payroll.Application.Abstractions;
using Payroll.Domain.Employees;
using Payroll.Domain.Users;

namespace Payroll.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
    IServiceProvider services, bool seed, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        var context = provider.GetRequiredService<PayrollDbContext>();

        await context.Database.MigrateAsync(cancellationToken);

        if (!seed)
        {
            return;
        }

        await SeedEmployeesAsync(context, provider.GetRequiredService<TimeProvider>(), cancellationToken);
        await SeedUsersAsync(context, provider, cancellationToken);
    }

    private static async Task SeedEmployeesAsync(
        PayrollDbContext context, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        if (await context.Employees.AnyAsync(cancellationToken))
        {
            return;
        }

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        context.Employees.AddRange(CreateSeedEmployees(today));
        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedUsersAsync(
        PayrollDbContext context, IServiceProvider provider, CancellationToken cancellationToken)
    {
        if (await context.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var password = provider.GetRequiredService<IConfiguration>()["Seed:DemoPassword"]
            ?? throw new InvalidOperationException("Seed:DemoPassword is not configured.");
        var hasher = provider.GetRequiredService<IPasswordHasher>();

        context.Users.Add(User.Create("hr@example.com", hasher.Hash(password), UserRole.HR, null));

        string[] employeeAccounts = ["radwa.ahmed@example.com", "omar.hassan@example.com"];

        foreach (var email in employeeAccounts)
        {
            var employee = await context.Employees.AsNoTracking()
                .FirstOrDefaultAsync(candidate => candidate.Email == email, cancellationToken);

            if (employee is not null)
            {
                context.Users.Add(User.Create(email, hasher.Hash(password), UserRole.Employee, employee.Id));
            }
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    //SEED DATA
    private static List<Employee> CreateSeedEmployees(DateOnly today)
	{
		Employee Make(string name, string email, string title, string department, DateOnly hired,
			decimal salary, EmployeeStatus status = EmployeeStatus.Active) =>
			Employee.Create(name, email, title, department, hired, salary, status, today);

		return
		[
			Make("Radwa Ahmed", "radwa.ahmed@example.com", "Software Engineer", "Engineering", new DateOnly(2022, 3, 1), 18_000m),
			Make("Omar Hassan", "omar.hassan@example.com", "Senior Engineer", "Engineering", new DateOnly(2020, 6, 15), 30_000m),
			Make("Mona Khaled", "mona.khaled@example.com", "QA Engineer", "Engineering", new DateOnly(2023, 1, 10), 12_000m),
			Make("Sara Ali", "sara.ali@example.com", "HR Manager", "HR", new DateOnly(2019, 9, 1), 20_000m),
			Make("Youssef Adel", "youssef.adel@example.com", "HR Specialist", "HR", new DateOnly(2024, 2, 20), 9_000m),
			Make("Nour Ibrahim", "nour.ibrahim@example.com", "Accountant", "Finance", new DateOnly(2021, 11, 5), 13_000m),
			Make("Karim Mostafa", "karim.mostafa@example.com", "Finance Manager", "Finance", new DateOnly(2018, 4, 12), 35_000m),
			Make("Hana Samir", "hana.samir@example.com", "Junior Accountant", "Finance", new DateOnly(2025, 7, 1), 3_000m),
			Make("Tarek Fouad", "tarek.fouad@example.com", "Sales Executive", "Sales", new DateOnly(2022, 8, 22), 8_000m),
			Make("Laila Mahmoud", "laila.mahmoud@example.com", "Sales Lead", "Sales", new DateOnly(2020, 1, 6), 16_000m),
			Make("Ahmed Nabil", "ahmed.nabil@example.com", "Support Agent", "Support", new DateOnly(2023, 5, 14), 6_500m),
			Make("Dina Salah", "dina.salah@example.com", "Support Lead", "Support", new DateOnly(2021, 2, 28), 11_000m, EmployeeStatus.Inactive)
		];
	}
}