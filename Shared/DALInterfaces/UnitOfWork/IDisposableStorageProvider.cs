using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DALInterfaces.UnitOfWork
{
    public interface IDisposableStorageProvider : IStorageProvider, IDisposable
    {
    }
}
