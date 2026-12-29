using DAL.Records;
using Shared.DALInterfaces.Repository;
using Shared.DomainObjectInterfaces;
using Shared.DomainObjects;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace DAL.Json
{
    public class JsonEmployeeRepository : IEmployeeRepository
    {
        private readonly string _filePath;
        private readonly IDomainFactory _factory;
        private readonly JsonSerializerOptions _options = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
        private Dictionary<Guid, IEmployee>? _cache;
        public JsonEmployeeRepository(string filePath, IDomainFactory factory) { _filePath = filePath; _factory = factory; }
        public async Task<IReadOnlyList<IEmployee>> GetAllAsync() => (await EnsureLoadedAsync()).Values.ToList();
        public async Task<IEmployee?> GetByIdAsync(Guid id) => (await EnsureLoadedAsync()).TryGetValue(id, out var emp) ? emp : null;
        public async Task AddAsync(IEmployee entity) => (await EnsureLoadedAsync())[entity.Id] = entity;
        public async Task UpdateAsync(IEmployee entity) => (await EnsureLoadedAsync())[entity.Id] = entity;
        public async Task DeleteAsync(Guid id) => (await EnsureLoadedAsync()).Remove(id);
        /// <summary>
        /// Сохраняет текущий буфер сотрудников в JSON-файл
        /// </summary>
        public async Task SaveToDiskAsync()
        {
            if (_cache == null) return;
            var dir = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(dir)) 
                Directory.CreateDirectory(dir);
            var records = _cache.Values.Select(EmployeeChainMapper.ToRecord).ToList();
            await File.WriteAllTextAsync(_filePath, JsonSerializer.Serialize(records, _options));
        }
        /// <summary>
        /// Сбрасывает кэш в памяти для отката несохранённых изменений
        /// </summary>
        public void ResetBuffer() => _cache = null;
        private async Task<Dictionary<Guid, IEmployee>> EnsureLoadedAsync()
        {
            if (_cache != null) return _cache;
            if (!File.Exists(_filePath)) return _cache = new Dictionary<Guid, IEmployee>();
            var json = await File.ReadAllTextAsync(_filePath);
            var records = string.IsNullOrWhiteSpace(json) ? new() : JsonSerializer.Deserialize<List<EmployeeRecord>>(json, _options) ?? new();
            return _cache = records.Select(r => EmployeeChainMapper.ToDomain(r, _factory)).ToDictionary(e => e.Id);
        }
    }
}
