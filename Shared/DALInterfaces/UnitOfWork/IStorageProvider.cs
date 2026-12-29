using Shared.DALInterfaces.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DALInterfaces.UnitOfWork
{
    public interface IStorageProvider : IDisposable
    {
        string Name { get; }
        IEmployeeRepository Employees { get; }

        /// <summary>
        /// Фиксирует все накопленные изменения в хранилище
        /// </summary>
        Task CommitAsync();

        /// <summary>
        /// Откатывает все несохранённые изменения до последнего зафиксированного состояния
        /// </summary>
        Task RollbackAsync();
    }
}
