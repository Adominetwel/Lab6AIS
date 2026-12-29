using Shared.DomainObjectInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DALInterfaces.Repository.RepositoryBaseInterfaces
{
    /// <summary>
    /// Репозиторий для добавления доменных сущностей
    /// </summary>
    /// <typeparam name="TEntity">Тип доменной сущности</typeparam>
    /// <typeparam name="TKey">Тип уникального идентификатора</typeparam>
    public interface IAddRepository<in TEntity, TKey> where TEntity : class, IDomainObject<TKey>
        /// <summary>
        /// Асинхронно добавляет новую сущность в хранилище
        /// </summary>
        /// Добавляемая сущность</param>
    {
        Task AddAsync(TEntity entity);
    }
    /// <summary>
    /// Репозиторий для добавления доменных сущностей
    /// </summary>
    /// <typeparam name="TEntity">Тип доменной сущности</typeparam>
    public interface IAddRepository<in TEntity> : IAddRepository<TEntity, Guid> where TEntity : class, IDomainObject { }
}
