using Shared.DALInterfaces.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DALInterfaces.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IReadOnlyList<IStorageProvider> AvailableStorages { get; }
        IStorageProvider CurrentStorage { get; }
        IEmployeeRepository Employees { get; }

        /// <summary>
        /// Переключает активное хранилище данных
        /// </summary>
        /// <param name="storage">Выбранный провайдер хранилища.</param>
        Task SwitchStorageAsync(IStorageProvider storage);
        /// <summary>
        /// Фиксирует внесённые изменения в текущем хранилище
        /// </summary>
        Task CommitAsync();

        /// <summary>
        /// Откатывает несохранённые изменения в текущем хранилище
        /// </summary>
        Task RollbackAsync();
    }
}
