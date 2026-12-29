using Shared.DomainObjectInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DALInterfaces.Repository.RepositoryBaseInterfaces
{
    /// <summary>
    /// Репозиторий для чтения доменных сущностей
    /// </summary>
    /// <typeparam name="TEntity">Тип доменной сущности</typeparam>
    /// <typeparam name="TKey">Тип уникального идентификатора</typeparam>
    public interface IReadOnlyRepository<TEntity, in TKey> where TEntity : IDomainObject<TKey>
    {
        /// <summary>
        /// Асинхронно возвращает список всех сущностей из хранилища
        /// </summary>
        /// <returns>Коллекция всех сущностей</returns>
        Task<IReadOnlyList<TEntity>> GetAllAsync();
        /// <summary>
        /// Асинхронно находит сущность по её идентификатору
        /// </summary>
        /// <param name="id">Идентификатор сущности</param>
        /// <returns>Найденная сущность</returns>
        Task<TEntity?> GetByIdAsync(TKey id);
    }
    /// <summary>
    /// Репозиторий для чтения доменных сущностей
    /// </summary>
    /// <typeparam name="TEntity">Тип доменной сущности</typeparam>
    public interface IReadOnlyRepository<TEntity> : IReadOnlyRepository<TEntity, Guid> where TEntity : class, IDomainObject { }
}
