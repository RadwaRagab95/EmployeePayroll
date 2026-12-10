using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payroll.Domain.Employees;
using Payroll.Domain.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.Infrastructure.Persistence
{
    public sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(user => user.Id);
            builder.Property(user => user.Id).ValueGeneratedNever();

            builder.Property(user => user.Email).IsRequired().HasMaxLength(Employee.EmailMaxLength);
            builder.Property(user => user.PasswordHash).IsRequired().HasMaxLength(500);
            builder.Property(user => user.Role).HasConversion<string>().HasMaxLength(20);

            builder.HasIndex(user => user.Email).IsUnique();
            builder.HasIndex(user => user.EmployeeId).IsUnique();

            builder.HasOne<Employee>()
                .WithMany()
                .HasForeignKey(user => user.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
