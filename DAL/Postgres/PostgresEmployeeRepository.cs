using Shared.DALInterfaces.Repository;
using Shared.DomainObjectInterfaces;
using Shared.DomainObjects;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.Json;
using Dapper;
using DAL.Records;
namespace DAL.Postgres
{
    public class PostgresEmployeeRepository : IEmployeeRepository
    {
        private readonly IDbConnection _connection;
        private readonly IDomainFactory _factory;
        public IDbTransaction? Transaction { get; set; }
        private class EmployeeRow
        {
            public Guid id { get; set; }
            public string name { get; set; } = string.Empty;
            public double base_salary { get; set; }
            public int role { get; set; }
            public int bank { get; set; }
            public string decorators_json { get; set; } = "[]";
        }
        public PostgresEmployeeRepository(IDbConnection connection, IDomainFactory factory) { _connection = connection; _factory = factory; }
        public async Task<IReadOnlyList<IEmployee>> GetAllAsync()
        {
            var rows = await _connection.QueryAsync<EmployeeRow>("SELECT id, name, base_salary, role, bank, decorators_json::text FROM employees ORDER BY name;", transaction: Transaction);
            return rows.Select(MapRow).ToList();
        }
        public async Task<IEmployee?> GetByIdAsync(Guid id)
        {
            var row = await _connection.QuerySingleOrDefaultAsync<EmployeeRow>("SELECT id, name, base_salary, role, bank, decorators_json::text FROM employees WHERE id = @Id;", new { Id = id }, Transaction);
            return row == null ? null : MapRow(row);
        }
        public async Task AddAsync(IEmployee entity)
        {
            var r = EmployeeChainMapper.ToRecord(entity);
            const string sql = "INSERT INTO employees (id, name, base_salary, role, bank, decorators_json) VALUES (@Id, @Name, @BaseSalary, @Role, @Bank, @Decorators::jsonb);";
            await _connection.ExecuteAsync(sql, new { r.Id, r.Name, r.BaseSalary, Role = (int)r.Role, Bank = (int)r.Bank, Decorators = JsonSerializer.Serialize(r.Decorators) }, Transaction);
        }
        public async Task UpdateAsync(IEmployee entity)
        {
            var r = EmployeeChainMapper.ToRecord(entity);
            const string sql = "UPDATE employees SET name = @Name, base_salary = @BaseSalary, role = @Role, bank = @Bank, decorators_json = @Decorators::jsonb WHERE id = @Id;";
            await _connection.ExecuteAsync(sql, new { r.Id, r.Name, r.BaseSalary, Role = (int)r.Role, Bank = (int)r.Bank, Decorators = JsonSerializer.Serialize(r.Decorators) }, Transaction);
        }
        public async Task DeleteAsync(Guid id) => await _connection.ExecuteAsync("DELETE FROM employees WHERE id = @Id;", new { Id = id }, Transaction);
        private IEmployee MapRow(EmployeeRow row) => EmployeeChainMapper.ToDomain(new EmployeeRecord
        {
            Id = row.id,
            Name = row.name,
            BaseSalary = row.base_salary,
            Role = (EmployeeRole)row.role,
            Bank = (BankType)row.bank,
            Decorators = JsonSerializer.Deserialize<List<DecoratorRecord>>(row.decorators_json) ?? new()
        }, _factory);
    }
}
