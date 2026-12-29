using Shared.DomainObjectInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DALInterfaces.Repository.RepositoryBaseInterfaces
{
    /// <summary>
    /// Репозиторий для обновления доменных сущностей
    /// </summary>
    /// <typeparam name="TEntity">Тип доменной сущности</typeparam>
    /// <typeparam name="TKey">Тип уникального идентификатора</typeparam>
    public interface IUpdateRepository<in TEntity, TKey> where TEntity : class, IDomainObject<TKey>
    {
        /// <summary>
        /// Асинхронно обновляет существующую сущность в хранилище
        /// </summary>
        /// Обновляемая сущность</param>
        Task UpdateAsync(TEntity entity);
    }
    /// <summary>
    /// Репозиторий для обновления доменных сущностей
    /// </summary>
    /// <typeparam name="TEntity">Тип доменной сущности</typeparam>
    public interface IUpdateRepository<in TEntity> : IUpdateRepository<TEntity, Guid> where TEntity : class, IDomainObject { }
}
