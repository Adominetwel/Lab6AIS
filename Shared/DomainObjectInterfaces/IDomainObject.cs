using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DomainObjectInterfaces
{
    public interface IDomainObject<out TKey>
    {
        TKey Id { get; }
    }
    public interface IDomainObject : IDomainObject<Guid> { }
}
