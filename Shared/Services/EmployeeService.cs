using Shared.DALInterfaces.UnitOfWork;
using Shared.DomainObjectInterfaces;
using Shared.DomainObjects;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDomainFactory _factory;
        public EmployeeService(IUnitOfWork unitOfWork, IDomainFactory factory)
        {
            _unitOfWork = unitOfWork;
            _factory = factory;
        }
        public IReadOnlyList<IStorageProvider> AvailableStorages => _unitOfWork.AvailableStorages;
        public IStorageProvider CurrentStorage => _unitOfWork.CurrentStorage;
        public async Task SwitchStorageAsync(IStorageProvider storage) => await _unitOfWork.SwitchStorageAsync(storage);
        public async Task<IReadOnlyList<EmployeeViewDto>> GetAllEmployeesAsync()
        {
            var employees = await _unitOfWork.Employees.GetAllAsync();
            return employees.Select(e => new EmployeeViewDto(e.Id, e.Name, e.GetInfo(), e.BaseSalary, e.CalculateSalary(), e.BankService.Name)).ToList();
        }
        public async Task CreateEmployeeAsync(EmployeeDto dto)
        {
            try
            {
                var bank = _factory.CreateBank(dto.Bank);
                var employee = _factory.CreateEmployee(Guid.NewGuid(), dto.Name, dto.BaseSalary, dto.Role, bank);
                await _unitOfWork.Employees.AddAsync(employee);
                await _unitOfWork.CommitAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task AddAcademicDegreeAsync(AcademicDegreeDto dto) => await DecorateAsync(dto.EmployeeId, emp => _factory.WrapAcademicDegree(emp, dto.ScienceArea, dto.DissertationTitle, dto.Year));
        public async Task AddEnglishCertificateAsync(EnglishCertificateDto dto) => await DecorateAsync(dto.EmployeeId, emp => _factory.WrapEnglishCertificate(emp, dto.ExaminationTitle, dto.YearOfCertificate));
        public async Task ChangeBankStrategyAsync(Guid employeeId, BankType newBank)
        {
            try
            {
                var employee = await _unitOfWork.Employees.GetByIdAsync(employeeId) ?? throw new KeyNotFoundException("Сотрудник не найден.");
                employee.BankService = _factory.CreateBank(newBank);
                await _unitOfWork.Employees.UpdateAsync(employee);
                await _unitOfWork.CommitAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task DeleteEmployeeAsync(Guid employeeId)
        {
            try
            {
                await _unitOfWork.Employees.DeleteAsync(employeeId);
                await _unitOfWork.CommitAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        private async Task DecorateAsync(Guid employeeId, Func<IEmployee, IEmployee> wrap)
        {
            try
            {
                var employee = await _unitOfWork.Employees.GetByIdAsync(employeeId) ?? throw new KeyNotFoundException("Сотрудник не найден.");
                var decorated = wrap(employee);
                await _unitOfWork.Employees.UpdateAsync(decorated);
                await _unitOfWork.CommitAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
    }
}
