using Payroll.Application;
using Payroll.Application.Common;
using Payroll.Application.Employees;
using Payroll.Domain.Common;
using Payroll.Domain.Employees;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payroll.UnitTests.Fakes
{
    public class EmployeeServiceTests
    {
        private static readonly DateTimeOffset Now = new(2026, 3, 15, 10, 0, 0, TimeSpan.Zero);
        private static readonly DateOnly Today = new(2026, 3, 15);

        private readonly InMemoryEmployeeRepository _repository = new();
        private readonly EmployeeService _service;

        public EmployeeServiceTests()
        {
            _service = new EmployeeService(_repository, _repository, new FixedTimeProvider(Now));
        }

        private static EmployeeRequest ValidRequest(string fullName = "Radwa Ahmed", string email = "radwa@example.com") =>
            new(fullName, email, "Developer", "IT", new DateOnly(2024, 1, 1), 10_000m, EmployeeStatus.Active);

        private Employee Seed(string email = "sara@example.com")
        {
            var employee = Employee.Create(
                "Sara Ali", email, "Manager", "HR", new DateOnly(2023, 5, 1), 20_000m, EmployeeStatus.Active, Today);
            _repository.Employees.Add(employee);
            return employee;
        }

        [Fact]
        public async Task Create_WithValidRequest_SavesEmployeeAndReturnsDto()
        {
            var dto = await _service.CreateAsync(ValidRequest(), CancellationToken.None);

            Assert.Equal("Radwa Ahmed", dto.FullName);
            Assert.Single(_repository.Employees);
            Assert.Equal(1, _repository.SaveCount);
        }

        [Fact]
        public async Task Create_WithEmailUsedByAnotherEmployee_ThrowsConflictAndDoesNotSave()
        {
            Seed("sara@example.com");

            await Assert.ThrowsAsync<ConflictException>(() =>
                _service.CreateAsync(ValidRequest(email: "SARA@example.com"), CancellationToken.None));

            Assert.Single(_repository.Employees);
            Assert.Equal(0, _repository.SaveCount);
        }

        [Fact]
        public async Task Create_WithInvalidData_ThrowsValidationAndDoesNotSave()
        {
            await Assert.ThrowsAsync<DomainValidationException>(() =>
                _service.CreateAsync(ValidRequest(fullName: ""), CancellationToken.None));

            Assert.Empty(_repository.Employees);
            Assert.Equal(0, _repository.SaveCount);
        }

        [Fact]
        public async Task Get_UnknownEmployee_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFoundException>(() =>
                _service.GetAsync(Guid.NewGuid(), CancellationToken.None));
        }

        [Fact]
        public async Task Update_KeepingOwnEmail_ChangesEmployee()
        {
            var existing = Seed("sara@example.com");

            var dto = await _service.UpdateAsync(
                existing.Id, ValidRequest(fullName: "Sara Updated", email: "sara@example.com"), CancellationToken.None);

            Assert.Equal("Sara Updated", dto.FullName);
            Assert.Equal(1, _repository.SaveCount);
        }

        [Fact]
        public async Task Update_UnknownEmployee_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFoundException>(() =>
                _service.UpdateAsync(Guid.NewGuid(), ValidRequest(), CancellationToken.None));
        }

        [Fact]
        public async Task Update_ToEmailOfAnotherEmployee_ThrowsConflictAndDoesNotSave()
        {
            Seed("sara@example.com");
            var other = Seed("omar@example.com");

            await Assert.ThrowsAsync<ConflictException>(() =>
                _service.UpdateAsync(other.Id, ValidRequest(email: "sara@example.com"), CancellationToken.None));

            Assert.Equal(0, _repository.SaveCount);
        }

        [Fact]
        public async Task Delete_ExistingEmployee_RemovesAndSaves()
        {
            var existing = Seed();

            await _service.DeleteAsync(existing.Id, CancellationToken.None);

            Assert.Empty(_repository.Employees);
            Assert.Equal(1, _repository.SaveCount);
        }

        [Fact]
        public async Task Delete_UnknownEmployee_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFoundException>(() =>
                _service.DeleteAsync(Guid.NewGuid(), CancellationToken.None));
        }

        [Fact]
        public async Task List_NormalizesPagingBeforeQueryingRepository()
        {
            await _service.ListAsync(new EmployeeListQuery(Page: 0, PageSize: 1_000), CancellationToken.None);

            Assert.Equal(1, _repository.LastQuery!.Page);
            Assert.Equal(EmployeeListQuery.MaxPageSize, _repository.LastQuery.PageSize);
        }
    }
}
