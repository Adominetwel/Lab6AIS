using Shared.DALInterfaces.Repository;
using Shared.DALInterfaces.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        public IReadOnlyList<IStorageProvider> AvailableStorages { get; }
        public IStorageProvider CurrentStorage { get; private set; }
        public IEmployeeRepository Employees => CurrentStorage.Employees;
        public UnitOfWork(IEnumerable<IStorageProvider> storageProviders)
        {
            AvailableStorages = storageProviders.ToList();
            CurrentStorage = AvailableStorages.FirstOrDefault() ?? throw new InvalidOperationException("Не зарегистрировано ни одного хранилища");
        }
        public async Task SwitchStorageAsync(IStorageProvider storage)
        {
            if (!AvailableStorages.Contains(storage)) throw new ArgumentException("Неизвестный провайдер хранилища", nameof(storage));
            await CurrentStorage.RollbackAsync();
            CurrentStorage = storage;
        }
        public Task CommitAsync() => CurrentStorage.CommitAsync();
        public Task RollbackAsync() => CurrentStorage.RollbackAsync();
        public void Dispose()
        {
            foreach (var storage in AvailableStorages)
                if (storage is IDisposableStorageProvider storageProvider)
                    storageProvider.Dispose();
        }
    }

}
