using Shared.DALInterfaces.Repository;
using Shared.DALInterfaces.UnitOfWork;
using Shared.DomainObjectInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Json
{
    public class JsonStorageProvider : IStorageProvider
    {
        private readonly JsonEmployeeRepository _repository;
        public JsonStorageProvider(string filePath, IDomainFactory factory) => _repository = new JsonEmployeeRepository(filePath, factory);
        public string Name => "JSON-файл";
        public IEmployeeRepository Employees => _repository;
        public Task CommitAsync() => _repository.SaveToDiskAsync();
        public Task RollbackAsync() 
        { 
            _repository.ResetBuffer(); 
            return Task.CompletedTask; 
        }
    }
}
