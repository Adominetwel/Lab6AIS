using Shared.DALInterfaces.Repository.RepositoryBaseInterfaces;
using Shared.DomainObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DALInterfaces.Repository
{
    public interface IEmployeeRepository : IReadOnlyRepository<IEmployee>, IAddRepository<IEmployee>, IUpdateRepository<IEmployee>, IDeleteRepository<Guid> { }
}
