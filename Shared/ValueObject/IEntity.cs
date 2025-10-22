using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shared.ValueObject
{
    public interface IEntity<T> : IValueObejct
    {
        T Id { get;  }
    }
}