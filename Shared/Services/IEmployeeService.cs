using Shared.DALInterfaces.UnitOfWork;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Services
{
    public interface IEmployeeService
    {
        IReadOnlyList<IStorageProvider> AvailableStorages { get; }
        IStorageProvider CurrentStorage { get; }

        /// <summary>
        /// Переключает активное хранилище данных
        /// </summary>
        /// <param name="storage">Целевое хранилище</param>
        Task SwitchStorageAsync(IStorageProvider storage);

        /// <summary>
        /// Возвращает список всех сотрудников для отображения в UI
        /// </summary>
        /// <returns>Коллекция DTO сотрудников</returns>
        Task<IReadOnlyList<EmployeeViewDto>> GetAllEmployeesAsync();

        /// <summary>
        /// Создаёт нового сотрудника и сохраняет его в хранилище
        /// </summary>
        /// <param name="dto">Данные создаваемого сотрудника</param>
        Task CreateEmployeeAsync(EmployeeDto dto);

        /// <summary>
        /// Добавляет сотруднику характеристику "Учёная степень"
        /// </summary>
        /// <param name="dto">Данные об учёной степени</param>
        Task AddAcademicDegreeAsync(AcademicDegreeDto dto);

        /// <summary>
        /// Добавляет сотруднику характеристику "Знание английского Intermediate"
        /// </summary>
        /// <param name="dto">Данные о подтверждающем сертификате</param>
        Task AddEnglishCertificateAsync(EnglishCertificateDto dto);

        /// <summary>
        /// Меняет банковский сервис сотрудника
        /// </summary>
        /// <param name="employeeId">Идентификатор сотрудника</param>
        /// <param name="newBank">Новый банковский сервис</param>
        Task ChangeBankStrategyAsync(Guid employeeId, BankType newBank);

        /// <summary>
        /// Удаляет сотрудника из хранилища
        /// </summary>
        /// <param name="employeeId">Идентификатор удаляемого сотрудника</param>
        Task DeleteEmployeeAsync(Guid employeeId);
    }
}
