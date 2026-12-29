using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DALInterfaces.Repository.RepositoryBaseInterfaces
{
    /// <summary>
    /// Репозиторий для удаления сущностей
    /// </summary>
    /// <typeparam name="TKey">Тип уникального идентификатора</typeparam>
    public interface IDeleteRepository<in TKey>
    {
        /// <summary>
        /// Асинхронно удаляет сущность по её идентификатору
        /// </summary>
        /// <param name="id">Идентификатор удаляемой сущности</param>
        Task DeleteAsync(TKey id);
    }
}
