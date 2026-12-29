using Shared.DALInterfaces.Repository;
using Shared.DALInterfaces.UnitOfWork;
using Shared.DomainObjectInterfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Npgsql;
namespace DAL.Postgres
{
    public class PostgresStorageProvider : IStorageProvider
    {
        private readonly IDbConnection _connection;
        private readonly PostgresEmployeeRepository _repository;
        private IDbTransaction? _transaction;
        public PostgresStorageProvider(string connectionString, IDomainFactory factory)
        {
            _connection = new NpgsqlConnection(connectionString);
            _repository = new PostgresEmployeeRepository(_connection, factory);
        }
        public string Name => "PostgreSQL ";
        public IEmployeeRepository Employees
        {
            get { EnsureTransaction(); return _repository; }
        }
        public Task CommitAsync()
        {
            _transaction?.Commit();
            ResetTransaction();
            return Task.CompletedTask;
        }
        public Task RollbackAsync()
        {
            _transaction?.Rollback();
            ResetTransaction();
            return Task.CompletedTask;
        }
        private void EnsureTransaction()
        {
            if (_connection.State != ConnectionState.Open) _connection.Open();
            if (_transaction == null) { _transaction = _connection.BeginTransaction(); _repository.Transaction = _transaction; }
        }
        private void ResetTransaction() { _transaction?.Dispose(); _transaction = null; _repository.Transaction = null; }
        public void Dispose() { ResetTransaction(); _connection.Dispose(); }
    }
}
