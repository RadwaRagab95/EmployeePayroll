using Payroll.Application.Abstractions;
using Payroll.Domain.Employees;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using System.Text;

namespace Payroll.Infrastructure.Persistence
{
    public sealed class PayrollDbContext(DbContextOptions<PayrollDbContext> options)
       : DbContext(options), IUnitOfWork
    {
        public DbSet<Employee> Employees => Set<Employee>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PayrollDbContext).Assembly);
        }

        Task IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken) =>
            base.SaveChangesAsync(cancellationToken);
    }
}
